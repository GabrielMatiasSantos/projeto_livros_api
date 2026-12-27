using livros_api.Dtos.Administradores;
using System.Runtime.Intrinsics.Arm;
using System.Security.Cryptography;
using System.Text;

namespace livros_api.Helpers
{
    public static class CriptografiaHelper
    {
        public static SenhaDto GerarSenhaHash(string senha)
        {
            using (RandomNumberGenerator numerosAleatorios = RandomNumberGenerator.Create())
            {
                byte[] senhaUsuario = Encoding.UTF8.GetBytes(senha);

                byte[] senhaSalt = new byte[20];

                numerosAleatorios.GetBytes(senhaSalt);

                byte[] senhaCompleta = senhaUsuario.Concat(senhaSalt).ToArray();

                using (SHA256 sha256 = SHA256.Create())
                {
                    byte[] senhaCompletaHash = sha256.ComputeHash(senhaCompleta);

                    string senhaCompletaHexadecimal = Convert.ToHexString(senhaCompletaHash);

                    return new SenhaDto(senhaCompletaHexadecimal, senhaSalt);
                }              
            }           
        }

        public static SenhaDto Verificacao(string senha, byte[] salt)
        {
            using (RandomNumberGenerator numerosaleatorios = RandomNumberGenerator.Create())
            {
                byte[] senhaUsuario = Encoding.UTF8.GetBytes(senha);

                byte[] senhaCompleta = senhaUsuario.Concat(salt).ToArray();

                using (SHA256 sha256 = SHA256.Create())
                {
                    byte[] senhaCompletaHash = sha256.ComputeHash(senhaCompleta);

                    string senhaCompletaHexadecimal = Convert.ToHexString(senhaCompletaHash);

                    return new SenhaDto(senhaCompletaHexadecimal);
                }
            }
        }
    }
}
