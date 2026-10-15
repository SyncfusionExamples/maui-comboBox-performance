using System.Diagnostics;

namespace ComboboxCheck.Samples;

public partial class Filter : ContentPage
{
    private const string FilterQuery = "Item 049000";
    private bool _isLoaded;

    public Filter()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (!_isLoaded)
        {
            _isLoaded = true;
            await LoadItemsAsync(50_000);
        }
    }

    private async Task LoadItemsAsync(int count)
    {
        StatusLabel.Text = $"Preparing {count:N0} items...";
        var items = await Task.Run(() =>
            Enumerable.Range(1, count).Select(i => $"Item {i:D6}").ToList());

        PerfCombo.ItemsSource = items;
        FilterButton.IsEnabled = true;
        StatusLabel.Text = $"Ready: {count:N0} items. Data preparation is excluded from the filter timing.";
    }

    private void FilterButton_Clicked(object? sender, EventArgs e)
    {
        FilterButton.IsEnabled = false;
        PerfCombo.Text = string.Empty;

        var stopwatch = Stopwatch.StartNew();
        PerfCombo.Text = FilterQuery;
        stopwatch.Stop();

        Detect_Label.Text =$"Filter \"{FilterQuery}\" in 50,000 items: {stopwatch.Elapsed.TotalMilliseconds:F2} ms";
        Detect_Label.HorizontalOptions = LayoutOptions.Center;
        Detect_Label.FontSize = 20;
        Detect_Label.FontAttributes = FontAttributes.Bold;
        FilterButton.IsEnabled = true;
    }
}
