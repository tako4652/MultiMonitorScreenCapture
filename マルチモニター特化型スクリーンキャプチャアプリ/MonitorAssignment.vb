Option Strict On

' 論理番号はリストの位置。物理モニターの列挙順とは独立して保持する。
Public Class MonitorAssignment
    Public Property DeviceName As String = ""
    Public Property DisplayName As String = ""
    Public Property Shortcut As Keys

    Public Function Copy() As MonitorAssignment
        Return New MonitorAssignment With {.DeviceName = DeviceName, .DisplayName = DisplayName, .Shortcut = Shortcut}
    End Function
End Class
