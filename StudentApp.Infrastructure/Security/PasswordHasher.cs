using System;
using System.Collections.Generic;
using System.Text;

namespace StudentApp.Infrastructure.Security
{
    public interface IPasswordHasher
    {
        string Hash(string password);
        bool Verify(string password, string passwordHash);
    }
    public class PasswordHasher : IPasswordHasher
    {
        public string Hash(string password)
        {
            // Genera un hash seguro para guardar en la base de datos
            return BCrypt.Net.BCrypt.HashPassword(password);
        }

        public bool Verify(string password, string passwordHash)
        {
            // Compara la clave que viene del login con el hash de la BD
            return BCrypt.Net.BCrypt.Verify(password, passwordHash);
        }
    }
}
