Imports System.Drawing
Imports System.Windows.Forms
Imports System.Runtime.InteropServices
Imports System.Collections.Generic
Imports System.Linq

' 選択UIを撮影画像に写さないよう、撮影済みの仮想デスクトップ上で選択する。
Friend Class RegionSelectionForm
    Inherits Form

    Private ReadOnly snapshot As Bitmap
    Private dragging As Boolean
    Private startPoint As Point
    Private freeSelection As Boolean
    Private ReadOnly desktop As Rectangle
    Private ReadOnly windows As New List(Of WindowRegion)

    Private Class WindowRegion
        Public Bounds As Rectangle
        Public ReadOnly Children As New List(Of Rectangle)
    End Class

    <StructLayout(LayoutKind.Sequential)>
    Private Structure NativeRect
        Public Left As Integer
        Public Top As Integer
        Public Right As Integer
        Public Bottom As Integer
    End Structure
    Private Delegate Function EnumWindowCallback(window As IntPtr, parameter As IntPtr) As Boolean
    <DllImport("user32.dll")>
    Private Shared Function EnumWindows(callback As EnumWindowCallback, parameter As IntPtr) As Boolean
    End Function
    <DllImport("user32.dll")>
    Private Shared Function EnumChildWindows(window As IntPtr, callback As EnumWindowCallback, parameter As IntPtr) As Boolean
    End Function
    <DllImport("user32.dll")>
    Private Shared Function IsWindowVisible(window As IntPtr) As Boolean
    End Function
    <DllImport("user32.dll")>
    Private Shared Function IsIconic(window As IntPtr) As Boolean
    End Function
    <DllImport("user32.dll")>
    Private Shared Function GetWindowRect(window As IntPtr, ByRef rect As NativeRect) As Boolean
    End Function
    <DllImport("user32.dll")>
    Private Shared Function GetParent(window As IntPtr) As IntPtr
    End Function
    <DllImport("dwmapi.dll")>
    Private Shared Function DwmGetWindowAttribute(window As IntPtr, attribute As Integer, ByRef value As Integer, size As Integer) As Integer
    End Function
    Public Property Selection As Rectangle

    Public Sub New(image As Bitmap, desktopBounds As Rectangle)
        snapshot = image
        desktop = desktopBounds
        ' 選択用フォームを作る前の重なり順・部品範囲を保持する。
        EnumWindows(AddressOf RememberWindow, IntPtr.Zero)
        FormBorderStyle = FormBorderStyle.None
        StartPosition = FormStartPosition.Manual
        Bounds = desktopBounds
        AutoScaleMode = AutoScaleMode.None
        TopMost = True
        ShowInTaskbar = False
        DoubleBuffered = True
        KeyPreview = True
        Cursor = Cursors.Cross
    End Sub

    Private Function WindowBounds(window As IntPtr) As Rectangle
        Dim rect As New NativeRect
        If Not GetWindowRect(window, rect) Then Return Rectangle.Empty
        Return Rectangle.Intersect(desktop, Rectangle.FromLTRB(rect.Left, rect.Top, rect.Right, rect.Bottom))
    End Function

    Private Function RememberWindow(window As IntPtr, parameter As IntPtr) As Boolean
        If Not IsWindowVisible(window) OrElse IsIconic(window) Then Return True
        Dim cloaked As Integer
        If DwmGetWindowAttribute(window, 14, cloaked, 4) = 0 AndAlso cloaked <> 0 Then Return True
        Dim bounds = WindowBounds(window)
        If bounds.Width <= 0 OrElse bounds.Height <= 0 Then Return True
        Dim item As New WindowRegion With {.Bounds = bounds}
        EnumChildWindows(window,
            Function(child, unused)
                If Not IsWindowVisible(child) Then Return True
                Dim childBounds = Rectangle.Intersect(bounds, WindowBounds(child))
                ' 親部品からはみ出した部分は選択対象にしない。
                Dim parent = GetParent(child)
                While parent <> IntPtr.Zero AndAlso parent <> window
                    childBounds = Rectangle.Intersect(childBounds, WindowBounds(parent))
                    parent = GetParent(parent)
                End While
                If childBounds.Width > 0 AndAlso childBounds.Height > 0 Then item.Children.Add(childBounds)
                Return True
            End Function, IntPtr.Zero)
        windows.Add(item)
        Return True
    End Function

    Private Sub SelectElement(location As Point)
        Dim position As New Point(location.X + desktop.Left, location.Y + desktop.Top)
        Dim bounds = Rectangle.Empty
        ' 最前面のウィンドウ内に限定し、背面の部品を拾わない。
        For Each item In windows
            If Not item.Bounds.Contains(position) Then Continue For
            bounds = item.Bounds
            For Each child In item.Children.OrderBy(Function(r) CLng(r.Width) * r.Height)
                If child.Contains(position) Then
                    bounds = child
                    Exit For
                End If
            Next
            Exit For
        Next
        If Not bounds.IsEmpty Then bounds.Offset(-desktop.Left, -desktop.Top)
        Selection = bounds
        Invalidate()
    End Sub

    Protected Overrides Sub OnShown(e As EventArgs)
        MyBase.OnShown(e)
        SelectElement(PointToClient(MousePosition))
    End Sub

    Friend Shared Function SelectionRectangle(first As Point, last As Point, size As Size) As Rectangle
        Dim x = Math.Max(0, Math.Min(size.Width, last.X))
        Dim y = Math.Max(0, Math.Min(size.Height, last.Y))
        Return Rectangle.FromLTRB(Math.Min(first.X, x), Math.Min(first.Y, y), Math.Max(first.X, x), Math.Max(first.Y, y))
    End Function

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        MyBase.OnPaint(e)
        e.Graphics.DrawImageUnscaled(snapshot, Point.Empty)
        Using shade As New SolidBrush(Color.FromArgb(110, Color.Black))
            e.Graphics.FillRectangle(shade, ClientRectangle)
        End Using
        If Selection.Width > 0 AndAlso Selection.Height > 0 Then
            e.Graphics.DrawImage(snapshot, Selection, Selection, GraphicsUnit.Pixel)
            Using border As New Pen(If(freeSelection, Color.DeepSkyBlue, Color.Red), 2)
                e.Graphics.DrawRectangle(border, Selection)
            End Using
        End If
        e.Graphics.DrawString("クリックで部品選択 / ドラッグで範囲選択 / Escでキャンセル", Font, Brushes.White, 16, 16)
    End Sub

    Protected Overrides Sub OnMouseDown(e As MouseEventArgs)
        MyBase.OnMouseDown(e)
        If e.Button <> MouseButtons.Left Then Return
        startPoint = e.Location
        SelectElement(e.Location)
        freeSelection = False
        dragging = True
        Capture = True
        Invalidate()
    End Sub

    Protected Overrides Sub OnMouseMove(e As MouseEventArgs)
        MyBase.OnMouseMove(e)
        If Not dragging Then
            freeSelection = False
            SelectElement(e.Location)
            Return
        End If
        If Not freeSelection AndAlso Math.Abs(e.X - startPoint.X) < SystemInformation.DragSize.Width AndAlso Math.Abs(e.Y - startPoint.Y) < SystemInformation.DragSize.Height Then Return
        freeSelection = True
        Selection = SelectionRectangle(startPoint, e.Location, ClientSize)
        Invalidate()
    End Sub

    Protected Overrides Sub OnMouseUp(e As MouseEventArgs)
        MyBase.OnMouseUp(e)
        If Not dragging OrElse e.Button <> MouseButtons.Left Then Return
        If freeSelection OrElse Math.Abs(e.X - startPoint.X) >= SystemInformation.DragSize.Width OrElse Math.Abs(e.Y - startPoint.Y) >= SystemInformation.DragSize.Height Then
            Selection = SelectionRectangle(startPoint, e.Location, ClientSize)
        End If
        dragging = False
        Capture = False
        If Selection.Width > 0 AndAlso Selection.Height > 0 Then DialogResult = DialogResult.OK
        Invalidate()
    End Sub

    Protected Overrides Sub OnKeyDown(e As KeyEventArgs)
        If e.KeyCode = Keys.Escape Then
            e.SuppressKeyPress = True
            DialogResult = DialogResult.Cancel
        End If
        MyBase.OnKeyDown(e)
    End Sub
End Class
