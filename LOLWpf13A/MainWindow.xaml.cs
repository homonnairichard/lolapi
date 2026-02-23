using LOLApi13A;
using LOLApi13A.Modells;
using System;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace LOLWpf13A
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private readonly HttpClient client = new HttpClient { Timeout = TimeSpan.FromSeconds(30) };

        private async void Window_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadLanguages();
            if (cmbLanguage.SelectedItem is string lang)
                await LoadChampions(lang);
        }

        private async Task LoadLanguages()
        {
            try
            {
                string url = "https://ddragon.leagueoflegends.com/api/languages.json";
                var responseAPI = await client.GetStringAsync(url);
                string[] languages = JsonSerializer.Deserialize<string[]>(responseAPI) ?? Array.Empty<string>();
                cmbLanguage.ItemsSource = languages;
                if (languages.Length > 0)
                    cmbLanguage.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hiba a nyelvek betöltésénél: {ex.Message}");
            }
        }

        private async Task LoadChampions(string language)
        {
            if (string.IsNullOrWhiteSpace(language))
                return;
            try
            {
                await Program.LoadChampions(language);
                lbNames.ItemsSource = Program.champions
                    .Select(c => $"{c.Name ?? ""} {c.Title ?? ""}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hiba a championok betöltésénél: {ex.Message}");
            }
        }

        private async void cmbLanguage_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!IsLoaded)
                return;
            if (cmbLanguage.SelectedItem is string lang)
                await LoadChampions(lang);
        }

        private void lbNames_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }
    }
}