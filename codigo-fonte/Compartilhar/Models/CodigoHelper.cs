using System.Security.Cryptography;

namespace Compartilhar.Models
{
    public static class CodigoHelper
    {
        public static string GerarCodigoDigitos()
        {
            int numero = RandomNumberGenerator.GetInt32(0, 1_000_000);
            return numero.ToString("D6");
        }
    }
}
