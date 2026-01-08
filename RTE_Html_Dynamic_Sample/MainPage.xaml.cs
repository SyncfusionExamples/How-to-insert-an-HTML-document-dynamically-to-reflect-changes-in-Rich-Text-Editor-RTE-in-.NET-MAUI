using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;

namespace RTE_Html_Dynamic_Sample
{
    public partial class MainPage : ContentPage
    {
        readonly string _savePath;

        public MainPage()
        {
            InitializeComponent();
            var appData = FileSystem.AppDataDirectory;
            _savePath = Path.Combine(appData, "sample.html");
        }

        private async Task EnsureLocalHtmlAsync()
        {
            try
            {
                if (!File.Exists(_savePath))
                {
                    var asm = typeof(App).GetTypeInfo().Assembly;
                    // Update this string to match your actual resource ID
                    const string resourceId = "RTE_Html_Dynamic_Sample.Resources.Raw.sample.html";

                    using var stream = asm.GetManifestResourceStream(resourceId)
                        ?? throw new FileNotFoundException($"Embedded resource not found: {resourceId}");

                    using var reader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);
                    var html = await reader.ReadToEndAsync();
                    await File.WriteAllTextAsync(_savePath, html, Encoding.UTF8);
                }

                var htmlText = await File.ReadAllTextAsync(_savePath, Encoding.UTF8);
                var normalized = Regex.Replace(htmlText, @"\r?\n", "");
                Rte.HtmlText = normalized;
                Status.Text = $"Loaded: {_savePath}";
            }
            catch (Exception ex)
            {
                Status.Text = $"Init error: {ex.Message}";
                throw;
            }
        }

        private async void OnLoadClicked(object? sender, EventArgs e)
        {
            try
            {
                await EnsureLocalHtmlAsync();
                Status.Text = File.Exists(_savePath)
                    ? $"Ready. Local copy at: {_savePath}"
                    : "Failed to prepare local HTML.";
            }
            catch (Exception ex)
            {
                Status.Text = $"Error: {ex.Message}";
            }
        }

        // Refresh: read AppData/sample.html every time so external edits are reflected
        private async void OnRefreshClicked(object? sender, EventArgs e)
        {
            try
            {
                await EnsureLocalHtmlAsync();
            }
            catch (Exception ex)
            {
                Status.Text = $"Error: {ex.Message}";
            }
        }
    }
}
