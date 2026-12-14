$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Windows.Forms
$projectRoot = Join-Path $PSScriptRoot '..\マルチモニター特化型スクリーンキャプチャアプリ'
$assembly = [Reflection.Assembly]::LoadFile([IO.Path]::GetFullPath((Join-Path $projectRoot 'bin\Verification\マルチモニター特化型スクリーンキャプチャアプリ.exe')))
$formType = $assembly.GetTypes() | Where-Object { $_.Name -eq 'frmMain' }
# Exercise Show/Hide requests without displaying a test window on the user's desktop.
$testAssemblyName = New-Object Reflection.AssemblyName('TrayTestAssembly')
$testAssembly = [AppDomain]::CurrentDomain.DefineDynamicAssembly($testAssemblyName, [Reflection.Emit.AssemblyBuilderAccess]::Run)
$testModule = $testAssembly.DefineDynamicModule('TrayTests')
$testType = $testModule.DefineType('HiddenCaptureTestForm', [Reflection.TypeAttributes]::Public, $formType)
$testType.DefineDefaultConstructor([Reflection.MethodAttributes]::Public) | Out-Null
$visibleField = $testType.DefineField('RequestedVisible', [bool], [Reflection.FieldAttributes]::Public)
$visibilityMethod = $testType.DefineMethod('SetVisibleCore', [Reflection.MethodAttributes]'Family, Virtual, HideBySig', [void], [type[]]@([bool]))
$baseVisibility = [Windows.Forms.Form].GetMethod('SetVisibleCore', [Reflection.BindingFlags]'Instance, NonPublic')
$il = $visibilityMethod.GetILGenerator()
$il.Emit([Reflection.Emit.OpCodes]::Ldarg_0)
$il.Emit([Reflection.Emit.OpCodes]::Ldarg_1)
$il.Emit([Reflection.Emit.OpCodes]::Stfld, $visibleField)
$il.Emit([Reflection.Emit.OpCodes]::Ldarg_0)
$il.Emit([Reflection.Emit.OpCodes]::Ldc_I4_0)
$il.Emit([Reflection.Emit.OpCodes]::Call, $baseVisibility)
$il.Emit([Reflection.Emit.OpCodes]::Ret)
$testType.DefineMethodOverride($visibilityMethod, $baseVisibility)
$transferType = [Action[Windows.Forms.DataObject]]
$transferField = $testType.DefineField('ImageTransfer', $transferType, [Reflection.FieldAttributes]::Public)
$transferMethod = $testType.DefineMethod('WriteCaptureClipboard', [Reflection.MethodAttributes]'Family, Virtual, HideBySig', [void], [type[]]@([Windows.Forms.DataObject]))
$transferIl = $transferMethod.GetILGenerator()
$transferIl.Emit([Reflection.Emit.OpCodes]::Ldarg_0)
$transferIl.Emit([Reflection.Emit.OpCodes]::Ldfld, $transferField)
$transferIl.Emit([Reflection.Emit.OpCodes]::Ldarg_1)
$transferIl.Emit([Reflection.Emit.OpCodes]::Callvirt, $transferType.GetMethod('Invoke'))
$transferIl.Emit([Reflection.Emit.OpCodes]::Ret)
$testType.DefineMethodOverride($transferMethod, $formType.GetMethod('WriteCaptureClipboard', [Reflection.BindingFlags]'Instance, NonPublic'))
$clearMethod = $testType.DefineMethod('ClearCaptureClipboard', [Reflection.MethodAttributes]'Family, Virtual, HideBySig', [void], [type[]]@())
$clearIl = $clearMethod.GetILGenerator()
$clearIl.Emit([Reflection.Emit.OpCodes]::Ret)
$testType.DefineMethodOverride($clearMethod, $formType.GetMethod('ClearCaptureClipboard', [Reflection.BindingFlags]'Instance, NonPublic'))
$hiddenFormType = $testType.CreateType()
$flags = [Reflection.BindingFlags]'Instance, NonPublic'
$testRoot = Join-Path $projectRoot 'bin\Verification\LogicalMonitorTest'
[IO.Directory]::CreateDirectory($testRoot) | Out-Null
$configPath = Join-Path $testRoot 'settings.xml'
$primary = [Windows.Forms.Screen]::PrimaryScreen.DeviceName
$shortcut = [int]([Windows.Forms.Keys]::Control -bor [Windows.Forms.Keys]::Alt -bor [Windows.Forms.Keys]::NumPad3)
$xml = New-Object Xml.XmlDocument
$xml.LoadXml('<Settings><Folder/><Shortcut Index="3" Keys="0" Device="" Name="縦モニタ"/></Settings>')
$xml.SelectSingleNode('/Settings/Folder').InnerText = [string]$testRoot
$xml.Settings.Shortcut.SetAttribute('Device', $primary)
$xml.Settings.Shortcut.SetAttribute('Keys', $shortcut.ToString())
$xml.Save($configPath)

