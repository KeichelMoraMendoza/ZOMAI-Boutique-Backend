using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Proyecto_Zomai.Data;
using Proyecto_Zomai.Modelos;
using System.Data;

namespace Proyecto_Zomai.Repositorio
{
    public class DetalleVentaRepositorio
    {
        // Propiedad de solo lectura para el contexto de la base de datos
        private readonly ApplicationDbContext _dbContext;

        // Inyección de Dependencia
        public DetalleVentaRepositorio(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<DataSet> EjecutarSPDetalleVenta(DetalleVenta modeloDetalleVenta)
        {
            var ProcesoParam = new SqlParameter("@PROCESO", SqlDbType.Int) { Value = modeloDetalleVenta.PROCESO };
            var ID_DetalleParam = new SqlParameter("@ID_DETALLE", SqlDbType.Int) { Value = modeloDetalleVenta.ID_DETALLE };
            var ID_VentaParam = new SqlParameter("@ID_VENTA", SqlDbType.Int) { Value = modeloDetalleVenta.ID_VENTA };
            var ID_ProductoParam = new SqlParameter("@ID_PRODUCTO", SqlDbType.Int) { Value = modeloDetalleVenta.ID_PRODUCTO };
            var CantidadParam = new SqlParameter("@CANTIDAD", SqlDbType.Int) { Value = modeloDetalleVenta.CANTIDAD };
            var PrecioUnitarioParam = new SqlParameter("@PRECIOUNITARIO", SqlDbType.Money) { Value = modeloDetalleVenta.PRECIOUNITARIO };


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
                comando.CommandText = "MAN_DETALLEVENTA"; // NOMBRE DEL PROCEDIMIENTO ALMACENADO

                //Agregar los parametros al comando
                comando.Parameters.Add(ProcesoParam);
                comando.Parameters.Add(ID_DetalleParam);
                comando.Parameters.Add(ID_VentaParam);
                comando.Parameters.Add(ID_ProductoParam);
                comando.Parameters.Add(CantidadParam);
                comando.Parameters.Add(PrecioUnitarioParam);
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
