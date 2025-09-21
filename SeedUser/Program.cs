using AuthService.Security;

using System;
using System.Data.SqlClient;
using System.Xml.Linq;

namespace SeedUser
{

    //para crear usuarios
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Usuario: ");
            var user = Console.ReadLine();
            Console.Write("Password: ");
            var pass = ReadPassword();

            var (hash, salt, iter) = PasswordHasher.HashPassword(pass);
            var cs = "Data Source=.;Initial Catalog=WebServiceLogin;Integrated Security=True";

           

            using (var cn = new SqlConnection(cs))
            using (var cmd = cn.CreateCommand())
            {
                cmd.CommandText = @"INSERT INTO dbo.Usuarios (Username, PasswordHash, Salt, Iterations, Activo)
                                VALUES (@u, @h, @s, @i, 1)";
                cmd.Parameters.AddWithValue("@u", user);
                cmd.Parameters.AddWithValue("@h", hash);
                cmd.Parameters.AddWithValue("@s", salt);
                cmd.Parameters.AddWithValue("@i", iter);
                cn.Open();
                cmd.ExecuteNonQuery();
            }

            Console.WriteLine("\nUsuario insertado.");
        }

        static string ReadPassword()
        {
            var pwd = string.Empty;
            ConsoleKeyInfo k;
            while ((k = Console.ReadKey(true)).Key != ConsoleKey.Enter)
            {
                if (k.Key == ConsoleKey.Backspace && pwd.Length > 0)
                {
                    pwd = pwd.Substring(0, pwd.Length - 1);
                    continue;
                }
                if (!char.IsControl(k.KeyChar)) pwd += k.KeyChar;
            }
            return pwd;
        }
    }
    }

