<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then components.Dispose()
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        Me.mainLayout = New System.Windows.Forms.TableLayoutPanel()
        Me.lblInstructions = New System.Windows.Forms.Label()
        Me.grid = New System.Windows.Forms.DataGridView()
        Me.Number = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Device = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.DisplayName = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Shortcut = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.State = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.folderPanel = New System.Windows.Forms.TableLayoutPanel()
        Me.lblFolder = New System.Windows.Forms.Label()
        Me.folder = New System.Windows.Forms.TextBox()
        Me.btnBrowse = New System.Windows.Forms.Button()
        Me.folderShortcutPanel = New System.Windows.Forms.FlowLayoutPanel()
        Me.lblFolderShortcut = New System.Windows.Forms.Label()
        Me.txtFolderShortcut = New System.Windows.Forms.TextBox()
        Me.lblFolderShortcutState = New System.Windows.Forms.Label()
        Me.buttons = New System.Windows.Forms.FlowLayoutPanel()
        Me.btnApply = New System.Windows.Forms.Button()
        Me.btnCapture = New System.Windows.Forms.Button()
        Me.btnRefresh = New System.Windows.Forms.Button()
        Me.btnFolderOpen = New System.Windows.Forms.Button()
        Me.status = New System.Windows.Forms.Label()
        Me.trayMenu = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.mnuTrayShow = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuTrayFolder = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuTrayExit = New System.Windows.Forms.ToolStripMenuItem()
        Me.trayIcon = New System.Windows.Forms.NotifyIcon(Me.components)
        Me.FlowLayoutPanel1 = New System.Windows.Forms.FlowLayoutPanel()
        Me.chkTaskTray = New System.Windows.Forms.CheckBox()
        Me.chkMaximizedEcecute = New System.Windows.Forms.CheckBox()
        Me.mainLayout.SuspendLayout()
        CType(Me.grid, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.folderPanel.SuspendLayout()
        Me.folderShortcutPanel.SuspendLayout()
        Me.buttons.SuspendLayout()
        Me.trayMenu.SuspendLayout()
        Me.FlowLayoutPanel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'mainLayout
        '
        Me.mainLayout.ColumnCount = 1
        Me.mainLayout.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.mainLayout.Controls.Add(Me.lblInstructions, 0, 0)
        Me.mainLayout.Controls.Add(Me.grid, 0, 1)
        Me.mainLayout.Controls.Add(Me.folderPanel, 0, 2)
        Me.mainLayout.Controls.Add(Me.folderShortcutPanel, 0, 3)
        Me.mainLayout.Controls.Add(Me.buttons, 0, 4)
        Me.mainLayout.Controls.Add(Me.status, 0, 6)
        Me.mainLayout.Controls.Add(Me.FlowLayoutPanel1, 0, 5)
        Me.mainLayout.Dock = System.Windows.Forms.DockStyle.Fill
        Me.mainLayout.Location = New System.Drawing.Point(0, 0)
        Me.mainLayout.Name = "mainLayout"
        Me.mainLayout.Padding = New System.Windows.Forms.Padding(12)
        Me.mainLayout.RowCount = 7
        Me.mainLayout.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40.0!))
        Me.mainLayout.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.mainLayout.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40.0!))
        Me.mainLayout.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42.0!))
        Me.mainLayout.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36.0!))
        Me.mainLayout.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32.0!))
        Me.mainLayout.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.mainLayout.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.mainLayout.Size = New System.Drawing.Size(1080, 540)
        Me.mainLayout.TabIndex = 0
        '
        'lblInstructions
        '
        Me.lblInstructions.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblInstructions.Location = New System.Drawing.Point(15, 12)
        Me.lblInstructions.Name = "lblInstructions"
        Me.lblInstructions.Size = New System.Drawing.Size(1050, 40)
        Me.lblInstructions.TabIndex = 0
        Me.lblInstructions.Text = "撮影 → PNG保存 ＋ クリップボードコピー。キー欄を選び、希望の組み合わせを押してください。"
        '
        'grid
        '
        Me.grid.AllowUserToAddRows = False
        Me.grid.AllowUserToDeleteRows = False
        Me.grid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.grid.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.Number, Me.Device, Me.DisplayName, Me.Shortcut, Me.State})
        Me.grid.Dock = System.Windows.Forms.DockStyle.Fill
        Me.grid.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter
        Me.grid.Location = New System.Drawing.Point(15, 55)
        Me.grid.Name = "grid"
        Me.grid.RowHeadersVisible = False
        Me.grid.Size = New System.Drawing.Size(1050, 300)
        Me.grid.TabIndex = 1
        '
        'Number
        '
        Me.Number.FillWeight = 45.0!
        Me.Number.HeaderText = "論理番号"
        Me.Number.Name = "Number"
        Me.Number.ReadOnly = True
        Me.Number.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
        '
        'Device
        '
        Me.Device.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Device.HeaderText = "物理モニター"
        Me.Device.Name = "Device"
        '
        'DisplayName
        '
        Me.DisplayName.HeaderText = "名前（例：縦モニタ）"
        Me.DisplayName.Name = "DisplayName"
        Me.DisplayName.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
        '
        'Shortcut
        '
        Me.Shortcut.HeaderText = "ショートカット（キー入力で変更）"
        Me.Shortcut.Name = "Shortcut"
        Me.Shortcut.ReadOnly = True
        Me.Shortcut.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
        '
        'State
        '
        Me.State.HeaderText = "登録状態"
        Me.State.Name = "State"
        Me.State.ReadOnly = True
        Me.State.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
        '
        'folderPanel
        '
        Me.folderPanel.ColumnCount = 3
        Me.folderPanel.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 65.0!))
        Me.folderPanel.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.folderPanel.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 85.0!))
        Me.folderPanel.Controls.Add(Me.lblFolder, 0, 0)
        Me.folderPanel.Controls.Add(Me.folder, 1, 0)
        Me.folderPanel.Controls.Add(Me.btnBrowse, 2, 0)
        Me.folderPanel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.folderPanel.Location = New System.Drawing.Point(15, 361)
        Me.folderPanel.Name = "folderPanel"
        Me.folderPanel.RowCount = 1
        Me.folderPanel.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.folderPanel.Size = New System.Drawing.Size(1050, 34)
        Me.folderPanel.TabIndex = 2
        '
        'lblFolder
        '
        Me.lblFolder.AutoSize = True
        Me.lblFolder.Location = New System.Drawing.Point(3, 0)
        Me.lblFolder.Name = "lblFolder"
        Me.lblFolder.Size = New System.Drawing.Size(41, 12)
        Me.lblFolder.TabIndex = 0
        Me.lblFolder.Text = "保存先"
        '
        'folder
        '
        Me.folder.Dock = System.Windows.Forms.DockStyle.Fill
        Me.folder.Location = New System.Drawing.Point(68, 3)
        Me.folder.Name = "folder"
        Me.folder.Size = New System.Drawing.Size(894, 19)
        Me.folder.TabIndex = 1
        '
        'btnBrowse
        '
        Me.btnBrowse.Dock = System.Windows.Forms.DockStyle.Fill
        Me.btnBrowse.Location = New System.Drawing.Point(968, 3)
        Me.btnBrowse.Name = "btnBrowse"
        Me.btnBrowse.Size = New System.Drawing.Size(79, 28)
        Me.btnBrowse.TabIndex = 2
        Me.btnBrowse.Text = "参照…"
        Me.btnBrowse.UseVisualStyleBackColor = True
        '
        'folderShortcutPanel
        '
        Me.folderShortcutPanel.Controls.Add(Me.lblFolderShortcut)
        Me.folderShortcutPanel.Controls.Add(Me.txtFolderShortcut)
        Me.folderShortcutPanel.Controls.Add(Me.lblFolderShortcutState)
        Me.folderShortcutPanel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.folderShortcutPanel.Location = New System.Drawing.Point(15, 401)
        Me.folderShortcutPanel.Name = "folderShortcutPanel"
        Me.folderShortcutPanel.Size = New System.Drawing.Size(1050, 36)
        Me.folderShortcutPanel.TabIndex = 3
        '
        'lblFolderShortcut
        '
        Me.lblFolderShortcut.AutoSize = True
        Me.lblFolderShortcut.Location = New System.Drawing.Point(3, 6)
        Me.lblFolderShortcut.Margin = New System.Windows.Forms.Padding(3, 6, 3, 0)
        Me.lblFolderShortcut.Name = "lblFolderShortcut"
        Me.lblFolderShortcut.Size = New System.Drawing.Size(185, 12)
        Me.lblFolderShortcut.TabIndex = 0
        Me.lblFolderShortcut.Text = "フォルダを開くキー（選択してキー入力）"
        '
        'txtFolderShortcut
        '
        Me.txtFolderShortcut.Location = New System.Drawing.Point(194, 3)
        Me.txtFolderShortcut.Name = "txtFolderShortcut"
        Me.txtFolderShortcut.ReadOnly = True
        Me.txtFolderShortcut.ShortcutsEnabled = False
        Me.txtFolderShortcut.Size = New System.Drawing.Size(200, 19)
        Me.txtFolderShortcut.TabIndex = 1
        '
        'lblFolderShortcutState
        '
        Me.lblFolderShortcutState.AutoSize = True
        Me.lblFolderShortcutState.Location = New System.Drawing.Point(400, 6)
        Me.lblFolderShortcutState.Margin = New System.Windows.Forms.Padding(3, 6, 3, 0)
        Me.lblFolderShortcutState.Name = "lblFolderShortcutState"
        Me.lblFolderShortcutState.Size = New System.Drawing.Size(0, 12)
        Me.lblFolderShortcutState.TabIndex = 2
        '
        'buttons
        '
        Me.buttons.Controls.Add(Me.btnApply)
        Me.buttons.Controls.Add(Me.btnCapture)
        Me.buttons.Controls.Add(Me.btnRefresh)
        Me.buttons.Controls.Add(Me.btnFolderOpen)
        Me.buttons.Dock = System.Windows.Forms.DockStyle.Fill
        Me.buttons.Location = New System.Drawing.Point(15, 443)
        Me.buttons.Name = "buttons"
        Me.buttons.Size = New System.Drawing.Size(1050, 30)
        Me.buttons.TabIndex = 3
        '
        'btnApply
        '
        Me.btnApply.AutoSize = True
        Me.btnApply.Location = New System.Drawing.Point(3, 3)
        Me.btnApply.Name = "btnApply"
        Me.btnApply.Size = New System.Drawing.Size(102, 23)
        Me.btnApply.TabIndex = 0
        Me.btnApply.Text = "設定を保存・適用"
        Me.btnApply.UseVisualStyleBackColor = True
        '
        'btnCapture
        '
        Me.btnCapture.AutoSize = True
        Me.btnCapture.Location = New System.Drawing.Point(111, 3)
        Me.btnCapture.Name = "btnCapture"
        Me.btnCapture.Size = New System.Drawing.Size(96, 23)
        Me.btnCapture.TabIndex = 1
        Me.btnCapture.Text = "選択対象を撮影"
        Me.btnCapture.UseVisualStyleBackColor = True
        '
        'btnRefresh
        '
        Me.btnRefresh.AutoSize = True
        Me.btnRefresh.Location = New System.Drawing.Point(213, 3)
        Me.btnRefresh.Name = "btnRefresh"
        Me.btnRefresh.Size = New System.Drawing.Size(87, 23)
        Me.btnRefresh.TabIndex = 2
        Me.btnRefresh.Text = "モニター再検出"
        Me.btnRefresh.UseVisualStyleBackColor = True
        '
        'btnFolderOpen
        '
        Me.btnFolderOpen.Location = New System.Drawing.Point(306, 3)
        Me.btnFolderOpen.Name = "btnFolderOpen"
        Me.btnFolderOpen.Size = New System.Drawing.Size(75, 23)
        Me.btnFolderOpen.TabIndex = 3
        Me.btnFolderOpen.Text = "フォルダを開く"
        Me.btnFolderOpen.UseVisualStyleBackColor = True
        '
        'status
        '
        Me.status.AutoEllipsis = True
        Me.status.Location = New System.Drawing.Point(15, 508)
        Me.status.Name = "status"
        Me.status.Size = New System.Drawing.Size(1050, 20)
        Me.status.TabIndex = 4
        '
        'trayMenu
        '
        Me.trayMenu.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnuTrayShow, Me.mnuTrayFolder, Me.mnuTrayExit})
        Me.trayMenu.Name = "trayMenu"
        Me.trayMenu.Size = New System.Drawing.Size(139, 70)
        '
        'mnuTrayShow
        '
        Me.mnuTrayShow.Name = "mnuTrayShow"
        Me.mnuTrayShow.Size = New System.Drawing.Size(138, 22)
        Me.mnuTrayShow.Text = "表示"
        '
        'mnuTrayFolder
        '
        Me.mnuTrayFolder.Name = "mnuTrayFolder"
        Me.mnuTrayFolder.Size = New System.Drawing.Size(138, 22)
        Me.mnuTrayFolder.Text = "保存先を開く"
        '
        'mnuTrayExit
        '
        Me.mnuTrayExit.Name = "mnuTrayExit"
        Me.mnuTrayExit.Size = New System.Drawing.Size(138, 22)
        Me.mnuTrayExit.Text = "終了"
        '
        'trayIcon
        '
        Me.trayIcon.ContextMenuStrip = Me.trayMenu
        Me.trayIcon.Text = "マルチモニターキャプチャ"
        '
        'FlowLayoutPanel1
        '
        Me.FlowLayoutPanel1.Controls.Add(Me.chkMaximizedEcecute)
        Me.FlowLayoutPanel1.Controls.Add(Me.chkTaskTray)
        Me.FlowLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.FlowLayoutPanel1.Location = New System.Drawing.Point(15, 479)
        Me.FlowLayoutPanel1.Name = "FlowLayoutPanel1"
        Me.FlowLayoutPanel1.Size = New System.Drawing.Size(1050, 26)
        Me.FlowLayoutPanel1.TabIndex = 5
        '
        'chkTaskTray
        '
        Me.chkTaskTray.AutoSize = True
        Me.chkTaskTray.Location = New System.Drawing.Point(114, 3)
        Me.chkTaskTray.Name = "chkTaskTray"
        Me.chkTaskTray.Size = New System.Drawing.Size(154, 16)
        Me.chkTaskTray.TabIndex = 6
        Me.chkTaskTray.Text = "最小化でタスクトレイに収納"
        Me.chkTaskTray.UseVisualStyleBackColor = True
        '
        'chkMaximizedEcecute
        '
        Me.chkMaximizedEcecute.AutoSize = True
        Me.chkMaximizedEcecute.Location = New System.Drawing.Point(3, 3)
        Me.chkMaximizedEcecute.Name = "chkMaximizedEcecute"
        Me.chkMaximizedEcecute.Size = New System.Drawing.Size(105, 16)
        Me.chkMaximizedEcecute.TabIndex = 7
        Me.chkMaximizedEcecute.Text = "起動時に最小化"
        Me.chkMaximizedEcecute.UseVisualStyleBackColor = True
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1080, 540)
        Me.Controls.Add(Me.mainLayout)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MinimumSize = New System.Drawing.Size(900, 460)
        Me.Name = "Form1"
        Me.Text = "マルチモニターキャプチャ"
        Me.mainLayout.ResumeLayout(False)
        CType(Me.grid, System.ComponentModel.ISupportInitialize).EndInit()
        Me.folderPanel.ResumeLayout(False)
        Me.folderPanel.PerformLayout()
        Me.folderShortcutPanel.ResumeLayout(False)
        Me.folderShortcutPanel.PerformLayout()
        Me.buttons.ResumeLayout(False)
        Me.buttons.PerformLayout()
        Me.trayMenu.ResumeLayout(False)
        Me.FlowLayoutPanel1.ResumeLayout(False)
        Me.FlowLayoutPanel1.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents mainLayout As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents lblInstructions As System.Windows.Forms.Label
    Friend WithEvents grid As System.Windows.Forms.DataGridView
    Friend WithEvents NumberColumn As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DeviceColumn As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents DisplayNameColumn As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ShortcutColumn As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents StateColumn As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents folderPanel As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents lblFolder As System.Windows.Forms.Label
    Friend WithEvents folder As System.Windows.Forms.TextBox
    Friend WithEvents btnBrowse As System.Windows.Forms.Button
    Friend WithEvents buttons As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents btnApply As System.Windows.Forms.Button
    Friend WithEvents btnCapture As System.Windows.Forms.Button
    Friend WithEvents btnRefresh As System.Windows.Forms.Button
    Friend WithEvents status As System.Windows.Forms.Label
    Friend WithEvents Number As DataGridViewTextBoxColumn
    Friend WithEvents Device As DataGridViewComboBoxColumn
    Friend WithEvents DisplayName As DataGridViewTextBoxColumn
    Friend WithEvents Shortcut As DataGridViewTextBoxColumn
    Friend WithEvents State As DataGridViewTextBoxColumn
    Friend WithEvents btnFolderOpen As Button
    Friend WithEvents folderShortcutPanel As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents lblFolderShortcut As System.Windows.Forms.Label
    Friend WithEvents txtFolderShortcut As System.Windows.Forms.TextBox
    Friend WithEvents lblFolderShortcutState As System.Windows.Forms.Label
    Friend WithEvents trayMenu As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents mnuTrayShow As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuTrayFolder As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuTrayExit As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents trayIcon As System.Windows.Forms.NotifyIcon
    Friend WithEvents FlowLayoutPanel1 As FlowLayoutPanel
    Friend WithEvents chkMaximizedEcecute As CheckBox
    Friend WithEvents chkTaskTray As CheckBox
End Class
