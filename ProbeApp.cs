using Microsoft.Maui.Controls;
using Microsoft.UI.Xaml.Media;
using Nalu;
using Syncfusion.Maui.Toolkit.NumericEntry;
using TextBox = Microsoft.UI.Xaml.Controls.TextBox;
using DependencyObject = Microsoft.UI.Xaml.DependencyObject;
namespace EditorIsolation;
public sealed class ProbeApp : Microsoft.Maui.Controls.Application
{
    private readonly string variant = Environment.GetEnvironmentVariable("EDUCATOR_PROBE_CASE")!;
    private readonly string log = Environment.GetEnvironmentVariable("EDUCATOR_PROBE_LOG")!;
    private readonly Grid host = new();
    private View? editor;
    private ToggleTemplate? toggle;
    private bool measuring;
    private bool started;
    public bool Editing => true;
    private void Write(string message) => System.IO.File.AppendAllText(log, DateTime.UtcNow.ToString("O")+" "+message+Environment.NewLine);
    protected override Microsoft.Maui.Controls.Window CreateWindow(Microsoft.Maui.IActivationState? activationState)
    {
        AppDomain.CurrentDomain.FirstChanceException += (_, e) =>
        {
            if (measuring && e.Exception is InvalidOperationException && e.Exception.Message.Contains("PlatformView", StringComparison.Ordinal))
                Write("THROW "+e.Exception);
        };
        host.BindingContext=this;
        if (variant.StartsWith("plain-", StringComparison.Ordinal) || variant.StartsWith("disconnect-", StringComparison.Ordinal)) host.Children.Add(CreateEditor());
        else
        {
            toggle = new ToggleTemplate { WhenTrue=new DataTemplate(CreateEditor), WhenFalse=new DataTemplate(() => new Label { Text="Cards" }) };
            toggle.SetBinding(ToggleTemplate.ValueProperty, new Binding(nameof(Editing)));
            host.Children.Add(toggle);
        }
        ContentPage page=new() { Content=host };
        page.Loaded += (_,_) => { if(!started) { started=true; page.Dispatcher.DispatchDelayed(TimeSpan.FromMilliseconds(600), Run); } };
        return new Microsoft.Maui.Controls.Window(page) { Title="Educator diagnostic - "+variant, Width=420, Height=240 };
    }
    private View CreateEditor()
    {
        editor=variant.EndsWith("-entry",StringComparison.Ordinal) ? new Entry { Text="6.50" } : new SfNumericEntry { Minimum=0, Maximum=10, Value=6.5, CustomFormat="0.00" };
        return new ContentView { Content=editor };
    }
    private static TextBox? FindBox(DependencyObject root)
    {
        if(root is TextBox box) return box;
        for(int index=0; index<VisualTreeHelper.GetChildrenCount(root); index++)
        {
            TextBox? child=FindBox(VisualTreeHelper.GetChild(root,index));
            if(child!=null) return child;
        }
        return null;
    }
    private async void Run()
    {
        try
        {
            if(editor?.Handler?.PlatformView is not DependencyObject native || FindBox(native) is not TextBox box) { Write("INCONCLUSIVE no realized native TextBox"); return; }
            bool focused=box.Focus(Microsoft.UI.Xaml.FocusState.Programmatic);
            await Task.Delay(150);
            Write("FOCUS "+focused+" state="+box.FocusState);
            if(!focused || box.FocusState==Microsoft.UI.Xaml.FocusState.Unfocused) { Write("INCONCLUSIVE"); return; }
            measuring=true;
            if(variant.StartsWith("switch-",StringComparison.Ordinal)) toggle!.Value=false;
            else if (variant.StartsWith("disconnect-", StringComparison.Ordinal)) Microsoft.Maui.ViewExtensions.DisconnectHandlers((Microsoft.Maui.IView)host.Children[0]);
            else host.Children.Clear();
            await Task.Delay(600);
            Write("END");
        }
        catch(Exception e) { Write("ESCAPED "+e); }
        finally { measuring=false; Environment.Exit(0); }
    }
}