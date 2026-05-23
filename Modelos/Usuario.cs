namespace Proyecto_Zomai.Modelos
{
    public class Usuario
    {
        public int PROCESO {  get; set; } //INICIAIZAR LA PROPIEDAD
        public int ID_USUARIO { get; set; }
        public string? NombreUsuario { get; set; }
        public string? ContrasenaHash { get; set; }
        public string? CorreoElectronico { get; set; }
        public string? NombreCompleto { get; set; }
        public DateTime? FechaDeCreacion { get; set; }
        public DateTime? UltimoAcceso { get; set; }
        public int Activo { get; set; }
        public string? Rol { get; set; }



    }
}
