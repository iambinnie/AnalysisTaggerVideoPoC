using AnalysisTaggerVideoPoC.ViewModels;

namespace AnalysisTaggerVideoPoC.Pages;

public partial class VideoPoCPage : ContentPage
{
    public VideoPoCPage(VideoPoCViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
        System.Diagnostics.Debug.WriteLine($"BindingContext set: {BindingContext != null}");
        System.Diagnostics.Debug.WriteLine($"ViewModel type: {BindingContext?.GetType().Name}");
    }

    private void OnTestClicked(object sender, EventArgs e)
    {
        System.Diagnostics.Debug.WriteLine("Button clicked!");
    }
}