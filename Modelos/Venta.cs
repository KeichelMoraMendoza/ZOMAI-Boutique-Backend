namespace Proyecto_Zomai.Modelos
{
    public class Venta
    {
        public int PROCESO {  get; set; } // INICILIZAR LA PROPIEDAD
        public int ID_VENTA { get; set; }
        public int ID_USUARIO { get; set; }
        public DateTime FECHA { get; set; }
        public decimal TOTAL { get; set; }
    }
}
