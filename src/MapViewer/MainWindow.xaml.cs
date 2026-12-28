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
using System.Text.Json;
using Turtlebot_Viewer_Library;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Diagnostics.Eventing.Reader;

namespace MapViewer
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private bool isBackendDataBeingAdded = false;
        private bool isConnectionAttemptInProgress;

        private static readonly HttpClient http = new HttpClient
        {
            // Defines how long a client has to wait for a response before it shuts down the 
            // connection attempt.
            Timeout = TimeSpan.FromSeconds(10)
        };

        private int ZoomValue = 100;
        private const int MaxZoom = 300;
        private const int MinZoom = 60;
        public MainWindow()
        {
            InitializeComponent();

            MapImage.Source = new BitmapImage(new Uri("pack://application:,,,/Data/Map.png"));
        }

        private bool check_zoom_intervalls(int value)
        {
            return value >= MinZoom && value <= MaxZoom;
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
            // The Listbox should be cleared on every connection attempt
            isBackendDataBeingAdded = true;

            MapDataList.Items.Clear();
            MapDetailData.Text = "";
            MapImage.Source = null;

            HttpResponseMessage response = await http.GetAsync(new Uri(uriResult, "/maps"));


            if (!response.IsSuccessStatusCode)
            {
                setColorAndMessage("Fehlschlag", Brushes.Red);
                MessageBox.Show($"Backend antwortet mit Fehler {(int)response.StatusCode}");
                return;
            }


            string inhalt = await response.Content.ReadAsStringAsync();

            // If every value within a List is null, then a empty list should be created
            List<Map> maps = JsonSerializer.Deserialize<List<Map>>(inhalt) ?? new();


            foreach (Map map in maps)
            {
                MapDataList.Items.Add(map);
            }

            setColorAndMessage("Verbunden", Brushes.Green);

            isBackendDataBeingAdded = false;
            // MessageBox.Show("Map Daten vom Backend geholt ");
        }


        // This function sets the color and message depending on the state of the 
        // connection to the associated backend
        private void setColorAndMessage(string message, Brush color)
        {
            ReachableLabel.Content = message;
            ReachableLabel.Foreground = color;
        }


        private async void ConnectionToBackend()
        {
            if (isConnectionAttemptInProgress)
                return;


            isConnectionAttemptInProgress = true;
            setColorAndMessage("Verbinden", Brushes.Black);


            string uriName = BackendURL.Text.Trim();
            Uri uriResult;

            // 1. Firstly check if the typed in URL is correct

            bool result = Uri.TryCreate(uriName, UriKind.Absolute, out uriResult)
                && (uriResult.Scheme == Uri.UriSchemeHttp || uriResult.Scheme == Uri.UriSchemeHttps);

            try
            {
                // If the given URL is not a valid URL, this will not be used for the connection
                if (!result)
                {
                    setColorAndMessage("Ungültige URL", Brushes.Red);

                    // MessageBox.Show("Ungültige URL");

                    return; // Without a valid URL it the result would be null.
                }

                bool portEingetippt = uriResult.OriginalString.Contains(uriResult.Host + ":");


                // If there is not a port given or there is a port given, which is out of the port range,
                // then this will also not be used in the process.
                if (!portEingetippt)
                {
                    setColorAndMessage("Port ungültig", Brushes.Red);

                    // MessageBox.Show("Ports sind ungültig!");

                    return;
                }
            }

            catch (Exception ex)
            {
                setColorAndMessage("Fehlschlag", Brushes.Red);
                MessageBox.Show($"Fehler bei der URL-Prüfung: {ex.Message}");
                return;
            }



            // 2. Now, a connection to the backend should be made and the data should be provided
            // to the Viewer.
            try
            {
                await AddMapData(uriResult);
            }

            // If the backend is not reachable
            catch (HttpRequestException ex)
            {
                setColorAndMessage("Fehlschlag", Brushes.Red);
                MessageBox.Show("Backend nicht erreichbar: \n" + ex.Message);
            }

            // If the connection attempt is too long, then there will be a error
            catch (TaskCanceledException)
            {
                setColorAndMessage("Fehlschlag", Brushes.Red);
                MessageBox.Show("Zeitüberschreitung - Läuft das Backend überhaupt? ");
            }

            // If the response is not a valid JSON.
            catch (JsonException ex)
            {
                setColorAndMessage("Fehlschlag", Brushes.Red);
                MessageBox.Show("Antwort ist kein gültiges JSON:\n" + ex.Message);
            }

            finally
            {
                isConnectionAttemptInProgress = false;
            }
        }


        // This is just a event for the connection to the Backend
        private async void ConnectToBackend_Click(object sender, RoutedEventArgs e)
        {
            setColorAndMessage("Verbinden", Brushes.Black);

            ConnectionToBackend();
        }


        // This event is providing a connection to the backend but by pressing the Enter-key
        private void BackendURL_KeyDown_ProvideConnection(object sender, KeyEventArgs e)
        {
            setColorAndMessage("Verbinden", Brushes.Black);

            // If Enter is hit, the connection to the backend will be started
            if (e.Key == Key.Enter)
            {
                e.Handled = true;

                ConnectionToBackend();
            }
        }


        // This event adds a detailed text to the MapDetailDate-Textbox depending on the selected
        // List of maps
        private async void MapDataList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            string uriName = BackendURL.Text.Trim();
            Uri uriResult;


            // gets a result, if the URI was typed in correctly
            bool result = Uri.TryCreate(uriName, UriKind.Absolute, out uriResult)
                && (uriResult.Scheme == Uri.UriSchemeHttp || uriResult.Scheme == Uri.UriSchemeHttps);


            // Checks if a map was selected. If no, then it just returns nothing.
            if (MapDataList.SelectedItem == null)
            {
                return;
            }


            Map SelectedMap = (Map)MapDataList.SelectedItem;

            int SelectedItemId = SelectedMap.Id;

            // fetching the data for the selected item from the backend
            HttpResponseMessage response = await http.GetAsync(new Uri(uriResult, $"/maps/{SelectedItemId}"));


            // If the connection has failed
            if (!response.IsSuccessStatusCode)
            {
                setColorAndMessage("Fehlschlag", Brushes.Red);
                MessageBox.Show($"Backend antwortet mit Fehler {(int)response.StatusCode}");
                return;
            }

            // It gets the content for the listBox and for displaying the associated Image in the middle
            string content = await response.Content.ReadAsStringAsync();

            // If every value within a map is null, then a empty map should be created
            Map map = JsonSerializer.Deserialize<Map>(content) ?? new();


            MapDetailData.Text =
                $"Name: {map.Name}\n" +
                $"CreatedAt: {map.CreatedAt}\n" +
                $"Source: {map.Source}\n" +
                $"Frame: {map.Frame}\n" +
                $"Resolution: {map.Resolution}\n" +
                $"Height: {map.Height}\n" +
                $"Width: {map.Width}\n" +
                $"Origin_X: {map.OriginX}\n" +
                $"Origin_Y: {map.OriginY}\n" +
                $"Origin_yaw: {map.OriginYaw}\n";

            // MessageBox.Show($"{map.Id}");

            // the byte-array pixel sets the size based of the resolution (Height and Width) of the image
            byte[] pixel = new byte[map.Width * map.Height];


            // This for loop should add a colour to the associated pixel.
            // Due to that this loop runs as long as the length of the byte-array "pixel"
            for (int i = 0; i < pixel.Length; i++)
            {
                // if value is 100, it is gray
                if (map.Data[i] == 100)
                    pixel[i] = 154;

                // If value is 0, it is white
                else if (map.Data[i] == 0) 
                    pixel[i] = 255;

                // If value is -1, it is black
                else if (map.Data[i] == -1)
                    pixel[i] = 0;
            }

            // Put the data into the image, so the map can be displayed
            MapImage.Source = BitmapSource.Create(
                map.Width, map.Height, 96, 96, PixelFormats.Gray8, null, pixel, map.Width
            ); // The 96 as one of the parameter is the amount of dpi for the image.
        }
    }
}