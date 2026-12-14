<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmSplash
    Inherits System.Windows.Forms.Form

    'フォームがコンポーネントの一覧をクリーンアップするために dispose をオーバーライドします。
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Windows フォーム デザイナーで必要です。
    Private components As System.ComponentModel.IContainer

    'メモ: 以下のプロシージャは Windows フォーム デザイナーで必要です。
    'Windows フォーム デザイナーを使用して変更できます。  
    'コード エディターを使って変更しないでください。
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.picApplicationImage = New System.Windows.Forms.PictureBox()
        Me.TableLayoutPanel1 = New System.Windows.Forms.TableLayoutPanel()
        Me.lblLicense = New System.Windows.Forms.Label()
        Me.rtbShotcuts = New System.Windows.Forms.RichTextBox()
        Me.lblStatus = New System.Windows.Forms.Label()
        Me.picSepalator = New System.Windows.Forms.PictureBox()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        CType(Me.picApplicationImage, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TableLayoutPanel1.SuspendLayout()
        CType(Me.picSepalator, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'picApplicationImage
        '
        Me.picApplicationImage.Image = Global.マルチモニター特化型スクリーンキャプチャアプリ.My.Resources.Resources.ChatGPT_画像_2026年12月11日_22_42_47_4
        Me.picApplicationImage.Location = New System.Drawing.Point(12, 12)
        Me.picApplicationImage.Name = "picApplicationImage"
        Me.picApplicationImage.Size = New System.Drawing.Size(269, 282)
        Me.picApplicationImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.picApplicationImage.TabIndex = 0
        Me.picApplicationImage.TabStop = False
        '
        'TableLayoutPanel1
        '
        Me.TableLayoutPanel1.ColumnCount = 1
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TableLayoutPanel1.Controls.Add(Me.lblLicense, 0, 4)
        Me.TableLayoutPanel1.Controls.Add(Me.rtbShotcuts, 0, 2)
        Me.TableLayoutPanel1.Controls.Add(Me.lblStatus, 0, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.picSepalator, 0, 1)
        Me.TableLayoutPanel1.Controls.Add(Me.PictureBox1, 0, 3)
        Me.TableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Right
        Me.TableLayoutPanel1.Location = New System.Drawing.Point(287, 0)
        Me.TableLayoutPanel1.Name = "TableLayoutPanel1"
        Me.TableLayoutPanel1.RowCount = 5
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 3.0!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 3.0!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.TableLayoutPanel1.Size = New System.Drawing.Size(327, 320)
        Me.TableLayoutPanel1.TabIndex = 1
        '
        'lblLicense
        '
        Me.lblLicense.AutoSize = True
        Me.lblLicense.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblLicense.Font = New System.Drawing.Font("MS UI Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblLicense.Location = New System.Drawing.Point(3, 262)
        Me.lblLicense.Name = "lblLicense"
        Me.lblLicense.Size = New System.Drawing.Size(321, 58)
        Me.lblLicense.TabIndex = 1
        Me.lblLicense.Text = "2026.12.13 DesignedAnd Programed By T.Asechi Powerd By CodeX And ChatGPT"
        Me.lblLicense.TextAlign = System.Drawing.ContentAlignment.BottomRight
        '
        'rtbShotcuts
        '
        Me.rtbShotcuts.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.rtbShotcuts.Dock = System.Windows.Forms.DockStyle.Fill
        Me.rtbShotcuts.Location = New System.Drawing.Point(3, 26)
        Me.rtbShotcuts.Name = "rtbShotcuts"
        Me.rtbShotcuts.ReadOnly = True
        Me.rtbShotcuts.Size = New System.Drawing.Size(321, 230)
        Me.rtbShotcuts.TabIndex = 2
        Me.rtbShotcuts.Text = ""
        '
        'lblStatus
        '
        Me.lblStatus.Font = New System.Drawing.Font("MS UI Gothic", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblStatus.Location = New System.Drawing.Point(3, 0)
        Me.lblStatus.Name = "lblStatus"
        Me.lblStatus.Size = New System.Drawing.Size(283, 20)
        Me.lblStatus.TabIndex = 0
        Me.lblStatus.Text = "Initialized..."
        Me.lblStatus.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'picSepalator
        '
        Me.picSepalator.BackColor = System.Drawing.Color.Black
        Me.picSepalator.Dock = System.Windows.Forms.DockStyle.Fill
        Me.picSepalator.Location = New System.Drawing.Point(3, 23)
        Me.picSepalator.Name = "picSepalator"
        Me.picSepalator.Size = New System.Drawing.Size(321, 1)
        Me.picSepalator.TabIndex = 3
        Me.picSepalator.TabStop = False
        '
        'PictureBox1
        '
        Me.PictureBox1.BackColor = System.Drawing.Color.Black
        Me.PictureBox1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PictureBox1.Location = New System.Drawing.Point(3, 262)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(321, 1)
        Me.PictureBox1.TabIndex = 4
        Me.PictureBox1.TabStop = False
        '
        'frmSplash
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(614, 320)
        Me.ControlBox = False
        Me.Controls.Add(Me.picApplicationImage)
        Me.Controls.Add(Me.TableLayoutPanel1)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmSplash"
        Me.Opacity = 0.95R
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "マルチモニター特化型スクリーンキャプチャ"
        Me.TopMost = True
        CType(Me.picApplicationImage, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TableLayoutPanel1.ResumeLayout(False)
        Me.TableLayoutPanel1.PerformLayout()
        CType(Me.picSepalator, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents picApplicationImage As PictureBox
    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
    Friend WithEvents lblLicense As Label
    Friend WithEvents lblStatus As Label
    Friend WithEvents rtbShotcuts As RichTextBox
    Friend WithEvents picSepalator As PictureBox
    Friend WithEvents PictureBox1 As PictureBox
End Class
