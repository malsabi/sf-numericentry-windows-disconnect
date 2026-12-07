# Focused SfNumericEntry throws during Windows handler disconnection

The included project runs against Syncfusion.Maui.Toolkit 1.0.13, Microsoft.Maui.Controls 10.0.110 and Nalu.Maui.Layouts 10.7.9. The SDK and workload set are pinned to 10.0.202. The 1.0.12 and 1.0.13 probes used WindowsSdkPackageVersion 10.0.19041.87. The 1.0.11 probe used the original project default (10.0.19041.57). To repeat an older matrix, select its Toolkit package version in Probe.csproj and omit the projection override for 1.0.11.

All eight matrix scenarios ran once per version on Windows x64, using the same ProbeApp.cs. Each confirmed that the native TextBox had focus. With SfNumericEntry, a template switch and removal of its template parent logged a first-chance InvalidOperationException and subsequently returned. Direct MAUI DisconnectHandlers on a containing ContentView threw the exception to the caller. The direct case uses no Nalu template, grading code, event handler supplied by the consuming view, or data service. Clearing the host normally passed. Plain MAUI Entry passed all four comparisons.

The direct case reports SfNumericEntry.TextBoxOnLostFocus, OnLostFocus, UpdateValue and UpdateDisplayText, leading to MAUI EntryHandler.MapCursorPosition accessing a disconnected platform view. We request guidance on supported control teardown and whether this requires a Toolkit or coordinated MAUI fix. This harness captures the focused-control exception. The original application's terminating stack was unavailable.

The logs under results are actual per-version outputs. Local source paths have been removed from stack traces. The harness catches exceptions and exits by design. Read its log for the actual outcome.

## Run

On Windows with .NET 10 and the MAUI Windows workload installed, use PowerShell from the extracted project folder:

```powershell
dotnet build Probe.csproj -c Release
$env:EDUCATOR_PROBE_CASE = 'disconnect-numeric'
$env:EDUCATOR_PROBE_LOG = Join-Path (Get-Location) 'result.log'
Start-Process '.\bin\Release\net10.0-windows10.0.19041.0\win-x64\Probe.exe' -Wait
Get-Content $env:EDUCATOR_PROBE_LOG
```

Compare with disconnect-entry, switch-entry, switch-numeric, parent-entry, parent-numeric, plain-entry and plain-numeric. The program focuses the real WinUI textbox before the action. END means the action returned and queued callbacks had time to run. A THROW before END still counts as a failure. ESCAPED records an exception propagated to the caller. INCONCLUSIVE means native focus could not be established. Delays in this diagnostic allow observation; none are proposed for the product.

Expected: teardown of a focused numeric input completes without updating a disconnected native text box.
Observed direct numeric stack: SfNumericEntry.TextBoxOnLostFocus -> OnLostFocus -> UpdateValue -> UpdateDisplayText -> EntryHandler.MapCursorPosition -> PlatformView cannot be null here.

## ValueChangeMode comparison

The main matrix uses the control default. Five additional 1.0.13 cases use the app setting. Add ValueChangeMode=ValueChangeMode.OnKeyFocus to the SfNumericEntry initializer in ProbeApp.cs. Run disconnect-numeric, switch-numeric, parent-numeric, plain-numeric and disconnect-entry. These five logs have the OnKeyFocus prefix.
