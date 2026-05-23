using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Proyecto_Zomai.Data;
using Proyecto_Zomai.Modelos;
using System.Data;

namespace Proyecto_Zomai.Repositorio
{
    public class VentaRepositorio
    {
        // Propiedad de solo lectura para el contexto de la base de datos
        private readonly ApplicationDbContext _dbContext;

        // Inyección de Dependencia
        public VentaRepositorio(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<DataSet> EjecutarSPVenta(Venta modeloVenta)
        {
            var ProcesoParam = new SqlParameter("@PROCESO", SqlDbType.Int) { Value = modeloVenta.PROCESO };
            var ID_VentaParam = new SqlParameter("@ID_VENTA", SqlDbType.Int) { Value = modeloVenta.ID_VENTA };
            var ID_UsuarioParam = new SqlParameter("@ID_USUARIO", SqlDbType.Int) { Value = modeloVenta.ID_USUARIO };
            var FechaParam = new SqlParameter("@FECHA", SqlDbType.DateTime) { Value = modeloVenta.FECHA };
            var TotalParam = new SqlParameter("@TOTAL", SqlDbType.Money) { Value = modeloVenta.TOTAL };
            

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
                comando.CommandText = "MAN_VENTA"; // NOMBRE DEL PROCEDIMIENTO ALMACENADO

                //Agregar los parametros al comando
                comando.Parameters.Add(ProcesoParam);
                comando.Parameters.Add(ID_VentaParam);
                comando.Parameters.Add(ID_UsuarioParam);
                comando.Parameters.Add(FechaParam);
                comando.Parameters.Add(TotalParam);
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
