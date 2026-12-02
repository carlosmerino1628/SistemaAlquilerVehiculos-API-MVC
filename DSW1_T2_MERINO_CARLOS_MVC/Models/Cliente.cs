
namespace DSW1_T2_MERINO_CARLOS_MVC.Models
{
    public class Cliente
    {
        public int IdCliente { get; set; }
        public string Nombres { get; set; } = "";
        public string Apellidos { get; set; } = "";
        public string DNI { get; set; } = "";
        public string? Telefono { get; set; }
        public string? Correo { get; set; }
        public string? Direccion { get; set; }
    }
}
