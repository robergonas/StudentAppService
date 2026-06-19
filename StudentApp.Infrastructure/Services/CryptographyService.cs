using Microsoft.Extensions.Configuration;
using StudentApp.Domain.Interfaces;
using System.Security.Cryptography;
using System.Text;

namespace StudentApp.Infrastructure.Services;

public class CryptographyService : ICryptographyService
{
    private readonly IConfiguration _config;
    public CryptographyService(IConfiguration config)
    {
        _config = config;
    }
    public string Decrypt(string cipherText)
    {
        if (string.IsNullOrEmpty(cipherText)) return string.Empty;

        // 1. Leer Key e IV exactos de tu appsettings.json
        var keyStr = _config["Cryptography:Key"];
        var ivStr = _config["Cryptography:IV"];

        // AES requiere 16, 24 o 32 bytes. 
        // Tu clave actual "102938475642324" tiene 15 caracteres. 
        // ¡CUIDADO! Debe tener 16 exactamente para no fallar.
        byte[] keyBytes = Encoding.UTF8.GetBytes(keyStr.PadRight(16));
        byte[] ivBytes = Encoding.UTF8.GetBytes(ivStr.PadRight(16));

        byte[] fullCipher = Convert.FromBase64String(cipherText);

        using (Aes aesAlg = Aes.Create())
        {
            aesAlg.Key = keyBytes;
            aesAlg.IV = ivBytes;
            aesAlg.Mode = CipherMode.CBC;
            aesAlg.Padding = PaddingMode.PKCS7; // Esto resuelve tu error

            ICryptoTransform decryptor = aesAlg.CreateDecryptor(aesAlg.Key, aesAlg.IV);

            using (var msDecrypt = new MemoryStream(fullCipher))
            {
                using (var csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read))
                {
                    using (var srDecrypt = new StreamReader(csDecrypt))
                    {
                        return srDecrypt.ReadToEnd();
                    }
                }
            }
        }
    }
}