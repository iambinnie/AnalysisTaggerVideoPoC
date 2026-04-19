using AnalysisTaggerVideoPoC.Pages;

namespace AnalysisTaggerVideoPoC
    ;

public partial class App : Application
{
    public App(VideoPoCPage page)
    {
        InitializeComponent();
        MainPage = page;
    }
}