using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Proyecto_Zomai.Data;
using Proyecto_Zomai.Modelos;
using System.Data;

namespace Proyecto_Zomai.Repositorio
{
    public class CategoriaRepositorio
    {
        // Propiedad de solo lectura para el contexto de la base de datos
        private readonly ApplicationDbContext _dbContext;

        // Inyección de Dependencia
        public CategoriaRepositorio(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<DataSet> EjecutarSPCategoria(Categoria modeloCategoria)
        {
            var ProcesoParam = new SqlParameter("@PROCESO", SqlDbType.Int) { Value = modeloCategoria.PROCESO };
            var ID_CategoriaParam = new SqlParameter("@ID_CATEGORIA", SqlDbType.Int) { Value = modeloCategoria.ID_CATEGORIA };
            var NombreCategoriaParam = new SqlParameter("@NOMBRECATEGORIA", SqlDbType.VarChar, 50) { Value = modeloCategoria.NOMBRECATEGORIA };
            var DescripcionParam = new SqlParameter("@DESCRIPCION", SqlDbType.VarChar, 255) { Value = modeloCategoria.DESCRIPCION };

            var RespuestaParam = new SqlParameter("@RESPUESTA", SqlDbType.VarChar, 200)
            {
                Direction = ParameterDirection.Output
            };

            // Esta variable va a  recoger la respuesta de la base de datos
            var dataSet = new DataSet();

            // Bloques de codigo
            using (var comando = _dbContext.Database.GetDbConnection().CreateCommand())
            {
                comando.CommandType = CommandType.StoredProcedure; // Tipo de comando es un procedimiento almacenado
                comando.CommandText = "MAN_CATEGORIA"; // NOMBRE DEL PROCEDIMIENTO ALMACENADO

                //Agregar los parametros al comando
                comando.Parameters.Add(ProcesoParam);
                comando.Parameters.Add(ID_CategoriaParam);
                comando.Parameters.Add(NombreCategoriaParam);
                comando.Parameters.Add(DescripcionParam);
                comando.Parameters.Add(RespuestaParam);

                using (var data = new SqlDataAdapter((SqlCommand)comando))
                {
                    // llenar el DataSet con los resultados del procedimiento almacenado
                    // Task.Run ejecuta una funcion callback = () =>{}
                    await Task.Run(() =>
                    {
                        data.Fill(dataSet);
                    }
                    );
                }
                return dataSet;
            }

        }
    }
}
