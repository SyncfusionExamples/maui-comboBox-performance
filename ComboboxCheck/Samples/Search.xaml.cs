using System.Diagnostics;

namespace ComboboxCheck.Samples;

public partial class Search : ContentPage
{
    private const string SearchQuery = "Item 099999";
    private bool _isLoaded;

    public Search()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (!_isLoaded)
        {
            _isLoaded = true;
            await LoadItemsAsync(100_000);
        }
    }

    private async Task LoadItemsAsync(int count)
    {
        StatusLabel.Text = $"Preparing {count:N0} items...";
        var items = await Task.Run(() =>
            Enumerable.Range(1, count).Select(i => $"Item {i:D6}").ToList());

        PerfCombo.ItemsSource = items;
        SearchButton.IsEnabled = true;
        StatusLabel.Text = $"Ready: {count:N0} items. Data preparation is excluded from the search timing.";
    }

    private void SearchButton_Clicked(object? sender, EventArgs e)
    {
        SearchButton.IsEnabled = false;
        PerfCombo.Text = string.Empty;

        var stopwatch = Stopwatch.StartNew();
        PerfCombo.Text = SearchQuery;
        stopwatch.Stop();

        DetectLabel.Text =$"Search in 100,000 items: {stopwatch.Elapsed.TotalMilliseconds:F2} ms";
        DetectLabel.HorizontalOptions = LayoutOptions.Center;
        DetectLabel.FontSize = 20;
        DetectLabel.FontAttributes = FontAttributes.Bold;
        SearchButton.IsEnabled = true;
    }
}
