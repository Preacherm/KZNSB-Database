using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DisabilityServices.Core.Interfaces.Services
{
    public interface IEncryptionService
    {
        string Encrypt(string? plainText);
        string? Decrypt(string? cipherText);
        Task<string> EncryptAsync(string? plainText);
        Task<string?> DecryptAsync(string? cipherText);
    }
}
