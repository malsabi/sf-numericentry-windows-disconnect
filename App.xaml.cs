using Microsoft.Maui;
using Microsoft.Maui.Hosting;
using Nalu;
using Syncfusion.Maui.Toolkit.Hosting;
namespace EditorIsolation;
public partial class WinApp : MauiWinUIApplication
{
    public WinApp() { InitializeComponent(); }
    protected override MauiApp CreateMauiApp() => MauiApp.CreateBuilder().UseMauiApp<ProbeApp>().UseNaluLayouts().ConfigureSyncfusionToolkit().Build();
}