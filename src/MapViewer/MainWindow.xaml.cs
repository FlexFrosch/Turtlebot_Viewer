using System.Net.Http;
using System.Reflection;
using System.Security.Policy;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Net.Http;
using System.Net.Http.Json;

namespace MapViewer
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private static readonly HttpClient http = new HttpClient();
        private int ZoomValue = 100;
        private const int MaxZoom = 200;
        private const int MinZoom = 50;
        public MainWindow()
        {
            InitializeComponent();

            MapImage.Source = new BitmapImage(new Uri("pack://application:,,,/Data/Map.png"));
        }

        private void Zoom_in_click(object sender, RoutedEventArgs e)
        {
            int newValue = ZoomValue + 10;

            if (check_zoom_intervalls(newValue))
                setZoom(newValue);
        }

        private void Zoom_out_Click(object sender, RoutedEventArgs e)
        {
            int newValue = ZoomValue - 10;

            if (check_zoom_intervalls(newValue))
                setZoom(newValue);
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            ZoomValue = 100;

            setZoom(ZoomValue);
        }

        private bool check_zoom_intervalls(int value)
        {
            return value >= MinZoom && value <= MaxZoom;
        }

        private void setZoom(int value)
        {
            ZoomValue = value;

            MapScale.ScaleX = ZoomValue / 100.0;
            MapScale.ScaleY = ZoomValue / 100.0;

            ZoomLabel.Content = $"{ZoomValue}%";
        }


        // This function is responsible for adding the map data into the listbox 
        // (See ConnectToBackend_Click)
        private async Task AddMapData(Uri uriResult)
        {
            HttpResponseMessage response = await http.GetAsync(new Uri(uriResult, "/maps"));

            if (!response.IsSuccessStatusCode)
            {
                MessageBox.Show($"Backend antwortet mit Fehler {(int)response.StatusCode}");
                return;
            }


            string inhalt = await response.Content.ReadAsStringAsync();

            MapDataList.Items.Clear();
            MapDataList.Items.Add(inhalt);

            
            MessageBox.Show("Map Daten vom Backend geholt ");
        }


        private async void ConnectToBackend_Click(object sender, RoutedEventArgs e)
        {
            string uriName = BackendURL.Text.Trim();
            Uri uriResult;

            // 1. Firstly check if the typed in URL is correct

            bool result = Uri.TryCreate(uriName, UriKind.Absolute, out uriResult)
                && (uriResult.Scheme == Uri.UriSchemeHttp || uriResult.Scheme == Uri.UriSchemeHttps);

            try
            {

                if (!result)
                {
                    MessageBox.Show("Ungültige URL");
                    return; // Without a valid URL it the result would be null.
                }

                bool portEingetippt = uriResult.OriginalString.Contains(uriResult.Host + ":");

                if (!portEingetippt)
                    MessageBox.Show("Ports sind ungültig!");

            }

            catch (Exception ex)
            {
                MessageBox.Show($"Fehler bei der URL-Prüfung: {ex.Message}");
            }


            // 2. Now, a connection to the backend should be made and the data should be provided
            // to the Viewer.
            try
            {
                AddMapData(uriResult);
            }

            catch (HttpRequestException ex)
            {
                MessageBox.Show("Backend nicht erreichbar: \n" + ex.Message);
            }

            catch (TaskCanceledException)
            {
                MessageBox.Show("Zeitüberschreitung - Läuft das Backend überhaupt? ");
            }
        }
    }
}