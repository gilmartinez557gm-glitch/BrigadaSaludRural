using System.Net.Http;

namespace Brigada.Mobile.Services;

public sealed record SyncResult(int Sent, int Remaining, string? Error);

public sealed class SyncService
{
    private readonly LocalAtencionQueue _queue;
    private readonly AtencionesApiService _api;

    public SyncService(LocalAtencionQueue queue, AtencionesApiService api)
    {
        _queue = queue;
        _api = api;
    }

    public Task<int> ContarPendientesAsync() => _queue.ContarAsync();

    public async Task<SyncResult> SincronizarAsync()
    {
        var pending = await _queue.ObtenerAsync();
        var sent = 0;
        foreach (var request in pending)
        {
            try
            {
                await _api.CrearEnServidorAsync(request);
                await _queue.QuitarAsync(request.Id);
                sent++;
            }
            catch (HttpRequestException ex) when (ex.StatusCode is null)
            {
                return new SyncResult(sent, pending.Count - sent, "Sin conexión con el servidor. Los registros cifrados siguen pendientes.");
            }
            catch (UnauthorizedAccessException ex)
            {
                return new SyncResult(sent, pending.Count - sent, ex.Message);
            }
            catch (Exception ex)
            {
                return new SyncResult(sent, pending.Count - sent, $"No se pudo sincronizar el registro {request.Id}: {ex.Message}");
            }
        }
        return new SyncResult(sent, await _queue.ContarAsync(), null);
    }
}
