using System.Diagnostics;
using ComboboxCheck.Samples;
namespace ComboboxCheck;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private async void Button_Clicked(object sender, EventArgs e)
    {
            var sw = Stopwatch.StartNew();
            var page = new InitialLoad(sw);
            await Navigation.PushAsync(page);
    }

    private async void Button_Clicked_1(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new DropDownOpen());
    }

}