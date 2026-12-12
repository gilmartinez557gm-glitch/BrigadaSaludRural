using System.Security.Cryptography;
using System.Text.Json;
using Brigada.Application.DTOs.Atenciones;
using SQLite;

namespace Brigada.Mobile.Services;

[Table("PendingAtenciones")]
public sealed class PendingAtencion
{
    [PrimaryKey]
    public string Id { get; set; } = string.Empty;
    public string EncryptedPayload { get; set; } = string.Empty;
}

/// <summary>Stores only authenticated ciphertext in SQLite; its AES key lives in Android SecureStorage.</summary>
public sealed class LocalAtencionQueue
{
    private const string KeyName = "atenciones_queue_aes_key";
    private readonly SQLiteAsyncConnection _database;
    private readonly SemaphoreSlim _initializeLock = new(1, 1);
    private bool _initialized;

    public LocalAtencionQueue()
    {
        var path = Path.Combine(FileSystem.AppDataDirectory, "brigada-local.db3");
        _database = new SQLiteAsyncConnection(path);
    }

    public async Task AgregarAsync(AtencionCreateRequest request)
    {
        await EnsureInitializedAsync();
        if (request.Id == Guid.Empty) request.Id = Guid.NewGuid();
        var json = JsonSerializer.SerializeToUtf8Bytes(request);
        var encrypted = await EncryptAsync(json);
        await _database.InsertOrReplaceAsync(new PendingAtencion
        {
            Id = request.Id.ToString("D"),
            EncryptedPayload = Convert.ToBase64String(encrypted)
        });
    }

    public async Task<List<AtencionCreateRequest>> ObtenerAsync()
    {
        await EnsureInitializedAsync();
        var rows = await _database.Table<PendingAtencion>().OrderBy(x => x.Id).ToListAsync();
        var requests = new List<AtencionCreateRequest>(rows.Count);
        foreach (var row in rows)
        {
            var json = await DecryptAsync(Convert.FromBase64String(row.EncryptedPayload));
            var request = JsonSerializer.Deserialize<AtencionCreateRequest>(json)
                ?? throw new InvalidDataException("No se pudo leer un registro local cifrado.");
            requests.Add(request);
        }
        return requests;
    }

    public async Task QuitarAsync(Guid id)
    {
        await EnsureInitializedAsync();
        await _database.DeleteAsync<PendingAtencion>(id.ToString("D"));
    }

    public async Task<int> ContarAsync()
    {
        await EnsureInitializedAsync();
        return await _database.Table<PendingAtencion>().CountAsync();
    }

    private async Task EnsureInitializedAsync()
    {
        if (_initialized) return;
        await _initializeLock.WaitAsync();
        try
        {
            if (_initialized) return;
            await _database.CreateTableAsync<PendingAtencion>();
            _ = await GetKeyAsync();
            _initialized = true;
        }
        finally { _initializeLock.Release(); }
    }

    private static async Task<byte[]> GetKeyAsync()
    {
        var stored = await SecureStorage.Default.GetAsync(KeyName);
        if (!string.IsNullOrWhiteSpace(stored)) return Convert.FromBase64String(stored);
        var key = RandomNumberGenerator.GetBytes(32);
        await SecureStorage.Default.SetAsync(KeyName, Convert.ToBase64String(key));
        return key;
    }

    private static async Task<byte[]> EncryptAsync(byte[] plaintext)
    {
        var key = await GetKeyAsync();
        var nonce = RandomNumberGenerator.GetBytes(12);
        var tag = new byte[16];
        var ciphertext = new byte[plaintext.Length];
        using var aes = new AesGcm(key, tag.Length);
        aes.Encrypt(nonce, plaintext, ciphertext, tag);
        return [.. nonce, .. tag, .. ciphertext];
    }

    private static async Task<byte[]> DecryptAsync(byte[] value)
    {
        if (value.Length < 28) throw new InvalidDataException("Registro local cifrado inválido.");
        var key = await GetKeyAsync();
        var nonce = value[..12];
        var tag = value[12..28];
        var ciphertext = value[28..];
        var plaintext = new byte[ciphertext.Length];
        using var aes = new AesGcm(key, 16);
        aes.Decrypt(nonce, ciphertext, tag, plaintext);
        return plaintext;
    }
}
