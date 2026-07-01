using System.Collections.Generic;

namespace AlMaximo.Web.Models.ViewModels
{
    public class ProductoViewModel
    {
        public Producto Producto { get; set; }
        public List<ProductoProveedor> Proveedores { get; set; } = new();
        public List<TipoProducto> CatTipoProducto { get; set; } = new();
        public List<Proveedor> CatProveedores { get; set; } = new();
    }
}