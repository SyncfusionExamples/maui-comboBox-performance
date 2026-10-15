using System.Diagnostics;

namespace ComboboxCheck.Samples;

public partial class Selection : ContentPage
{
    private List<string> _items = [];
    private bool _isLoaded;

    public Selection()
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
        _items = await Task.Run(() =>
            Enumerable.Range(1, count).Select(i => $"Item {i:D6}").ToList());

        PerfCombo.ItemsSource = _items;
        SelectionButton.IsEnabled = true;
        StatusLabel.Text = $"Ready: {count:N0} items. Data preparation is excluded from selection timing.";
    }

    private void SelectionButton_Clicked(object? sender, EventArgs e)
    {
        SelectionButton.IsEnabled = false;
        PerfCombo.Text = string.Empty;
        PerfCombo.SelectedItem = null;

        var item = _items[^1];
        var stopwatch = Stopwatch.StartNew();
        PerfCombo.SelectedItem = item;
        stopwatch.Stop();

        Detect_Label.Text =$"Selected \"{item}\" from 100,000 items in {stopwatch.Elapsed.TotalMilliseconds:F2} ms";
        Detect_Label.HorizontalOptions = LayoutOptions.Center;
        Detect_Label.FontSize = 20;
        Detect_Label.FontAttributes = FontAttributes.Bold;
        SelectionButton.IsEnabled = true;
    }
}
