namespace AlMaximo.Web.Models
{
    public class Usuario
    {
        public int PK_iUsuario { get; set; }
        public string s_Nombre { get; set; }
        public string s_Email { get; set; }
        public string s_Password { get; set; }
        public bool b_Activo { get; set; }
    }
}