function Assert($condition, $message) {
    if (-not $condition) { throw $message }
}
function New-TestForm {
    $instance = [Activator]::CreateInstance($hiddenFormType)
    Assert ($instance.Controls.Count -eq 1) 'Designer did not create the main layout.'
    $designerGrid = $formType.GetProperty('grid', $flags).GetValue($instance, $null)
    Assert ($designerGrid.Columns.Count -eq 5) 'Designer did not create the monitor columns.'
    Assert ($designerGrid.Rows.Count -eq 0) 'Runtime monitor rows leaked into the designer.'
    Assert ($instance.Icon -ne $null) 'Designer icon resource was not loaded.'
    $formType.GetField('settingsPath', $flags).SetValue($instance, $configPath)
    $formType.GetMethod('frmMain_Load', $flags).Invoke($instance, @($null, [EventArgs]::Empty)) | Out-Null
    return $instance
}

$form = $null
$reloaded = $null
try {
    $form = New-TestForm
    $grid = $formType.GetProperty('grid', $flags).GetValue($form, $null)
    $helpText = $formType.GetMethod('BuildSplashShortcuts', $flags).Invoke($form, @())
    Assert ($helpText -match '(\r?\n){2}[^\r\n]*H: ヘルプ表示／非表示$') 'Help shortcut did not follow a blank line.'
    $helpField = $formType.GetField('frmSplash', $flags)
    $helpTimer = $formType.GetProperty('tmrSplash', $flags).GetValue($form, $null)
    $toggleHelp = $formType.GetMethod('ToggleSplash', $flags)
    Assert $helpTimer.Enabled 'Startup splash lost auto-close.'
    $startupSplash = $helpField.GetValue($form)
    $toggleHelp.Invoke($form, @()) | Out-Null
    Assert ($startupSplash.IsDisposed -and -not $helpTimer.Enabled) 'Toggle did not close startup splash and stop its timer.'
    $helpMessage = [Windows.Forms.Message]::Create($form.Handle, 0x312, [IntPtr]204, [IntPtr]::Zero)
    $formType.GetMethod('WndProc', $flags).Invoke($form, @($helpMessage)) | Out-Null
    $helpSplash = $helpField.GetValue($form)
    Assert ($null -ne $helpSplash -and $helpSplash.Visible -and -not $helpTimer.Enabled) 'Help hotkey did not open persistent help.'
    $toggleHelp.Invoke($form, @()) | Out-Null
    Assert $helpSplash.IsDisposed 'Help hotkey did not close help.'
    $connectedCount = [Windows.Forms.Screen]::AllScreens.Length
    foreach ($row in $grid.Rows) {
        Assert ($row.Visible -eq ($row.Index -le $connectedCount)) 'Monitor table visibility does not match connected count.'
    }
    # Refresh must move selection out of a row that is about to be hidden.
    if ($connectedCount -lt 9) {
        $grid.Rows[9].Visible = $true
        $grid.CurrentCell = $grid.Rows[9].Cells['Number']
        $formType.GetMethod('RefreshDeviceChoices', $flags).Invoke($form, @()) | Out-Null
        Assert (-not $grid.Rows[9].Visible -and $grid.CurrentRow.Index -eq 0) 'Refresh left selection in a hidden row.'
    }
    $cursorOption = $formType.GetProperty('chkMouseCursolEnable', $flags).GetValue($form, $null)
    Assert (-not $cursorOption.Checked) 'Legacy settings unexpectedly enabled cursor capture.'
    $cursorOption.Checked = $true
    $cursorKeyField = $formType.GetField('cursorShortcut', $flags)
    $regionKeyField = $formType.GetField('regionShortcut', $flags)
    $modifiers = [Windows.Forms.Keys]::Control -bor [Windows.Forms.Keys]::Shift -bor [Windows.Forms.Keys]::Alt
    Assert ($cursorKeyField.GetValue($form) -eq ($modifiers -bor [Windows.Forms.Keys]::G)) 'Wrong default cursor key.'
    Assert ($regionKeyField.GetValue($form) -eq ($modifiers -bor [Windows.Forms.Keys]::R)) 'Wrong default region key.'
    $cursorBox = $formType.GetProperty('txtSwitchMouseCursol', $flags).GetValue($form, $null)
    $regionBox = $formType.GetProperty('TextBox1', $flags).GetValue($form, $null)
    $cursorKey = [Windows.Forms.Keys]($modifiers -bor [Windows.Forms.Keys]::F20)
    $regionKey = [Windows.Forms.Keys]($modifiers -bor [Windows.Forms.Keys]::F21)
    foreach ($pair in @(@($cursorBox, $cursorKey), @($regionBox, $regionKey))) {
        $event = New-Object Windows.Forms.KeyEventArgs($pair[1])
        $formType.GetMethod('EditExtraShortcut', $flags).Invoke($form, @($pair[0], $event.PSObject.BaseObject)) | Out-Null
    }
    Assert ($cursorKeyField.GetValue($form) -eq $cursorKey -and $regionKeyField.GetValue($form) -eq $regionKey) 'Extra shortcut edit failed.'
    $regionKeyField.SetValue($form, $cursorKey)
    $collision = $false
    try { $formType.GetMethod('BuildSettings', $flags).Invoke($form, @()) | Out-Null } catch { $collision = $true }
    Assert $collision 'Extra shortcut collision was accepted.'
    $regionKeyField.SetValue($form, $regionKey)
    # A cursor hotkey toggles the existing option without capturing an image.
    $message = [Windows.Forms.Message]::Create($form.Handle, 0x312, [IntPtr]202, [IntPtr]::Zero)
    $formType.GetMethod('WndProc', $flags).Invoke($form, @($message)) | Out-Null
    Assert (-not $cursorOption.Checked) 'Cursor hotkey did not toggle the option.'
    $cursorOption.Checked = $true
    $selectorType = $assembly.GetTypes() | Where-Object { $_.Name -eq 'RegionSelectionForm' }
    $normalize = $selectorType.GetMethod('SelectionRectangle', [Reflection.BindingFlags]'Static,NonPublic')
    $rect = $normalize.Invoke($null, @([Drawing.Point]::new(90, 70), [Drawing.Point]::new(-20, 10), [Drawing.Size]::new(100, 100)))
    Assert ($rect -eq [Drawing.Rectangle]::new(0, 10, 90, 60)) 'Reverse drag or edge clipping failed.'
    $selectorImage = New-Object Drawing.Bitmap(100, 100)
    $selector = [Activator]::CreateInstance($selectorType, @($selectorImage.PSObject.BaseObject, [Drawing.Rectangle]::new(-100, -100, 100, 100)))
    try {
        $down = New-Object Windows.Forms.MouseEventArgs([Windows.Forms.MouseButtons]::Left, 1, 80, 70, 0)
        $up = New-Object Windows.Forms.MouseEventArgs([Windows.Forms.MouseButtons]::Left, 1, 20, 10, 0)
        $selectorType.GetMethod('OnMouseDown', $flags).Invoke($selector, @($down.PSObject.BaseObject)) | Out-Null
        $selectorType.GetMethod('OnMouseUp', $flags).Invoke($selector, @($up.PSObject.BaseObject)) | Out-Null
        Assert ($selector.Selection -eq [Drawing.Rectangle]::new(20, 10, 60, 60)) 'Mouse drag produced the wrong crop.'
        Assert ($selector.DialogResult -eq [Windows.Forms.DialogResult]::OK) 'Mouse release did not confirm selection.'
        # Cached native rectangles: smaller child wins within the front window.
        $windows = $selectorType.GetField('windows', $flags).GetValue($selector)
        $windows.Clear()
        $windowType = $selectorType.GetNestedType('WindowRegion', [Reflection.BindingFlags]::NonPublic)
        $window = [Activator]::CreateInstance($windowType, $true)
        $windowType.GetField('Bounds').SetValue($window, [Drawing.Rectangle]::new(-100, -100, 100, 100))
        $children = $windowType.GetField('Children').GetValue($window)
        $children.Add([Drawing.Rectangle]::new(-90, -90, 60, 60))
        $children.Add([Drawing.Rectangle]::new(-80, -80, 20, 20))
        $windows.Add($window)
        $selector.DialogResult = [Windows.Forms.DialogResult]::None
        $click = New-Object Windows.Forms.MouseEventArgs([Windows.Forms.MouseButtons]::Left, 1, 25, 25, 0)
        $selectorType.GetMethod('OnMouseDown', $flags).Invoke($selector, @($click.PSObject.BaseObject)) | Out-Null
        $selectorType.GetMethod('OnMouseUp', $flags).Invoke($selector, @($click.PSObject.BaseObject)) | Out-Null
        Assert ($selector.Selection -eq [Drawing.Rectangle]::new(20, 20, 20, 20)) 'Element click lost child bounds or negative-coordinate translation.'
        Assert ($selector.DialogResult -eq [Windows.Forms.DialogResult]::OK) 'Element click did not confirm capture.'
        $escape = New-Object Windows.Forms.KeyEventArgs([Windows.Forms.Keys]::Escape)
        $selectorType.GetMethod('OnKeyDown', $flags).Invoke($selector, @($escape.PSObject.BaseObject)) | Out-Null
        Assert ($selector.DialogResult -eq [Windows.Forms.DialogResult]::Cancel) 'Escape did not cancel selection.'
    } finally { $selector.Dispose(); $selectorImage.Dispose() }
    # Exercise native drawing without moving the user's cursor or capturing the desktop.
    $cursorBitmap = New-Object Drawing.Bitmap(128, 128)
    $cursorGraphics = [Drawing.Graphics]::FromImage($cursorBitmap)
    try {
        $position = [Windows.Forms.Cursor]::Position
        $cursorBounds = New-Object Drawing.Rectangle(($position.X - 64), ($position.Y - 64), 128, 128)
        $formType.GetMethod('DrawCaptureCursor', $flags).Invoke($form, @($cursorGraphics, $cursorBounds)) | Out-Null
        # The DC must be released so managed drawing remains usable afterwards.
        $cursorGraphics.Clear([Drawing.Color]::Red)
    } finally {
        $cursorGraphics.Dispose()
        $cursorBitmap.Dispose()
    }
    $resolve = $formType.GetMethod('CaptureTargets', $flags)
    $buffer = $formType.GetField('screenBuffer', $flags).GetValue($form)
    $addCapture = $formType.GetMethod('AddCapturedFile', $flags)
    $resetCapture = $formType.GetMethod('ResetCaptureBuffer', $flags)
    $first = [IO.Path]::GetFullPath((Join-Path $testRoot 'first.png'))
    $second = [IO.Path]::GetFullPath((Join-Path $testRoot 'second.png'))
    $testBitmap = New-Object Drawing.Bitmap(1, 1)
    $testBitmap.SetPixel(0, 0, [Drawing.Color]::Red)
    $testBitmap.Save($first, [Drawing.Imaging.ImageFormat]::Png)
    $testBitmap.Save($second, [Drawing.Imaging.ImageFormat]::Png)
    $script:clipboardFormats = New-Object 'Collections.Generic.List[string]'
    $script:lastFiles = $null
    $form.ImageTransfer = [Action[Windows.Forms.DataObject]] {
        param($data)
        if ($data.GetDataPresent([Windows.Forms.DataFormats]::FileDrop)) {
            $script:clipboardFormats.Add('files')
            $script:lastFiles = $data.GetFileDropList()
        } elseif ($data.ContainsImage()) {
            $script:clipboardFormats.Add('image')
        } else { throw 'Unexpected clipboard format' }
    }
    $addCapture.Invoke($form, @($testBitmap.PSObject.BaseObject, $first)) | Out-Null
    Assert ($script:clipboardFormats[0] -eq 'image' -and $buffer.Count -eq 1) 'First capture was not published as an image.'
    $addCapture.Invoke($form, @($testBitmap.PSObject.BaseObject, $second)) | Out-Null
    Assert ($script:clipboardFormats[1] -eq 'files') 'Second capture was not published as files.'
    Assert ($script:lastFiles.Count -eq 2 -and $script:lastFiles[0] -eq $first -and $script:lastFiles[1] -eq $second) 'Cumulative list lost capture order or the first image.'
    $form.ImageTransfer = [Action[Windows.Forms.DataObject]] { param($data) throw 'Simulated clipboard failure' }
    try { $addCapture.Invoke($form, @($testBitmap.PSObject.BaseObject, $first)) | Out-Null } catch { }
    Assert ($buffer.Count -eq 2) 'Failed clipboard update changed the batch.'
    $resetCapture.Invoke($form, @()) | Out-Null
    Assert ($buffer.Count -eq 0) 'Reset did not clear the batch.'
    Assert ([IO.File]::Exists($first) -and [IO.File]::Exists($second)) 'Reset removed saved PNGs.'
    $form.ImageTransfer = [Action[Windows.Forms.DataObject]] { param($data) Assert ($data.ContainsImage()) 'Capture after reset was not an image.' }
    $addCapture.Invoke($form, @($testBitmap.PSObject.BaseObject, $first)) | Out-Null
    $testBitmap.Dispose()
    $clearOption = $formType.GetProperty('chkBufferClear', $flags).GetValue($form, $null)
    $pastedField = $formType.GetField('bufferPasted', $flags)
    $prepare = $formType.GetMethod('ClearPastedBuffer', $flags)
    Assert (-not $clearOption.Checked) 'Legacy settings unexpectedly enabled automatic reset.'
    $pastedField.SetValue($form, $true)
    $prepare.Invoke($form, @()) | Out-Null
    Assert ($buffer.Count -eq 1) 'Disabled option cleared the buffer.'
    $clearOption.Checked = $true
    Assert ($formType.GetField('keyboardHook', $flags).GetValue($form) -ne [IntPtr]::Zero) 'Paste monitoring did not start.'
    $prepare.Invoke($form, @()) | Out-Null
    Assert ($buffer.Count -eq 1) 'Unpasted buffer was cleared.'
    $pastedField.SetValue($form, $true)
    $prepare.Invoke($form, @()) | Out-Null
    Assert ($buffer.Count -eq 0 -and -not $pastedField.GetValue($form)) 'Pasted buffer did not start a fresh batch.'
    Assert ([IO.File]::Exists($first)) 'Automatic reset removed the PNG.'
    $clearOption.Checked = $false
    Assert ($formType.GetField('keyboardHook', $flags).GetValue($form) -eq [IntPtr]::Zero) 'Paste monitoring was not stopped.'
    $clearOption.Checked = $true
    $resetCapture.Invoke($form, @()) | Out-Null
    $bufferKey = [Windows.Forms.Keys]([int][Windows.Forms.Keys]::Control -bor [int][Windows.Forms.Keys]::Alt -bor [int][Windows.Forms.Keys]::F22)
    $formType.GetField('bufferResetShortcut', $flags).SetValue($form, $bufferKey)
    $trayOption = $formType.GetProperty('chkTaskTray', $flags).GetValue($form, $null)
    $startupOption = $formType.GetProperty('chkMaximizedEcecute', $flags).GetValue($form, $null)
    $applyStartup = $formType.GetMethod('ApplyStartupWindowState', $flags)
    Assert (-not $startupOption.Checked) 'Legacy settings unexpectedly enabled startup minimization.'
    $applyStartup.Invoke($form, @()) | Out-Null
    Assert ($form.WindowState -eq [Windows.Forms.FormWindowState]::Normal) 'Disabled startup option changed the window state.'
    $startupOption.Checked = $true
    Assert ($form.WindowState -eq [Windows.Forms.FormWindowState]::Normal) 'Changing the startup option minimized the current session.'
    $applyStartup.Invoke($form, @()) | Out-Null
    Assert ($form.WindowState -eq [Windows.Forms.FormWindowState]::Minimized) 'Startup option did not minimize the window.'
    $form.WindowState = [Windows.Forms.FormWindowState]::Normal
    $trayIcon = $formType.GetProperty('trayIcon', $flags).GetValue($form, $null)
    $storedField = $formType.GetField('hiddenToTray', $flags)
    $activeKeys = $formType.GetField('activeKeys', $flags).GetValue($form)
    $hotKeyCount = $activeKeys.Count
    Assert (-not $trayOption.Checked) 'Legacy settings unexpectedly enabled minimize-to-tray.'
    $form.WindowState = [Windows.Forms.FormWindowState]::Minimized
    $formType.GetMethod('UpdateTrayStorage', $flags).Invoke($form, @()) | Out-Null
    Assert (-not $trayIcon.Visible) 'Disabled tray option still added a tray icon.'
    $trayOption.Checked = $true
    Assert ($trayIcon.Visible -and $storedField.GetValue($form)) 'Minimized form was not stored in the tray.'
    Assert ($activeKeys.Count -eq $hotKeyCount) 'Moving to the tray changed registered hotkeys.'
    $formType.GetMethod('RestoreFromTray', $flags).Invoke($form, @()) | Out-Null
    Assert ($form.RequestedVisible -and -not $trayIcon.Visible) 'Tray restore did not show the form and remove the icon.'
    Assert ($form.WindowState -eq [Windows.Forms.FormWindowState]::Normal) 'Tray restore did not restore normal window state.'
    $formType.GetField('previousWindowState', $flags).SetValue($form, [Windows.Forms.FormWindowState]::Maximized)
    $form.WindowState = [Windows.Forms.FormWindowState]::Minimized
    $formType.GetMethod('UpdateTrayStorage', $flags).Invoke($form, @()) | Out-Null
    $formType.GetMethod('RestoreFromTray', $flags).Invoke($form, @()) | Out-Null
    Assert ($form.WindowState -eq [Windows.Forms.FormWindowState]::Maximized) 'Tray restore lost maximized state.'
    $folderKeyField = $formType.GetField('folderShortcut', $flags)
    $appliedFolderKeyField = $formType.GetField('appliedFolderShortcut', $flags)
    $defaultFolderKey = [int]([Windows.Forms.Keys]::Control -bor [Windows.Forms.Keys]::Alt -bor [Windows.Forms.Keys]::Shift -bor [Windows.Forms.Keys]::A)
    Assert ([int]$folderKeyField.GetValue($form) -eq $defaultFolderKey) 'Legacy settings did not receive the default folder shortcut.'
    $folderKey = [int]([Windows.Forms.Keys]::Control -bor [Windows.Forms.Keys]::Alt -bor [Windows.Forms.Keys]::F23)
    $keyEvent = New-Object Windows.Forms.KeyEventArgs([Windows.Forms.Keys]$folderKey)
    $formType.GetMethod('EditFolderShortcut', $flags).Invoke($form, @($null, $keyEvent.PSObject.BaseObject)) | Out-Null
    Assert ([int]$folderKeyField.GetValue($form) -eq $folderKey) 'Folder shortcut edit was not accepted.'
    Assert ([int]$appliedFolderKeyField.GetValue($form) -eq $defaultFolderKey) 'Unapplied folder shortcut changed the active key.'
    $folderKeyField.SetValue($form, [Windows.Forms.Keys]$shortcut)
    $duplicateRejected = $false
    try { $formType.GetMethod('BuildSettings', $flags).Invoke($form, @()) | Out-Null } catch { $duplicateRejected = $_.Exception.InnerException -is [ArgumentException] }
    Assert $duplicateRejected 'Folder/capture shortcut collision was not rejected.'
    $folderKeyField.SetValue($form, [Windows.Forms.Keys]$folderKey)
    $targets = $resolve.Invoke($form, @([int]3))
    Assert ($targets[0].DeviceName -eq $primary) 'Logical slot 3 did not resolve to its assigned monitor.'
    Assert ($grid.Rows[3].Cells['DisplayName'].Value -eq '縦モニタ') 'Friendly name was not restored.'
    Assert ([int]$grid.Rows[3].Tag.Shortcut -eq $shortcut) 'NumPad3 shortcut was not restored.'
    $all = $resolve.Invoke($form, @([int]0))
    Assert ($all.Length -eq [Windows.Forms.Screen]::AllScreens.Length) 'All-monitor capture changed.'

    # Empty physical target is an intentional unassignment. It must not affect the active mapping until saved.
    $grid.Rows[3].Cells['Device'].Value = ''
    $targets = $resolve.Invoke($form, @([int]3))
    Assert ($targets[0].DeviceName -eq $primary) 'An unapplied edit changed the capture target.'
    $grid.Rows[3].Cells['DisplayName'].Value = '未割当テスト'
    $formType.GetMethod('SaveSettings', $flags).Invoke($form, @($null, [EventArgs]::Empty)) | Out-Null
    Assert ([int]$appliedFolderKeyField.GetValue($form) -eq $folderKey) 'Saved folder shortcut was not applied.'
    $rejected = $false
    try { $resolve.Invoke($form, @([int]3)) | Out-Null } catch { $rejected = $_.Exception.InnerException -is [InvalidOperationException] }
    Assert $rejected 'Unassigned slot silently fell back to a different monitor.'
    $form.Dispose()
    $form = $null

    $reloaded = New-TestForm
    Assert ($cursorKeyField.GetValue($reloaded) -eq $cursorKey) 'Cursor shortcut did not survive save/load.'
    Assert ($regionKeyField.GetValue($reloaded) -eq $regionKey) 'Region shortcut did not survive save/load.'
    Assert ($formType.GetProperty('chkMouseCursolEnable', $flags).GetValue($reloaded, $null).Checked) 'Cursor option was not restored.'
    Assert ($formType.GetProperty('chkBufferClear', $flags).GetValue($reloaded, $null).Checked) 'Automatic reset option was not restored.'
    Assert ($formType.GetField('bufferResetShortcut', $flags).GetValue($reloaded) -eq $bufferKey) 'Buffer shortcut did not survive settings round-trip.'
    Assert ($formType.GetProperty('chkTaskTray', $flags).GetValue($reloaded, $null).Checked) 'Minimize-to-tray option was not restored.'
    Assert ($formType.GetProperty('chkMaximizedEcecute', $flags).GetValue($reloaded, $null).Checked) 'Startup option was not restored.'
    $applyStartup.Invoke($reloaded, @()) | Out-Null
    Assert ($reloaded.WindowState -eq [Windows.Forms.FormWindowState]::Minimized) 'Reloaded startup option did not minimize.'
    Assert ($formType.GetProperty('trayIcon', $flags).GetValue($reloaded, $null).Visible) 'Combined startup/tray options did not store the window in the tray.'
    $formType.GetMethod('RestoreFromTray', $flags).Invoke($reloaded, @()) | Out-Null
    Assert ($reloaded.WindowState -eq [Windows.Forms.FormWindowState]::Normal) 'Startup option prevented later restoration.'
    Assert ([int]$folderKeyField.GetValue($reloaded) -eq $folderKey) 'Folder shortcut was not restored.'
    $grid = $formType.GetProperty('grid', $flags).GetValue($reloaded, $null)
    Assert ($grid.Rows[3].Cells['Device'].Value -eq '') 'Empty assignment was not preserved.'
    Assert ($grid.Rows[3].Cells['DisplayName'].Value -eq '未割当テスト') 'Edited name was not saved.'
    Assert ([int]$grid.Rows[3].Tag.Shortcut -eq $shortcut) 'Edited settings lost the NumPad shortcut.'

    $reloaded.Dispose()
    $reloaded = $null
    $xml.Load($configPath)
    $xml.Settings.Shortcut | Where-Object { $_.Index -eq '3' } | ForEach-Object { $_.SetAttribute('Device', '\\.\DISPLAY_TEST_DISCONNECTED') }
    $xml.Save($configPath)
    $reloaded = New-TestForm
    $grid = $formType.GetProperty('grid', $flags).GetValue($reloaded, $null)
    Assert ($grid.Rows[3].Cells['State'].Value -eq '未接続') 'Disconnected monitor was not marked offline.'
    Assert ($grid.Rows[3].Cells['Device'].Value -eq '\\.\DISPLAY_TEST_DISCONNECTED') 'Disconnected assignment was lost.'
    $trayOption = $formType.GetProperty('chkTaskTray', $flags).GetValue($reloaded, $null)
    $trayIcon = $formType.GetProperty('trayIcon', $flags).GetValue($reloaded, $null)
    $reloaded.WindowState = [Windows.Forms.FormWindowState]::Minimized
    $formType.GetMethod('UpdateTrayStorage', $flags).Invoke($reloaded, @()) | Out-Null
    $formType.GetField('busy', $flags).SetValue($reloaded, $true)
    $closing = New-Object Windows.Forms.FormClosingEventArgs([Windows.Forms.CloseReason]::WindowsShutDown, $false)
    $formType.GetMethod('OnFormClosing', $flags).Invoke($reloaded, @($closing.PSObject.BaseObject)) | Out-Null
    Assert (-not $closing.Cancel) 'Capture blocked Windows shutdown.'
    Assert (-not $trayIcon.Visible) 'Shutdown left the tray icon visible.'
    $reloaded.Dispose()
    $reloaded = New-TestForm
    $trayIcon = $formType.GetProperty('trayIcon', $flags).GetValue($reloaded, $null)
    $reloaded.WindowState = [Windows.Forms.FormWindowState]::Minimized
    $formType.GetMethod('UpdateTrayStorage', $flags).Invoke($reloaded, @()) | Out-Null
    $formType.GetField('busy', $flags).SetValue($reloaded, $true)
    $formType.GetMethod('ExitFromTray', $flags).Invoke($reloaded, @($null, [EventArgs]::Empty)) | Out-Null
    Assert ($reloaded.IsDisposed) 'Tray Exit did not close during capture.'
    Assert (-not $trayIcon.Visible) 'Tray Exit left the tray icon visible.'
    Write-Output 'PASS: startup minimization default/off/on, persistence, tray combination and restore; existing monitor, folder hotkey, tray and shutdown checks.'
} finally {
    if ($null -ne $form) { $form.Dispose() }
    if ($null -ne $reloaded) { $reloaded.Dispose() }
}
