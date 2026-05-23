namespace Proyecto_Zomai.Modelos
{
    public class DetalleVenta
    {
        public int PROCESO { get; set; } // INICIALIZAR A PROPIEDAD
        public int ID_DETALLE { get; set; }
        public int ID_VENTA { get; set; }
        public int ID_PRODUCTO { get; set; }
        public int CANTIDAD { get; set; }
        public decimal PRECIOUNITARIO { get; set; }
    }
}
