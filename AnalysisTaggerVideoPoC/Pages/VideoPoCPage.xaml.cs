using AnalysisTaggerVideoPoC.ViewModels;
using CommunityToolkit.Maui.Views;

namespace AnalysisTaggerVideoPoC.Pages;

public partial class VideoPoCPage : ContentPage
{
    public VideoPoCPage(VideoPoCViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;

        // Pass MediaElement reference to ViewModel after controls are initialised
        viewModel.SetMediaElement(MediaElementControl);
    }

    private void OnTestClicked(object sender, EventArgs e)
    {
        System.Diagnostics.Debug.WriteLine("Button clicked!");
    }
}