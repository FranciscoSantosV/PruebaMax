using Microsoft.Data.SqlClient;
using System.Data;
using AlMaximo.Web.Models;



namespace AlMaximo.Web.Repositories;

public class ProductoRepository
{
    private readonly string _connectionString;

    public ProductoRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection");
    }



    public List<Producto> BuscarProductos(string? clave, int? tipoProductoId)
    {
        var productos = new List<Producto>();

        using (SqlConnection cn = new SqlConnection(_connectionString))
        {
            SqlCommand cmd = new SqlCommand("sp_BuscarProductos", cn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@s_Clave", (object?)clave ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@FK_iTipoProducto", (object?)tipoProductoId ?? DBNull.Value);

            cn.Open();

            using (SqlDataReader dr = cmd.ExecuteReader())
            {
                while (dr.Read())
                {
                    productos.Add(new Producto
                    {
                        PK_iProducto = Convert.ToInt32(dr["PK_iProducto"]),
                        FK_iTipoProducto = 0, 
                        s_Clave = dr["s_Clave"].ToString()!,
                        s_Nombre = dr["s_Nombre"].ToString()!,
                        s_TipoProducto = dr["s_TipoProducto"].ToString()!,
                        b_Activo = Convert.ToBoolean(dr["b_Activo"]),
                        d_Precio = dr["d_Precio"] == DBNull.Value
                                    ? null
                                    : Convert.ToDecimal(dr["d_Precio"])
                    });
                }
            }
        }

        return productos;
    }



    public List<TipoProducto> ObtenerTiposProducto()
    {
        var lista = new List<TipoProducto>();

        using (SqlConnection cn = new SqlConnection(_connectionString))
        {
            SqlCommand cmd = new SqlCommand("sp_ObtenerTiposProducto", cn);
            cmd.CommandType = CommandType.StoredProcedure;

            cn.Open();

            using (SqlDataReader dr = cmd.ExecuteReader())
            {
                while (dr.Read())
                {
                    lista.Add(new TipoProducto
                    {
                        PK_iTipoProducto = Convert.ToInt32(dr["PK_iTipoProducto"]),
                        s_Nombre = dr["s_Nombre"].ToString()!
                    });
                }
            }
        }

        return lista;
    }


    public List<Proveedor> ObtenerProveedores()
    {
        var lista = new List<Proveedor>();

        using (SqlConnection cn = new SqlConnection(_connectionString))
        {
            SqlCommand cmd = new SqlCommand("sp_ObtenerProveedores", cn);
            cmd.CommandType = CommandType.StoredProcedure;

            cn.Open();

            using (SqlDataReader dr = cmd.ExecuteReader())
            {
                while (dr.Read())
                {
                    lista.Add(new Proveedor
                    {
                        PK_iProveedor = Convert.ToInt32(dr["PK_iProveedor"]),
                        s_Nombre = dr["s_Nombre"].ToString()!,
                        s_Descripcion = dr["s_Descripcion"] == DBNull.Value ? "" : dr["s_Descripcion"].ToString()!   
                    });
                }
            }
        }

        return lista;
    }


    public Producto? ObtenerProductoPorId(int id)
    {
        Producto? producto = null;

        using (SqlConnection cn = new SqlConnection(_connectionString))
        {
            SqlCommand cmd = new SqlCommand("sp_ObtenerProductoPorId", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PK_iProducto", id);

            cn.Open();

            using (SqlDataReader dr = cmd.ExecuteReader())
            {
                if (dr.Read())
                {
                    producto = new Producto
                    {
                        PK_iProducto = Convert.ToInt32(dr["PK_iProducto"]),
                        FK_iTipoProducto = Convert.ToInt32(dr["FK_iTipoProducto"]),
                        s_Clave = dr["s_Clave"].ToString()!,
                        s_Nombre = dr["s_Nombre"].ToString()!,
                        b_Activo = Convert.ToBoolean(dr["b_Activo"]),
                        d_Precio = dr["d_Precio"] == DBNull.Value
                                    ? null
                                    : Convert.ToDecimal(dr["d_Precio"])
                    };
                }

                if (producto != null && dr.NextResult())
                {
                    producto.Proveedores = new List<ProductoProveedor>();

                    while (dr.Read())
                    {
                        producto.Proveedores.Add(new ProductoProveedor
                        {
                            PK_iProductoProveedor = Convert.ToInt32(dr["PK_iProductoProveedor"]),
                            FK_iProveedor = Convert.ToInt32(dr["FK_iProveedor"]),
                            s_NombreProveedor = dr["s_NombreProveedor"].ToString()!,
                            s_DescripcionProveedor = dr["s_DescripcionProveedor"] == DBNull.Value ? "" : dr["s_DescripcionProveedor"].ToString()!,
                            s_ClaveProveedor = dr["s_ClaveProveedor"].ToString()!,
                            d_Costo = Convert.ToDecimal(dr["d_Costo"])
                        });
                    }
                }
            }
        }

        return producto;
    }

    public void ActualizarProducto(Producto producto)
    {
        using (SqlConnection cn = new SqlConnection(_connectionString))
        {
            SqlCommand cmd = new SqlCommand("sp_ActualizarProducto", cn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@PK_iProducto", producto.PK_iProducto);
            cmd.Parameters.AddWithValue("@FK_iTipoProducto", producto.FK_iTipoProducto);
            cmd.Parameters.AddWithValue("@s_Clave", producto.s_Clave);
            cmd.Parameters.AddWithValue("@s_Nombre", producto.s_Nombre);
            cmd.Parameters.AddWithValue("@b_Activo", producto.b_Activo);
            cmd.Parameters.AddWithValue("@d_Precio", (object?)producto.d_Precio ?? DBNull.Value);

            cn.Open();
            cmd.ExecuteNonQuery();
        }
    }


    public void EliminarProducto(int id)
    {
        using (SqlConnection cn = new SqlConnection(_connectionString))
        {
            SqlCommand cmd = new SqlCommand("sp_EliminarProducto", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PK_iProducto", id);

            cn.Open();
            cmd.ExecuteNonQuery();
        }
    }
    public int InsertarProducto(Producto producto)
    {
        using (SqlConnection cn = new SqlConnection(_connectionString))
        {
            SqlCommand cmd = new SqlCommand("sp_InsertarProducto", cn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@FK_iTipoProducto", producto.FK_iTipoProducto);
            cmd.Parameters.AddWithValue("@s_Clave", producto.s_Clave);
            cmd.Parameters.AddWithValue("@s_Nombre", producto.s_Nombre);
            cmd.Parameters.AddWithValue("@b_Activo", producto.b_Activo);
            cmd.Parameters.AddWithValue("@d_Precio", (object?)producto.d_Precio ?? DBNull.Value);

            var outputId = new SqlParameter("@PK_iProducto", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };
            cmd.Parameters.Add(outputId);

            cn.Open();
            cmd.ExecuteNonQuery();

            return Convert.ToInt32(outputId.Value);
        }
    }

    public void AgregarProductoProveedor(ProductoProveedor pp)
    {
        using (SqlConnection cn = new SqlConnection(_connectionString))
        {
            SqlCommand cmd = new SqlCommand("sp_AgregarProductoProveedor", cn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@FK_iProducto", pp.FK_iProducto);
            cmd.Parameters.AddWithValue("@FK_iProveedor", pp.FK_iProveedor);
            cmd.Parameters.AddWithValue("@s_ClaveProveedor", pp.s_ClaveProveedor);
            cmd.Parameters.AddWithValue("@d_Costo", pp.d_Costo);

            cn.Open();
            cmd.ExecuteNonQuery();
        }
    }

    public void EliminarProveedoresDeProducto(int idProducto)
    {
        using (SqlConnection cn = new SqlConnection(_connectionString))
        {
            SqlCommand cmd = new SqlCommand("sp_EliminarProveedoresDeProducto", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@FK_iProducto", idProducto);

            cn.Open();
            cmd.ExecuteNonQuery();
        }
    }


    public void ActualizarDescripcionProveedor(int idProveedor, string descripcion)
    {
        using (SqlConnection cn = new SqlConnection(_connectionString))
        {
            SqlCommand cmd = new SqlCommand("sp_ActualizarDescripcionProveedor", cn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@PK_iProveedor", idProveedor);
            cmd.Parameters.AddWithValue("@s_Descripcion", (object?)descripcion ?? DBNull.Value);

            cn.Open();
            cmd.ExecuteNonQuery();
        }
    }
}