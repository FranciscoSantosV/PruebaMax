using System.ComponentModel.DataAnnotations;

namespace AlMaximo.Web.Models
{
    public class Producto
    {
        public int PK_iProducto { get; set; }

        [Required(ErrorMessage = "Selecciona un tipo de producto.")]
        public int FK_iTipoProducto { get; set; }

        public string? s_TipoProducto { get; set; }

        [Required(ErrorMessage = "La clave es obligatoria.")]
        public string s_Clave { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio.")]
        public string s_Nombre { get; set; }

        public bool b_Activo { get; set; }
        public decimal? d_Precio { get; set; }
        public List<ProductoProveedor> Proveedores { get; set; } = new();
    }
}