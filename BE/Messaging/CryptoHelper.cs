using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace BE.Messaging;

/// <summary>
/// INTERVIEW TOPIC: 7. KAFKA ENCRYPTION / SECURITY & 2. OOPS ENCAPSULATION
/// Provides 256-bit AES symmetric encryption/decryption routines for Kafka payloads.
/// Converts Objects <-> JSON string <-> Encrypted Byte Array / Base64 string.
/// </summary>
public interface IMessageEncryptionService
{
    byte[] Encrypt<T>(T payload);
    T? Decrypt<T>(byte[] cipherBytes);
    string EncryptToBase64(string plainText);
    string DecryptFromBase64(string cipherTextBase64);
}

/// <summary>
/// Encapsulated AES-256 implementation using standard .NET cryptography.
/// Keys in production must come from Cloud Key Vaults (Azure Key Vault, AWS KMS).
/// </summary>
public class AesMessageEncryptionService : IMessageEncryptionService
{
    private readonly byte[] _key;

    public AesMessageEncryptionService(string keyBase64)
    {
        // 256-bit key = 32 bytes
        _key = Convert.FromBase64String(keyBase64);
        if (_key.Length != 32)
        {
            throw new ArgumentException("AES-256 requires a 32-byte (256-bit) key.");
        }
    }

    public byte[] Encrypt<T>(T payload)
    {
        var json = JsonSerializer.Serialize(payload);
        var plainBytes = Encoding.UTF8.GetBytes(json);

        using var aes = Aes.Create();
        aes.Key = _key;
        aes.GenerateIV(); // 16-byte initialization vector to prevent deterministic ciphertext

        using var encryptor = aes.CreateEncryptor(aes.Key, aes.IV);
        using var ms = new MemoryStream();
        
        // Prepend 16-byte IV to the ciphertext stream so the receiver knows the IV
        ms.Write(aes.IV, 0, aes.IV.Length);

        using (var cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
        {
            cs.Write(plainBytes, 0, plainBytes.Length);
            cs.FlushFinalBlock();
        }

        return ms.ToArray();
    }

    public T? Decrypt<T>(byte[] cipherBytes)
    {
        if (cipherBytes == null || cipherBytes.Length < 16)
        {
            throw new CryptographicException("Cipher payload is invalid or corrupted.");
        }

        using var aes = Aes.Create();
        aes.Key = _key;

        // Extract the 16-byte IV from the front of the byte array
        var iv = new byte[16];
        Buffer.BlockCopy(cipherBytes, 0, iv, 0, 16);
        aes.IV = iv;

        using var decryptor = aes.CreateDecryptor(aes.Key, aes.IV);
        using var ms = new MemoryStream(cipherBytes, 16, cipherBytes.Length - 16);
        using var cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read);
        using var reader = new StreamReader(cs, Encoding.UTF8);

        var json = reader.ReadToEnd();
        return JsonSerializer.Deserialize<T>(json);
    }

    public string EncryptToBase64(string plainText)
    {
        var plainBytes = Encoding.UTF8.GetBytes(plainText);
        using var aes = Aes.Create();
        aes.Key = _key;
        aes.GenerateIV();

        using var encryptor = aes.CreateEncryptor(aes.Key, aes.IV);
        using var ms = new MemoryStream();
        ms.Write(aes.IV, 0, aes.IV.Length);

        using (var cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
        {
            cs.Write(plainBytes, 0, plainBytes.Length);
            cs.FlushFinalBlock();
        }

        return Convert.ToBase64String(ms.ToArray());
    }

    public string DecryptFromBase64(string cipherTextBase64)
    {
        var cipherBytes = Convert.FromBase64String(cipherTextBase64);
        using var aes = Aes.Create();
        aes.Key = _key;

        var iv = new byte[16];
        Buffer.BlockCopy(cipherBytes, 0, iv, 0, 16);
        aes.IV = iv;

        using var decryptor = aes.CreateDecryptor(aes.Key, aes.IV);
        using var ms = new MemoryStream(cipherBytes, 16, cipherBytes.Length - 16);
        using var cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read);
        using var reader = new StreamReader(cs, Encoding.UTF8);

        return reader.ReadToEnd();
    }
}
