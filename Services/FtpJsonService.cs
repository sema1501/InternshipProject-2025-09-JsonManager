using System.Text;
using System.Net;
using FluentFTP;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using JsonManager.Web.Models;
using JsonManager.Web.Options;

namespace JsonManager.Web.Services;

public class FtpJsonService : IFtpJsonService {
    private readonly FtpOptions _opt;
    public FtpJsonService(IOptions<FtpOptions> opt) => _opt = opt.Value;

    private FtpClient CreateClient() {
        // FluentFTP 53.x: config kurucuda verilir, kimlik bilgileri Credentials ile atanır
        var cfg = new FtpConfig {
            ConnectTimeout = _opt.ConnectTimeoutSeconds * 1000,
            ReadTimeout = _opt.ReadTimeoutSeconds * 1000,
            DataConnectionType = FtpDataConnectionType.AutoPassive
        };
        var client = new FtpClient(_opt.Host, _opt.Port, cfg) {
            Credentials = new NetworkCredential(_opt.Username, _opt.Password)
        };
        return client;
    }

    public Task<JsonData> ReadAsync(System.Threading.CancellationToken ct = default) {
        using var client = CreateClient();
        client.Connect(); // 53.x: sync, token parametresi yok

        // 53.x: DownloadBytes(out byte[] bytes, string remotePath, ...)
        if (!client.DownloadBytes(out var bytes, _opt.RemotePath)) {
            client.Disconnect();
            throw new IOException($"FTP'den dosya indirilemedi: {_opt.RemotePath}");
        }

        var json = Encoding.UTF8.GetString(bytes);
        var data = JsonConvert.DeserializeObject<JsonData>(json) ?? new JsonData();

        client.Disconnect();
        return Task.FromResult(data);
    }

    public Task SaveAsync(JsonData data, System.Threading.CancellationToken ct = default) {
        var json = JsonConvert.SerializeObject(
            data,
            Formatting.Indented,
            new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore });

        using var client = CreateClient();
        client.Connect();

        using var ms = new MemoryStream(Encoding.UTF8.GetBytes(json));
        // 53.x imza: UploadStream(Stream, string remotePath, FtpRemoteExists, bool createRemoteDir, Action<FtpProgress>? progress = null)
        var status = client.UploadStream(ms, _opt.RemotePath, FtpRemoteExists.Overwrite, true);

        client.Disconnect();

        if (status is not (FtpStatus.Success or FtpStatus.Skipped)) {
            throw new IOException($"FTP'ye yükleme başarısız: {_opt.RemotePath} (Durum: {status})");
        }

        return Task.CompletedTask;
    }
}
