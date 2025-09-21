using AuthService.Models;

using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace AuthService.Data
{
    public class UsuarioRepo
    {
        private readonly string _cs;

        public UsuarioRepo()
        {
            _cs = ConfigurationManager.ConnectionStrings["Default"].ConnectionString;
        }

        public UserRecord GetByUsername(string username)
        {
            using (var cn = new SqlConnection(_cs))
            {
                cn.Open();
                using (var cmd = new SqlCommand("dbo.Usuario_GetByUsername", cn))
                {
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Username", username);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new UserRecord
                            {
                                Id = reader.GetInt32(reader.GetOrdinal("Id")),
                                Username = reader.GetString(reader.GetOrdinal("Username")),
                                PasswordHash = reader["PasswordHash"] as byte[],
                                Salt = reader["Salt"] as byte[],
                                Iterations = reader.GetInt32(reader.GetOrdinal("Iterations")),
                                Activo = reader.GetBoolean(reader.GetOrdinal("Activo"))
                            };
                        }
                        else
                        {
                            return null;
                        }
                    }
                }
            }
        }
    }
}