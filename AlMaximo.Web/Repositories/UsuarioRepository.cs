using Microsoft.Data.SqlClient;
using System.Data;
using AlMaximo.Web.Models;

namespace AlMaximo.Web.Repositories;

public class UsuarioRepository
{
    private readonly string _connectionString;

    public UsuarioRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection");
    }

    public Usuario? ObtenerPorEmail(string email)
    {
        using (SqlConnection cn = new SqlConnection(_connectionString))
        {
            SqlCommand cmd = new SqlCommand("sp_LoginUsuario", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@s_Email", email);

            cn.Open();

            using (SqlDataReader dr = cmd.ExecuteReader())
            {
                if (dr.Read())
                {
                    return new Usuario
                    {
                        PK_iUsuario = Convert.ToInt32(dr["PK_iUsuario"]),
                        s_Nombre = dr["s_Nombre"].ToString()!,
                        s_Email = dr["s_Email"].ToString()!,
                        s_Password = dr["s_Password"].ToString()!,
                        b_Activo = Convert.ToBoolean(dr["b_Activo"])
                    };
                }
            }
        }

        return null;
    }
}