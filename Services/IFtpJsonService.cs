using System.Threading;
using System.Threading.Tasks;
using JsonManager.Web.Models;

namespace JsonManager.Web.Services;
public interface IFtpJsonService {
    Task<JsonData> ReadAsync(CancellationToken ct = default);
    Task SaveAsync(JsonData data, CancellationToken ct = default);
}
