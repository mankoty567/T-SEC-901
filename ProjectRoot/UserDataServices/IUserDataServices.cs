namespace UserDataServicesLocal
{
    public interface IUserDataServices
    {
        string GetMacAddress();
        List<string> GetPrivateKeys();
        List<string> GetKeyloggers();
    }
}
