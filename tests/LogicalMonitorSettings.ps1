$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Windows.Forms
$projectRoot = Join-Path $PSScriptRoot '..\マルチモニター特化型スクリーンキャプチャアプリ'
$assembly = [Reflection.Assembly]::LoadFile([IO.Path]::GetFullPath((Join-Path $projectRoot 'bin\Verification\マルチモニター特化型スクリーンキャプチャアプリ.exe')))
$formType = $assembly.GetTypes() | Where-Object { $_.Name -eq 'Form1' }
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
    $formType.GetMethod('Form1_Load', $flags).Invoke($instance, @($null, [EventArgs]::Empty)) | Out-Null
    return $instance
}

$form = $null
$reloaded = $null
try {
    $form = New-TestForm
    $grid = $formType.GetProperty('grid', $flags).GetValue($form, $null)
    $resolve = $formType.GetMethod('CaptureTargets', $flags)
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
    $defaultFolderKey = [int]([Windows.Forms.Keys]::Control -bor [Windows.Forms.Keys]::Alt -bor [Windows.Forms.Keys]::O)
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
