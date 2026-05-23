namespace Proyecto_Zomai.Modelos
{
    public class Producto
    {
        public int PROCESO { get; set; } // INICIALIZAR LA PROPIEDAD
        public int ID_PRODUCTO{ get; set; }
        public string? NOMBRE { get; set; }
        public string? DESCRIPCION { get; set; }
        public decimal PRECIO { get; set; }
        public int STOCKMINIMO { get; set; }
        public int STOCKACTUAL { get; set; }
        public string? TALLA { get; set; }
        public string? COLOR { get; set; }
        public string? IMAGEN { get; set; }
        public int ID_CATEGORIA { get; set; }
        public int ID_PROVEEDOR { get; set; }
    }
}

