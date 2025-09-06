using System.IO;
using System.Net.Http;
using System.Windows;
using System.Diagnostics;
using System.Text.Json.Nodes;

namespace AutoRedeem
{
    public partial class MainWindow : Window
    {
        Task t;

        bool shouldrun = false;

        Random r = new Random();
        public MainWindow()
        {
            InitializeComponent();

            //extract payloads from JSON
            var json = File.ReadAllText("payload.json");
            var jarray = JsonArray.Parse(json);


            t = new Task( (async () =>
            {
                while (shouldrun)
                {
                    //randomly choose a payload from those in the JSON
                    JsonNode jn = jarray[r.Next(0, jarray.AsArray().Count - 1)];
                    //assign random transactionID
                    jn["variables"]["input"]["transactionID"] = Guid.NewGuid().ToString();

                    //call sending function
                    SendGraphQLRequestAsync(jn.ToString());

                    //random wait from 5 to 10 min
                    await Task.Delay(r.Next(300000, 600000));
                }
            }));
        }

        /// <summary>
        /// Sets up http request and sends it to twitch
        /// </summary>
        /// <param name="payload"></param>
        /// <returns></returns>
        public async Task SendGraphQLRequestAsync(string payload)
        {
            try
            {
                using (var httpClient = new HttpClient())
                {
                    var client = new HttpClient();
                    //setup rest request
                    var request = new HttpRequestMessage(HttpMethod.Post, "https://gql.twitch.tv/gql");
                    request.Headers.Add("Accept-Encoding", "gzip, deflate, br, zstd");
                    request.Headers.Add("Accept", "*/*");
                    request.Headers.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/138.0.0.0 Safari/537.36");
                    request.Headers.Add("Authorization", $"OAuth {auth.Password}");

                    request.Content = new StringContent(payload, null, "text/plain");
                    
                    //send request
                    var response = await client.SendAsync(request);

                    // Read and print the response.
                    var responseBody = await response.Content.ReadAsStringAsync();
                    Debug.WriteLine(responseBody);

                    // Ensure the request was successful.
                    response.EnsureSuccessStatusCode();

                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                throw;
            }
        }

        private void start_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(auth.Password))
            {
                MessageBox.Show("please insert auth token before starting");
                return;
            }

            shouldrun = true;
            t.Start();
        }

        private void stop_Click(object sender, RoutedEventArgs e)
        {
            shouldrun = false;
        }
    }

}
