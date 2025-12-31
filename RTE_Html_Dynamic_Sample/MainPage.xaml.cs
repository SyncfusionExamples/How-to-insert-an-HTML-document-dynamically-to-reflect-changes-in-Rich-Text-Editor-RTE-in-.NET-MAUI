using System.Text;
using System.Text.RegularExpressions;

namespace RTE_Html_Dynamic_Sample
{
    public partial class MainPage : ContentPage
    {
        const string _savePath = @"D:\RTE_Html_Dynamic_Sample\Resources\Raw\sample.html";
        public MainPage()
        {
            InitializeComponent();
        }
        private async Task EnsureLocalHtmlAsync()
        {
            try
            {
                if (File.Exists(_savePath))
                {
                    var html = await File.ReadAllTextAsync(_savePath, Encoding.UTF8);
                    var value = Regex.Replace(html, @"\n", ""); // normalize line endings
                    Rte.HtmlText = value;
                    Status.Text = $"Loaded: {_savePath}";
                    return;

                }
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
