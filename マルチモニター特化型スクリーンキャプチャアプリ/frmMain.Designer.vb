<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmMain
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmMain))
        Me.mainLayout = New System.Windows.Forms.TableLayoutPanel()
        Me.TableLayoutPanel1 = New System.Windows.Forms.TableLayoutPanel()
        Me.FlowLayoutPanel2 = New System.Windows.Forms.FlowLayoutPanel()
        Me.lblFolderShortcut = New System.Windows.Forms.Label()
        Me.txtFolderShortcut = New System.Windows.Forms.TextBox()
        Me.FlowLayoutPanel3 = New System.Windows.Forms.FlowLayoutPanel()
        Me.lblFolderShortcutState = New System.Windows.Forms.Label()
        Me.lblBufferResetShortcut = New System.Windows.Forms.Label()
        Me.txtBufferResetShortcut = New System.Windows.Forms.TextBox()
        Me.FlowLayoutPanel4 = New System.Windows.Forms.FlowLayoutPanel()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.lblSwitchMouseCursol = New System.Windows.Forms.Label()
        Me.txtSwitchMouseCursol = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.FlowLayoutPanel5 = New System.Windows.Forms.FlowLayoutPanel()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.TextBox1 = New System.Windows.Forms.TextBox()
        Me.Label7 = New System.Windows.Forms.Label()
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
        Me.buttons = New System.Windows.Forms.FlowLayoutPanel()
        Me.btnApply = New System.Windows.Forms.Button()
        Me.btnCapture = New System.Windows.Forms.Button()
        Me.btnRefresh = New System.Windows.Forms.Button()
        Me.btnFolderOpen = New System.Windows.Forms.Button()
        Me.status = New System.Windows.Forms.Label()
        Me.FlowLayoutPanel1 = New System.Windows.Forms.FlowLayoutPanel()
        Me.chkMaximizedEcecute = New System.Windows.Forms.CheckBox()
        Me.chkTaskTray = New System.Windows.Forms.CheckBox()
        Me.chkBufferClear = New System.Windows.Forms.CheckBox()
        Me.chkMouseCursolEnable = New System.Windows.Forms.CheckBox()
        Me.lblLicense = New System.Windows.Forms.Label()
        Me.trayMenu = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.mnuTrayShow = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuTrayFolder = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuTrayExit = New System.Windows.Forms.ToolStripMenuItem()
        Me.trayIcon = New System.Windows.Forms.NotifyIcon(Me.components)
        Me.tmrSplash = New System.Windows.Forms.Timer(Me.components)
        Me.mainLayout.SuspendLayout()
        Me.TableLayoutPanel1.SuspendLayout()
        Me.FlowLayoutPanel2.SuspendLayout()
        Me.FlowLayoutPanel3.SuspendLayout()
        Me.FlowLayoutPanel4.SuspendLayout()
        Me.FlowLayoutPanel5.SuspendLayout()
        CType(Me.grid, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.folderPanel.SuspendLayout()
        Me.buttons.SuspendLayout()
        Me.FlowLayoutPanel1.SuspendLayout()
        Me.trayMenu.SuspendLayout()
        Me.SuspendLayout()
        '
        'mainLayout
        '
        Me.mainLayout.ColumnCount = 1
        Me.mainLayout.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.mainLayout.Controls.Add(Me.TableLayoutPanel1, 0, 3)
        Me.mainLayout.Controls.Add(Me.lblInstructions, 0, 0)
        Me.mainLayout.Controls.Add(Me.grid, 0, 1)
        Me.mainLayout.Controls.Add(Me.folderPanel, 0, 2)
        Me.mainLayout.Controls.Add(Me.buttons, 0, 4)
        Me.mainLayout.Controls.Add(Me.status, 0, 6)
        Me.mainLayout.Controls.Add(Me.FlowLayoutPanel1, 0, 5)
        Me.mainLayout.Controls.Add(Me.lblLicense, 0, 7)
        Me.mainLayout.Dock = System.Windows.Forms.DockStyle.Fill
        Me.mainLayout.Location = New System.Drawing.Point(0, 0)
        Me.mainLayout.Name = "mainLayout"
        Me.mainLayout.Padding = New System.Windows.Forms.Padding(12)
        Me.mainLayout.RowCount = 8
        Me.mainLayout.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40.0!))
        Me.mainLayout.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.mainLayout.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40.0!))
        Me.mainLayout.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 64.0!))
        Me.mainLayout.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36.0!))
        Me.mainLayout.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32.0!))
        Me.mainLayout.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32.0!))
        Me.mainLayout.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 48.0!))
        Me.mainLayout.Size = New System.Drawing.Size(901, 565)
        Me.mainLayout.TabIndex = 0
        '
        'TableLayoutPanel1
        '
        Me.TableLayoutPanel1.ColumnCount = 2
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel1.Controls.Add(Me.FlowLayoutPanel2, 0, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.FlowLayoutPanel3, 1, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.FlowLayoutPanel4, 0, 1)
        Me.TableLayoutPanel1.Controls.Add(Me.FlowLayoutPanel5, 1, 1)
        Me.TableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TableLayoutPanel1.Location = New System.Drawing.Point(15, 344)
        Me.TableLayoutPanel1.Name = "TableLayoutPanel1"
        Me.TableLayoutPanel1.RowCount = 2
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel1.Size = New System.Drawing.Size(871, 58)
        Me.TableLayoutPanel1.TabIndex = 19
        '
        'FlowLayoutPanel2
        '
        Me.FlowLayoutPanel2.Controls.Add(Me.lblFolderShortcut)
        Me.FlowLayoutPanel2.Controls.Add(Me.txtFolderShortcut)
        Me.FlowLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.FlowLayoutPanel2.Location = New System.Drawing.Point(3, 3)
        Me.FlowLayoutPanel2.Name = "FlowLayoutPanel2"
        Me.FlowLayoutPanel2.Size = New System.Drawing.Size(429, 23)
        Me.FlowLayoutPanel2.TabIndex = 0
        '
        'lblFolderShortcut
        '
        Me.lblFolderShortcut.AutoSize = True
        Me.lblFolderShortcut.Location = New System.Drawing.Point(3, 6)
        Me.lblFolderShortcut.Margin = New System.Windows.Forms.Padding(3, 6, 3, 0)
        Me.lblFolderShortcut.Name = "lblFolderShortcut"
        Me.lblFolderShortcut.Size = New System.Drawing.Size(67, 12)
        Me.lblFolderShortcut.TabIndex = 11
        Me.lblFolderShortcut.Text = "フォルダを開く"
        '
        'txtFolderShortcut
        '
        Me.txtFolderShortcut.BackColor = System.Drawing.SystemColors.Control
        Me.txtFolderShortcut.Location = New System.Drawing.Point(76, 3)
        Me.txtFolderShortcut.Name = "txtFolderShortcut"
        Me.txtFolderShortcut.ReadOnly = True
        Me.txtFolderShortcut.ShortcutsEnabled = False
        Me.txtFolderShortcut.Size = New System.Drawing.Size(180, 19)
        Me.txtFolderShortcut.TabIndex = 12
        '
        'FlowLayoutPanel3
        '
        Me.FlowLayoutPanel3.Controls.Add(Me.lblFolderShortcutState)
        Me.FlowLayoutPanel3.Controls.Add(Me.lblBufferResetShortcut)
        Me.FlowLayoutPanel3.Controls.Add(Me.txtBufferResetShortcut)
        Me.FlowLayoutPanel3.Dock = System.Windows.Forms.DockStyle.Fill
        Me.FlowLayoutPanel3.Location = New System.Drawing.Point(438, 3)
        Me.FlowLayoutPanel3.Name = "FlowLayoutPanel3"
        Me.FlowLayoutPanel3.Size = New System.Drawing.Size(430, 23)
        Me.FlowLayoutPanel3.TabIndex = 1
        '
        'lblFolderShortcutState
        '
        Me.lblFolderShortcutState.AutoSize = True
        Me.lblFolderShortcutState.Location = New System.Drawing.Point(3, 6)
        Me.lblFolderShortcutState.Margin = New System.Windows.Forms.Padding(3, 6, 3, 0)
        Me.lblFolderShortcutState.Name = "lblFolderShortcutState"
        Me.lblFolderShortcutState.Size = New System.Drawing.Size(0, 12)
        Me.lblFolderShortcutState.TabIndex = 14
        '
        'lblBufferResetShortcut
        '
        Me.lblBufferResetShortcut.AutoSize = True
        Me.lblBufferResetShortcut.Location = New System.Drawing.Point(9, 6)
        Me.lblBufferResetShortcut.Margin = New System.Windows.Forms.Padding(3, 6, 3, 0)
        Me.lblBufferResetShortcut.Name = "lblBufferResetShortcut"
        Me.lblBufferResetShortcut.Size = New System.Drawing.Size(130, 12)
        Me.lblBufferResetShortcut.TabIndex = 15
        Me.lblBufferResetShortcut.Text = "クリップボードバッファをクリア"
        '
        'txtBufferResetShortcut
        '
        Me.txtBufferResetShortcut.BackColor = System.Drawing.SystemColors.Control
        Me.txtBufferResetShortcut.Location = New System.Drawing.Point(145, 3)
        Me.txtBufferResetShortcut.Name = "txtBufferResetShortcut"
        Me.txtBufferResetShortcut.ReadOnly = True
        Me.txtBufferResetShortcut.ShortcutsEnabled = False
        Me.txtBufferResetShortcut.Size = New System.Drawing.Size(180, 19)
        Me.txtBufferResetShortcut.TabIndex = 16
        '
        'FlowLayoutPanel4
        '
        Me.FlowLayoutPanel4.Controls.Add(Me.Label2)
        Me.FlowLayoutPanel4.Controls.Add(Me.lblSwitchMouseCursol)
        Me.FlowLayoutPanel4.Controls.Add(Me.txtSwitchMouseCursol)
        Me.FlowLayoutPanel4.Controls.Add(Me.Label5)
        Me.FlowLayoutPanel4.Dock = System.Windows.Forms.DockStyle.Fill
        Me.FlowLayoutPanel4.Location = New System.Drawing.Point(3, 32)
        Me.FlowLayoutPanel4.Name = "FlowLayoutPanel4"
        Me.FlowLayoutPanel4.Size = New System.Drawing.Size(429, 23)
        Me.FlowLayoutPanel4.TabIndex = 2
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(3, 6)
        Me.Label2.Margin = New System.Windows.Forms.Padding(3, 6, 3, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(0, 12)
        Me.Label2.TabIndex = 18
        '
        'lblSwitchMouseCursol
        '
        Me.lblSwitchMouseCursol.AutoSize = True
        Me.lblSwitchMouseCursol.Location = New System.Drawing.Point(9, 6)
        Me.lblSwitchMouseCursol.Margin = New System.Windows.Forms.Padding(3, 6, 3, 0)
        Me.lblSwitchMouseCursol.Name = "lblSwitchMouseCursol"
        Me.lblSwitchMouseCursol.Size = New System.Drawing.Size(94, 12)
        Me.lblSwitchMouseCursol.TabIndex = 19
        Me.lblSwitchMouseCursol.Text = "マウスカーソル切替"
        '
        'txtSwitchMouseCursol
        '
        Me.txtSwitchMouseCursol.BackColor = System.Drawing.SystemColors.Control
        Me.txtSwitchMouseCursol.Location = New System.Drawing.Point(109, 3)
        Me.txtSwitchMouseCursol.Name = "txtSwitchMouseCursol"
        Me.txtSwitchMouseCursol.ReadOnly = True
        Me.txtSwitchMouseCursol.ShortcutsEnabled = False
        Me.txtSwitchMouseCursol.Size = New System.Drawing.Size(180, 19)
        Me.txtSwitchMouseCursol.TabIndex = 20
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(295, 6)
        Me.Label5.Margin = New System.Windows.Forms.Padding(3, 6, 3, 0)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(0, 12)
        Me.Label5.TabIndex = 21
        '
        'FlowLayoutPanel5
        '
        Me.FlowLayoutPanel5.Controls.Add(Me.Label6)
        Me.FlowLayoutPanel5.Controls.Add(Me.TextBox1)
        Me.FlowLayoutPanel5.Controls.Add(Me.Label7)
        Me.FlowLayoutPanel5.Dock = System.Windows.Forms.DockStyle.Fill
        Me.FlowLayoutPanel5.Location = New System.Drawing.Point(438, 32)
        Me.FlowLayoutPanel5.Name = "FlowLayoutPanel5"
        Me.FlowLayoutPanel5.Size = New System.Drawing.Size(430, 23)
        Me.FlowLayoutPanel5.TabIndex = 3
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(3, 6)
        Me.Label6.Margin = New System.Windows.Forms.Padding(3, 6, 3, 0)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(53, 12)
        Me.Label6.TabIndex = 22
        Me.Label6.Text = "範囲選択"
        '
        'TextBox1
        '
        Me.TextBox1.BackColor = System.Drawing.SystemColors.Control
        Me.TextBox1.Location = New System.Drawing.Point(62, 3)
        Me.TextBox1.Name = "TextBox1"
        Me.TextBox1.ReadOnly = True
        Me.TextBox1.ShortcutsEnabled = False
        Me.TextBox1.Size = New System.Drawing.Size(180, 19)
        Me.TextBox1.TabIndex = 23
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(248, 6)
        Me.Label7.Margin = New System.Windows.Forms.Padding(3, 6, 3, 0)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(0, 12)
        Me.Label7.TabIndex = 24
        '
        'lblInstructions
        '
        Me.lblInstructions.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblInstructions.Location = New System.Drawing.Point(15, 12)
        Me.lblInstructions.Name = "lblInstructions"
        Me.lblInstructions.Size = New System.Drawing.Size(871, 40)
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
        Me.grid.Size = New System.Drawing.Size(871, 243)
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
        Me.folderPanel.Location = New System.Drawing.Point(15, 304)
        Me.folderPanel.Name = "folderPanel"
        Me.folderPanel.RowCount = 1
        Me.folderPanel.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.folderPanel.Size = New System.Drawing.Size(871, 34)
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
        Me.folder.Size = New System.Drawing.Size(715, 19)
        Me.folder.TabIndex = 1
        '
        'btnBrowse
        '
        Me.btnBrowse.Dock = System.Windows.Forms.DockStyle.Fill
        Me.btnBrowse.Location = New System.Drawing.Point(789, 3)
        Me.btnBrowse.Name = "btnBrowse"
        Me.btnBrowse.Size = New System.Drawing.Size(79, 28)
        Me.btnBrowse.TabIndex = 2
        Me.btnBrowse.Text = "参照…"
        Me.btnBrowse.UseVisualStyleBackColor = True
        '
        'buttons
        '
        Me.buttons.Controls.Add(Me.btnApply)
        Me.buttons.Controls.Add(Me.btnCapture)
        Me.buttons.Controls.Add(Me.btnRefresh)
        Me.buttons.Controls.Add(Me.btnFolderOpen)
        Me.buttons.Dock = System.Windows.Forms.DockStyle.Fill
        Me.buttons.Location = New System.Drawing.Point(15, 408)
        Me.buttons.Name = "buttons"
        Me.buttons.Size = New System.Drawing.Size(871, 30)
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
        Me.status.Location = New System.Drawing.Point(15, 473)
        Me.status.Name = "status"
        Me.status.Size = New System.Drawing.Size(871, 20)
        Me.status.TabIndex = 4
        '
        'FlowLayoutPanel1
        '
        Me.FlowLayoutPanel1.Controls.Add(Me.chkMaximizedEcecute)
        Me.FlowLayoutPanel1.Controls.Add(Me.chkTaskTray)
        Me.FlowLayoutPanel1.Controls.Add(Me.chkBufferClear)
        Me.FlowLayoutPanel1.Controls.Add(Me.chkMouseCursolEnable)
        Me.FlowLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.FlowLayoutPanel1.Location = New System.Drawing.Point(15, 444)
        Me.FlowLayoutPanel1.Name = "FlowLayoutPanel1"
        Me.FlowLayoutPanel1.Size = New System.Drawing.Size(871, 26)
        Me.FlowLayoutPanel1.TabIndex = 5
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
        'chkBufferClear
        '
        Me.chkBufferClear.AutoSize = True
        Me.chkBufferClear.Location = New System.Drawing.Point(274, 3)
        Me.chkBufferClear.Name = "chkBufferClear"
        Me.chkBufferClear.Size = New System.Drawing.Size(207, 16)
        Me.chkBufferClear.TabIndex = 8
        Me.chkBufferClear.Text = "バッファ一括貼り付け後、バッファをクリア"
        Me.chkBufferClear.UseVisualStyleBackColor = True
        '
        'chkMouseCursolEnable
        '
        Me.chkMouseCursolEnable.AutoSize = True
        Me.chkMouseCursolEnable.Location = New System.Drawing.Point(487, 3)
        Me.chkMouseCursolEnable.Name = "chkMouseCursolEnable"
        Me.chkMouseCursolEnable.Size = New System.Drawing.Size(129, 16)
        Me.chkMouseCursolEnable.TabIndex = 9
        Me.chkMouseCursolEnable.Text = "マウスカーソルを含める"
        Me.chkMouseCursolEnable.UseVisualStyleBackColor = True
        '
        'lblLicense
        '
        Me.lblLicense.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblLicense.Location = New System.Drawing.Point(15, 505)
        Me.lblLicense.Name = "lblLicense"
        Me.lblLicense.Size = New System.Drawing.Size(871, 48)
        Me.lblLicense.TabIndex = 6
        Me.lblLicense.Text = "2026.12.14 DesignedAnd Programed By T.Asechi Powerd By CodeX And ChatGPT" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Copyrig" &
    "ht (c) 2026 T.Asechi Licenced under the MIT License."
        Me.lblLicense.TextAlign = System.Drawing.ContentAlignment.BottomRight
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
        'tmrSplash
        '
        '
        'frmMain
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(901, 565)
        Me.Controls.Add(Me.mainLayout)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MinimumSize = New System.Drawing.Size(900, 460)
        Me.Name = "frmMain"
        Me.Text = "マルチモニターキャプチャ　Ver.0.95"
        Me.mainLayout.ResumeLayout(False)
        Me.TableLayoutPanel1.ResumeLayout(False)
        Me.FlowLayoutPanel2.ResumeLayout(False)
        Me.FlowLayoutPanel2.PerformLayout()
        Me.FlowLayoutPanel3.ResumeLayout(False)
        Me.FlowLayoutPanel3.PerformLayout()
        Me.FlowLayoutPanel4.ResumeLayout(False)
        Me.FlowLayoutPanel4.PerformLayout()
        Me.FlowLayoutPanel5.ResumeLayout(False)
        Me.FlowLayoutPanel5.PerformLayout()
        CType(Me.grid, System.ComponentModel.ISupportInitialize).EndInit()
        Me.folderPanel.ResumeLayout(False)
        Me.folderPanel.PerformLayout()
        Me.buttons.ResumeLayout(False)
        Me.buttons.PerformLayout()
        Me.FlowLayoutPanel1.ResumeLayout(False)
        Me.FlowLayoutPanel1.PerformLayout()
        Me.trayMenu.ResumeLayout(False)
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
    Friend WithEvents trayMenu As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents mnuTrayShow As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuTrayFolder As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuTrayExit As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents trayIcon As System.Windows.Forms.NotifyIcon
    Friend WithEvents FlowLayoutPanel1 As FlowLayoutPanel
    Friend WithEvents chkMaximizedEcecute As CheckBox
    Friend WithEvents chkTaskTray As CheckBox
    Friend WithEvents chkBufferClear As CheckBox
    Friend WithEvents lblLicense As Label
    Friend WithEvents tmrSplash As Timer
    Friend WithEvents chkMouseCursolEnable As CheckBox
    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
    Friend WithEvents FlowLayoutPanel2 As FlowLayoutPanel
    Friend WithEvents lblFolderShortcut As Label
    Friend WithEvents txtFolderShortcut As TextBox
    Friend WithEvents FlowLayoutPanel3 As FlowLayoutPanel
    Friend WithEvents lblFolderShortcutState As Label
    Friend WithEvents lblBufferResetShortcut As Label
    Friend WithEvents txtBufferResetShortcut As TextBox
    Friend WithEvents FlowLayoutPanel4 As FlowLayoutPanel
    Friend WithEvents Label2 As Label
    Friend WithEvents lblSwitchMouseCursol As Label
    Friend WithEvents txtSwitchMouseCursol As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents FlowLayoutPanel5 As FlowLayoutPanel
    Friend WithEvents Label6 As Label
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents Label7 As Label
End Class
