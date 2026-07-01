namespace AlMaximo.Web.Models
{
    public class ProductoProveedor
    {
        public int PK_iProductoProveedor { get; set; }
        public int FK_iProducto { get; set; }
        public int FK_iProveedor { get; set; }
        public string s_NombreProveedor { get; set; }

        public string s_DescripcionProveedor { get; set; }
        public string s_ClaveProveedor { get; set; }
        public decimal d_Costo { get; set; }
    }
}