using Microsoft.EntityFrameworkCore;


namespace Proyecto_Zomai.Data
{
    public class ApplicationDbContext : DbContext
    {
        //Atributos o propiedades
        //Metodos
        //Constructor

        //int es un tipo primitivo en C#

        //tipos genericos

        //Tipo de Dato Generico <>
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }
    }
}
