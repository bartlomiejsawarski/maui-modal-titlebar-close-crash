namespace ModalCloseRepro;

public partial class App : Application
{
    public App() => InitializeComponent();

    protected override Window CreateWindow(IActivationState? activationState)
    {
        var page = new ContentPage { Content = new Label { Text = "Main page" } };
        var started = false;

        page.Loaded += async (_, _) =>
        {
            if (started)
                return;
            started = true;
            await Task.Delay(500);
            await page.Navigation.PushModalAsync(new ContentPage { Content = new Label { Text = "Modal page. Close the window now." } });
        };

        return new Window(page) { TitleBar = new TitleBar { Title = "ModalCloseRepro" } };
    }
}
