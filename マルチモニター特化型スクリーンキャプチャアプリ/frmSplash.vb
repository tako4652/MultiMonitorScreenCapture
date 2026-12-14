Public Class frmSplash

    Public Sub New(title As String, license As String, shotcuts As String)
        InitializeComponent()
        Me.Text = title
        rtbShotcuts.Text = shotcuts
        lblLicense.Text = license
    End Sub
End Class