Imports System.IO
Imports System.Runtime.InteropServices
Imports System.Xml.Linq

Public Class Form1
    <DllImport("user32.dll", SetLastError:=True)>
    Private Shared Function RegisterHotKey(window As IntPtr, id As Integer, modifiers As UInteger, key As UInteger) As Boolean
    End Function
    <DllImport("user32.dll", SetLastError:=True)>
    Private Shared Function UnregisterHotKey(window As IntPtr, id As Integer) As Boolean
    End Function

    Private ReadOnly activeKeys As New HashSet(Of Integer)()
    Private ReadOnly assignments As New Dictionary(Of Integer, MonitorAssignment)()
    Private updatingGrid As Boolean
    Private ReadOnly settingsPath As String = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "MultiMonitorCapture", "settings.xml")
    Private busy As Boolean
    Private shuttingDown As Boolean
    Private Const OpenFolderHotKeyId As Integer = 200
    Private folderShortcut As Keys = Keys.Control Or Keys.Alt Or Keys.O
    Private appliedFolderShortcut As Keys
    Private trayReady As Boolean
    Private hiddenToTray As Boolean
    Private restoringFromTray As Boolean
    Private exitRequested As Boolean
    Private previousWindowState As FormWindowState = FormWindowState.Normal

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' モニター情報・ユーザー設定など、実行時のデータだけを初期化する。
        Dim screens = Monitors()
        For i As Integer = 0 To 9
            Dim item As New MonitorAssignment With {.Shortcut = Keys.Control Or Keys.Shift Or CType(CInt(Keys.D0) + i, Keys)}
            If i = 0 Then
                item.DisplayName = "全モニター"
            ElseIf i <= screens.Length Then
                item.DeviceName = screens(i - 1).DeviceName
                item.DisplayName = If(screens(i - 1).Primary, "プライマリ", "モニター" & i.ToString())
            End If
            Dim row = grid.Rows(grid.Rows.Add(i.ToString(), Nothing, item.DisplayName, "", ""))
            row.Tag = item
        Next
        grid.Rows(0).Cells("Device").ReadOnly = True
        folder.Text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyPictures), "ScreenCaptures")
        LoadSettings()
        txtFolderShortcut.Text = New KeysConverter().ConvertToString(folderShortcut)
        RefreshDeviceChoices()
        ApplyShortcuts()
        trayIcon.Icon = Icon
        trayReady = True
        UpdateTrayStorage()
    End Sub

    Private Sub Form1_Shown(sender As Object, e As EventArgs) Handles MyBase.Shown
        ' 初回表示の処理が終わってから適用し、トレイ復元時には再実行しない。
        BeginInvoke(New Action(AddressOf ApplyStartupWindowState))
    End Sub

    Private Sub ApplyStartupWindowState()
        If shuttingDown OrElse IsDisposed OrElse Disposing OrElse Not chkMaximizedEcecute.Checked Then Return
        WindowState = FormWindowState.Minimized
        UpdateTrayStorage()
    End Sub

    Private Sub StartupOptionChanged(sender As Object, e As EventArgs) Handles chkMaximizedEcecute.CheckedChanged
        If Not trayReady OrElse shuttingDown Then Return
        status.Text = "起動時の設定を次回も使うには「設定を保存・適用」を押してください。"
    End Sub

    Private Sub Form1_Resize(sender As Object, e As EventArgs) Handles MyBase.Resize
        If Not trayReady OrElse shuttingDown OrElse restoringFromTray Then Return
        If WindowState <> FormWindowState.Minimized Then previousWindowState = WindowState
        ' 最小化のWindowsメッセージを処理し終えてから隠す。
        If IsHandleCreated Then BeginInvoke(New Action(AddressOf UpdateTrayStorage))
    End Sub

    Private Sub TaskTrayOptionChanged(sender As Object, e As EventArgs) Handles chkTaskTray.CheckedChanged
        If Not trayReady OrElse shuttingDown Then Return
        UpdateTrayStorage()
        status.Text = "トレイ設定を次回も使うには「設定を保存・適用」を押してください。"
    End Sub

    Private Sub UpdateTrayStorage()
        If Not trayReady OrElse shuttingDown OrElse restoringFromTray OrElse IsDisposed OrElse Disposing Then Return
        If WindowState = FormWindowState.Minimized AndAlso chkTaskTray.Checked Then
            If hiddenToTray Then Return
            ' Hideだけならウィンドウハンドルを作り直さず、ホットキーも保持できる。
            trayIcon.Visible = True
            hiddenToTray = True
            Hide()
        ElseIf hiddenToTray Then
            RestoreFromTray()
        End If
    End Sub

    Private Sub RestoreFromTray()
        If shuttingDown OrElse busy OrElse restoringFromTray OrElse IsDisposed OrElse Disposing Then Return
        Dim restoreState = previousWindowState
        restoringFromTray = True
        Try
            ' 非表示・最小化の画面は、まず表示してから最小化を解除する。
            ' この間のResizeでは再びトレイへ隠さない。
            Show()
            WindowState = FormWindowState.Normal
            If restoreState = FormWindowState.Maximized Then WindowState = FormWindowState.Maximized
            BringToFront()
            Activate()
            hiddenToTray = False
            trayIcon.Visible = False
        Finally
            restoringFromTray = False
        End Try
    End Sub

    Private Sub TrayIconDoubleClick(sender As Object, e As MouseEventArgs) Handles trayIcon.MouseDoubleClick
        If e.Button = MouseButtons.Left Then RestoreFromTray()
    End Sub

    Private Sub ShowFromTray(sender As Object, e As EventArgs) Handles mnuTrayShow.Click
        RestoreFromTray()
    End Sub

    Private Sub OpenFolderFromTray(sender As Object, e As EventArgs) Handles mnuTrayFolder.Click
        OpenCaptureFolder()
    End Sub

    Private Sub ExitFromTray(sender As Object, e As EventArgs) Handles mnuTrayExit.Click
        exitRequested = True
        Close()
    End Sub

    Private Sub BrowseFolder(sender As Object, e As EventArgs) Handles btnBrowse.Click
        Using dialog As New FolderBrowserDialog With {.SelectedPath = folder.Text, .Description = "画像の保存先"}
            If dialog.ShowDialog(Me) = DialogResult.OK Then folder.Text = dialog.SelectedPath
        End Using
    End Sub

    Private Sub CaptureSelected(sender As Object, e As EventArgs) Handles btnCapture.Click
        If grid.CurrentRow IsNot Nothing Then CaptureScreen(grid.CurrentRow.Index)
    End Sub

    Private Sub RefreshMonitorList(sender As Object, e As EventArgs) Handles btnRefresh.Click
        RefreshMonitors()
    End Sub

    Private Sub CommitDeviceChoice(sender As Object, e As EventArgs) Handles grid.CurrentCellDirtyStateChanged
        If grid.IsCurrentCellDirty AndAlso TypeOf grid.CurrentCell Is DataGridViewComboBoxCell Then grid.CommitEdit(DataGridViewDataErrorContexts.Commit)
    End Sub

    Private Sub AssignmentChanged(sender As Object, e As DataGridViewCellEventArgs) Handles grid.CellValueChanged
        If updatingGrid OrElse e.RowIndex < 0 Then Return
        Dim row = grid.Rows(e.RowIndex)
        Dim item = CType(row.Tag, MonitorAssignment)
        If item Is Nothing Then Return
        Select Case grid.Columns(e.ColumnIndex).Name
            Case "Device"
                If e.RowIndex = 0 Then Return
                item.DeviceName = Convert.ToString(row.Cells("Device").Value)
            Case "DisplayName"
                item.DisplayName = Convert.ToString(row.Cells("DisplayName").Value)
            Case Else
                Return
        End Select
        row.Cells("State").Value = "変更未適用"
        status.Text = "変更を反映するには「設定を保存・適用」を押してください。"
    End Sub

    Private Sub RefreshDeviceChoices()
        grid.EndEdit()
        updatingGrid = True
        Try
            Dim screens = Monitors()
            For Each row As DataGridViewRow In grid.Rows
                Dim item = CType(row.Tag, MonitorAssignment)
                Dim cell = CType(row.Cells("Device"), DataGridViewComboBoxCell)
                cell.Value = Nothing
                cell.Items.Clear()
                If row.Index = 0 Then
                    cell.Items.Add("全モニター")
                    cell.Value = "全モニター"
                Else
                    cell.Items.Add("")
                    For Each screen In screens
                        cell.Items.Add(screen.DeviceName)
                    Next
                    ' 切断された割当も保持し、別の画面に勝手に振り替えない。
                    If Not cell.Items.Contains(item.DeviceName) Then cell.Items.Add(item.DeviceName)
                    cell.Value = item.DeviceName
                    Dim selected = screens.FirstOrDefault(Function(s) String.Equals(s.DeviceName, item.DeviceName, StringComparison.OrdinalIgnoreCase))
                    cell.ToolTipText = If(selected Is Nothing, "未割当または未接続", selected.Bounds.ToString())
                End If
                row.Cells("DisplayName").Value = item.DisplayName
            Next
        Finally
            updatingGrid = False
        End Try
    End Sub

    Private Sub RefreshMonitors()
        If shuttingDown OrElse IsDisposed Then Return
        RefreshDeviceChoices()
        If assignments.Count > 0 Then RegisterShortcuts()
    End Sub

    ' 初期割当の順序だけに使用する。保存後はDeviceNameで解決する。
    Private Function Monitors() As Screen()
        Return Screen.AllScreens.OrderByDescending(Function(s) s.Primary).ThenBy(Function(s) s.DeviceName, StringComparer.Ordinal).ToArray()
    End Function

    Private Sub EditShortcut(sender As Object, e As KeyEventArgs) Handles grid.KeyDown
        If grid.CurrentCell Is Nothing OrElse grid.CurrentCell.OwningColumn.Name <> "Shortcut" Then Return
        e.SuppressKeyPress = True
        If e.KeyCode = Keys.ControlKey OrElse e.KeyCode = Keys.ShiftKey OrElse e.KeyCode = Keys.Menu OrElse e.KeyCode = Keys.Escape Then Return
        If e.Modifiers = Keys.None Then
            status.Text = "Ctrl、Alt、Shiftのいずれかとキーを組み合わせてください。"
            Return
        End If
        CType(grid.CurrentRow.Tag, MonitorAssignment).Shortcut = e.KeyData
        grid.CurrentCell.Value = New KeysConverter().ConvertToString(e.KeyData)
        grid.CurrentRow.Cells("State").Value = "変更未適用"
        status.Text = "変更を反映するには「設定を保存・適用」を押してください。"
    End Sub

    Private Sub LoadSettings()
        Try
            If Not File.Exists(settingsPath) Then Return
            Dim root = XElement.Load(settingsPath)
            If root.Element("Folder") IsNot Nothing Then folder.Text = root.Element("Folder").Value
            If root.Element("MinimizeToTray") IsNot Nothing Then chkTaskTray.Checked = CBool(root.Element("MinimizeToTray"))
            If root.Element("MinimizeExecute") IsNot Nothing Then chkMaximizedEcecute.Checked = CBool(root.Element("MinimizeExecute"))
            If root.Element("OpenFolderShortcut") IsNot Nothing Then
                Dim key = CType(CInt(root.Element("OpenFolderShortcut")), Keys)
                If (key And Keys.Modifiers) <> Keys.None AndAlso (key And Keys.KeyCode) <> Keys.None Then folderShortcut = key
            End If
            For Each item In root.Elements("Shortcut")
                Dim i = CInt(item.Attribute("Index"))
                Dim key = CType(CInt(item.Attribute("Keys")), Keys)
                If i >= 0 AndAlso i < grid.Rows.Count Then
                    Dim assignment = CType(grid.Rows(i).Tag, MonitorAssignment)
                    If (key And Keys.Modifiers) <> Keys.None AndAlso (key And Keys.KeyCode) <> Keys.None Then assignment.Shortcut = key
                    If i > 0 AndAlso item.Attribute("Device") IsNot Nothing Then assignment.DeviceName = item.Attribute("Device").Value
                    If item.Attribute("Name") IsNot Nothing Then assignment.DisplayName = item.Attribute("Name").Value
                End If
            Next
        Catch ex As Exception
            MessageBox.Show(Me, "設定を完全に読み込めませんでした。" & vbCrLf & ex.Message, Text)
        End Try
    End Sub

    Private Sub SaveSettings(sender As Object, e As EventArgs) Handles btnApply.Click
        Try
            grid.EndEdit()
            If Not Path.IsPathRooted(folder.Text) Then Throw New ArgumentException("保存先は絶対パスで指定してください。")
            Dim root = BuildSettings()
            Directory.CreateDirectory(folder.Text)
            Directory.CreateDirectory(Path.GetDirectoryName(settingsPath))
            root.Save(settingsPath)
            ApplyShortcuts()
        Catch ex As Exception
            MessageBox.Show(Me, "設定を適用できませんでした。" & vbCrLf & ex.Message, Text)
        End Try
    End Sub

    Private Function BuildSettings() As XElement
        Dim used As New HashSet(Of Keys) From {folderShortcut}
        Dim root As New XElement("Settings", New XElement("Folder", folder.Text), New XElement("OpenFolderShortcut", CInt(folderShortcut)), New XElement("MinimizeToTray", chkTaskTray.Checked), New XElement("MinimizeExecute", chkMaximizedEcecute.Checked))
        For Each row As DataGridViewRow In grid.Rows
            Dim item = CType(row.Tag, MonitorAssignment)
            If Not used.Add(item.Shortcut) Then Throw New ArgumentException("ショートカットが重複しています（フォルダを開くキーも含みます）。")
            root.Add(New XElement("Shortcut", New XAttribute("Index", row.Index), New XAttribute("Keys", CInt(item.Shortcut)), New XAttribute("Device", item.DeviceName), New XAttribute("Name", item.DisplayName)))
        Next
        Return root
    End Function

    Private Sub EditFolderShortcut(sender As Object, e As KeyEventArgs) Handles txtFolderShortcut.KeyDown
        e.SuppressKeyPress = True
        If e.KeyCode = Keys.ControlKey OrElse e.KeyCode = Keys.ShiftKey OrElse e.KeyCode = Keys.Menu OrElse e.KeyCode = Keys.Escape Then Return
        If e.Modifiers = Keys.None Then
            status.Text = "Ctrl、Alt、Shiftのいずれかとキーを組み合わせてください。"
            Return
        End If
        folderShortcut = e.KeyData
        txtFolderShortcut.Text = New KeysConverter().ConvertToString(folderShortcut)
        lblFolderShortcutState.Text = "変更未適用"
        status.Text = "変更を反映するには「設定を保存・適用」を押してください。"
    End Sub

    Private Sub ReleaseShortcuts()
        For Each id In activeKeys
            UnregisterHotKey(Handle, id)
        Next
        activeKeys.Clear()
    End Sub

    Private Sub ApplyShortcuts()
        appliedFolderShortcut = folderShortcut
        assignments.Clear()
        For Each row As DataGridViewRow In grid.Rows
            assignments.Add(row.Index, CType(row.Tag, MonitorAssignment).Copy())
        Next
        RegisterShortcuts()
    End Sub

    Private Sub RegisterShortcuts()
        ReleaseShortcuts()
        Dim screens = Monitors()
        Dim failures As Integer
        For Each row As DataGridViewRow In grid.Rows
            Dim i = row.Index
            Dim item = assignments(i)
            Dim key = item.Shortcut
            row.Cells("Shortcut").Value = New KeysConverter().ConvertToString(CType(row.Tag, MonitorAssignment).Shortcut)
            If i > 0 AndAlso String.IsNullOrEmpty(item.DeviceName) Then
                row.Cells("State").Value = "未割当"
                Continue For
            End If
            If i > 0 AndAlso Not screens.Any(Function(s) String.Equals(s.DeviceName, item.DeviceName, StringComparison.OrdinalIgnoreCase)) Then
                row.Cells("State").Value = "未接続"
                Continue For
            End If
            If TryRegisterShortcut(i + 100, key) Then
                activeKeys.Add(i + 100)
                row.Cells("State").Value = "有効"
            Else
                row.Cells("State").Value = "登録失敗（競合等）"
                failures += 1
            End If
        Next
        For Each row As DataGridViewRow In grid.Rows
            Dim pending = CType(row.Tag, MonitorAssignment)
            Dim applied = assignments(row.Index)
            If pending.DeviceName <> applied.DeviceName OrElse pending.DisplayName <> applied.DisplayName OrElse pending.Shortcut <> applied.Shortcut Then row.Cells("State").Value = "変更未適用"
        Next
        If TryRegisterShortcut(OpenFolderHotKeyId, appliedFolderShortcut) Then
            activeKeys.Add(OpenFolderHotKeyId)
            lblFolderShortcutState.Text = "有効"
        Else
            lblFolderShortcutState.Text = "登録失敗（競合等）"
            failures += 1
        End If
        If folderShortcut <> appliedFolderShortcut Then lblFolderShortcutState.Text = "変更未適用"
        status.Text = If(failures = 0, "ショートカット有効。", "登録できないキーがあります。") & " 論理番号にモニターと名前を割り当て、「設定を保存・適用」を押してください。"
    End Sub

    ' WindowsへCtrl/Alt/Shiftとキーを登録する。押しっぱなしの連続実行は抑制。
    Private Function TryRegisterShortcut(id As Integer, key As Keys) As Boolean
        Dim modifiers As UInteger = &H4000UI
        If (key And Keys.Control) <> 0 Then modifiers = modifiers Or 2UI
        If (key And Keys.Shift) <> 0 Then modifiers = modifiers Or 4UI
        If (key And Keys.Alt) <> 0 Then modifiers = modifiers Or 1UI
        Return RegisterHotKey(Handle, id, modifiers, CUInt(key And Keys.KeyCode))
    End Function

    Protected Overrides Sub WndProc(ByRef m As Message)
        If m.Msg = &H7E AndAlso IsHandleCreated AndAlso Not shuttingDown Then ' WM_DISPLAYCHANGE
            BeginInvoke(New Action(AddressOf RefreshMonitors))
        End If
        If m.Msg = &H312 AndAlso activeKeys.Contains(m.WParam.ToInt32()) Then
            Dim editingGrid = grid.ContainsFocus AndAlso grid.CurrentCell IsNot Nothing AndAlso grid.CurrentCell.OwningColumn.Name = "Shortcut"
            If txtFolderShortcut.Focused OrElse editingGrid Then
                Dim data = m.LParam.ToInt64()
                Dim key = CType((data >> 16) And &HFFFF, Keys)
                If (data And 2) <> 0 Then key = key Or Keys.Control
                If (data And 4) <> 0 Then key = key Or Keys.Shift
                If (data And 1) <> 0 Then key = key Or Keys.Alt
                If txtFolderShortcut.Focused Then
                    EditFolderShortcut(txtFolderShortcut, New KeyEventArgs(key))
                Else
                    EditShortcut(grid, New KeyEventArgs(key))
                End If
                Return
            End If
            If m.WParam.ToInt32() = OpenFolderHotKeyId Then
                OpenCaptureFolder()
            Else
                CaptureScreen(m.WParam.ToInt32() - 100)
            End If
            Return
        End If
        MyBase.WndProc(m)
    End Sub

    Private Function CaptureTargets(index As Integer) As Screen()
        Dim screens = Monitors()
        If index = 0 Then Return screens
        Dim item = assignments(index)
        Dim selected = screens.FirstOrDefault(Function(s) String.Equals(s.DeviceName, item.DeviceName, StringComparison.OrdinalIgnoreCase))
        If selected Is Nothing Then Throw New InvalidOperationException("論理番号 " & index.ToString() & " のモニターは未割当または未接続です。")
        Return New Screen() {selected}
    End Function

    Private Async Sub CaptureScreen(index As Integer)
        If busy OrElse shuttingDown Then Return
        busy = True
        Dim restore = Visible AndAlso WindowState <> FormWindowState.Minimized
        Dim savedPath As String = Nothing
        Try
            Dim targets = CaptureTargets(index)
            Dim bounds = targets(0).Bounds
            For Each screen In targets.Skip(1)
                bounds = Rectangle.Union(bounds, screen.Bounds)
            Next
            If restore Then Hide()
            Await Task.Delay(200)
            If shuttingDown OrElse IsDisposed OrElse Disposing Then Return
            Using bitmap As New Bitmap(bounds.Width, bounds.Height, Imaging.PixelFormat.Format32bppArgb)
                Using graphics = Drawing.Graphics.FromImage(bitmap)
                    graphics.Clear(Color.Black)
                    For Each screen In targets
                        graphics.CopyFromScreen(screen.Bounds.Location, New Point(screen.Bounds.Left - bounds.Left, screen.Bounds.Top - bounds.Top), screen.Bounds.Size, CopyPixelOperation.SourceCopy)
                    Next
                End Using
                Directory.CreateDirectory(folder.Text)
                Dim filePath = Path.Combine(folder.Text, "Capture_" & DateTime.Now.ToString("yyyyMMdd_HHmmss_fff") & "_" & Guid.NewGuid().ToString("N").Substring(0, 8) & ".png")
                bitmap.Save(filePath, Imaging.ImageFormat.Png)
                savedPath = filePath
                Clipboard.SetDataObject(bitmap, True, 5, 100)
            End Using
            status.Text = "保存・コピー完了: " & savedPath
        Catch ex As Exception
            If shuttingDown Then Return
            status.Text = If(savedPath Is Nothing, "撮影失敗: ", "PNG保存済み。コピー失敗: " & savedPath & " / ") & ex.Message
            MessageBox.Show(status.Text, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Finally
            If restore AndAlso Not shuttingDown AndAlso Not IsDisposed AndAlso Not Disposing Then Show()
            busy = False
        End Try
    End Sub

    Protected Overrides Sub OnFormClosing(e As FormClosingEventArgs)
        If busy AndAlso e.CloseReason = CloseReason.UserClosing AndAlso Not exitRequested Then
            e.Cancel = True
            Return
        End If
        MyBase.OnFormClosing(e)
        If Not e.Cancel Then
            shuttingDown = True
            trayIcon.Visible = False
        Else
            exitRequested = False
        End If
    End Sub

    Protected Overrides Sub OnHandleDestroyed(e As EventArgs)
        ReleaseShortcuts()
        MyBase.OnHandleDestroyed(e)
    End Sub

    Private Sub btnFolderOpen_Click(sender As Object, e As EventArgs) Handles btnFolderOpen.Click
        OpenCaptureFolder()
    End Sub

    Private Sub OpenCaptureFolder()
        If shuttingDown Then Return
        Try
            If Not Path.IsPathRooted(folder.Text) Then Throw New ArgumentException("保存先は絶対パスで指定してください。")
            Directory.CreateDirectory(folder.Text)
            ' ボタン・ホットキーのどちらからでも同じ保存先を開く。
            Process.Start(New ProcessStartInfo(Path.GetFullPath(folder.Text)) With {.UseShellExecute = True})
        Catch ex As Exception
            MessageBox.Show(Me, "保存先フォルダを開けませんでした。" & vbCrLf & ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub
End Class
