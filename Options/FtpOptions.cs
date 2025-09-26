namespace JsonManager.Web.Options;
public class FtpOptions {
    public string Host { get; set; } = "";
    public int Port { get; set; } = 21;
    public string Username { get; set; } = "";
    public string Password { get; set; } = "";
    public string RemotePath { get; set; } = "/youtube.json";
    public int ReadTimeoutSeconds { get; set; } = 30;
    public int ConnectTimeoutSeconds { get; set; } = 15;
}
