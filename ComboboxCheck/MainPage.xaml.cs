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

    private async void Button_Clicked_2(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new Search());
    }

    private async void Button_Clicked_3(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new Filter());
    }

    private async void Button_Clicked_4(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new Selection());
    }

    private async void Button_Clicked_5(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new Scrolling());
    }

   




    //#region Initial Load

    //private async Task LoadItemsAsync(int count)
    //{
    //    ResultLabel.Text = $"Generating {count:N0} items...";

    //    var sw = Stopwatch.StartNew();

    //    var items = await Task.Run(() =>
    //        Enumerable.Range(1, count)
    //        .Select(i => $"Item {i:D6}")
    //        .ToList());

    //    PerfCombo.ItemsSource = items;

    //    sw.Stop();

    //    ResultLabel.Text =
    //        $"Initial Load: {count:N0} items loaded in {sw.ElapsedMilliseconds} ms";

    //    Debug.WriteLine(
    //        $"[Perf] Initial Load ({count:N0}) = {sw.ElapsedMilliseconds} ms");
    //}

    //private async void Load10K_Clicked(object sender, EventArgs e)
    //{
    //    await LoadItemsAsync(10_000);
    //}

    //private async void Load50K_Clicked(object sender, EventArgs e)
    //{
    //    await LoadItemsAsync(50_000);
    //}

    //#endregion

    //#region DropDown Open

    //private async void DropDownOpen_Clicked(object sender, EventArgs e)
    //{
    //    await EnsureDataLoaded(10_000);

    //    var sw = Stopwatch.StartNew();

    //    PerfCombo.IsDropDownOpen = true;

    //    await Task.Delay(50);

    //    sw.Stop();

    //    ResultLabel.Text =
    //        $"DropDown Open: {sw.ElapsedMilliseconds} ms";

    //    Debug.WriteLine(
    //        $"[Perf] DropDown Open = {sw.ElapsedMilliseconds} ms");
    //}

    //#endregion

    //#region Search

    //private async void Search_Clicked(object sender, EventArgs e)
    //{
    //    await EnsureDataLoaded(100_000);

    //    var sw = Stopwatch.StartNew();

    //    PerfCombo.Text = "Item 099999";

    //    await Task.Delay(50);

    //    sw.Stop();

    //    ResultLabel.Text =
    //        $"Search (100K): {sw.ElapsedMilliseconds} ms";

    //    Debug.WriteLine(
    //        $"[Perf] Search = {sw.ElapsedMilliseconds} ms");
    //}

    //#endregion

    //#region Filtering

    //private async void Filter_Clicked(object sender, EventArgs e)
    //{
    //    await EnsureDataLoaded(50_000);

    //    var sw = Stopwatch.StartNew();

    //    PerfCombo.Text = "Item 050000";

    //    await Task.Delay(50);

    //    sw.Stop();

    //    ResultLabel.Text =
    //        $"Filter (50K): {sw.ElapsedMilliseconds} ms";

    //    Debug.WriteLine(
    //        $"[Perf] Filter = {sw.ElapsedMilliseconds} ms");
    //}

    //#endregion

    //#region Selection

    //private async void Selection_Clicked(object sender, EventArgs e)
    //{
    //    await EnsureDataLoaded(100_000);

    //    var sw = Stopwatch.StartNew();

    //    PerfCombo.SelectedItem = "Item 099999";

    //    sw.Stop();

    //    ResultLabel.Text =
    //        $"Selection (100K): {sw.ElapsedMilliseconds} ms";

    //    Debug.WriteLine(
    //        $"[Perf] Selection = {sw.ElapsedMilliseconds} ms");
    //}

    //#endregion

    //#region Scrolling

    //private async void Scrolling_Clicked(object sender, EventArgs e)
    //{
    //    await EnsureDataLoaded(1_00_000);

    //    PerfCombo.IsDropDownOpen = true;

    //    ResultLabel.Text =
    //        "Scroll the dropdown manually and observe FPS/smoothness.";

    //    Debug.WriteLine(
    //        "[Perf] Scrolling test started with 100K items.");
    //}

    //#endregion

    //#region Helper

    //private async Task EnsureDataLoaded(int count)
    //{
    //    if (PerfCombo.ItemsSource != null)
    //        return;

    //    var items = await Task.Run(() =>
    //        Enumerable.Range(1, count)
    //        .Select(i => $"Item {i:D6}")
    //        .ToList());

    //    PerfCombo.ItemsSource = items;
    //}

    //#endregion
}