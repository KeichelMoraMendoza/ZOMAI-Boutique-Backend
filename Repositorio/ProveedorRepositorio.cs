using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Proyecto_Zomai.Data;
using Proyecto_Zomai.Modelos;
using System.Data; 

namespace Proyecto_Zomai.Repositorio
{
    public class ProveedorRepositorio
    {
        // Propiedad de solo lectura para el contexto de la base de datos
        private readonly ApplicationDbContext _dbContext;

        // Inyección de Dependencia
        public ProveedorRepositorio(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<DataSet> EjecutarSPProveedor(Proveedor modeloProveedor)
        {
            var ProcesoParam = new SqlParameter("@PROCESO", SqlDbType.Int) { Value = modeloProveedor.PROCESO };
            var ID_ProveedorParam = new SqlParameter("@ID_PROVEEDOR", SqlDbType.Int) { Value = modeloProveedor.ID_PROVEEDOR };
            var NombreProveedorParam = new SqlParameter("@NOMBREPROVEEDOR", SqlDbType.VarChar, 100) { Value = modeloProveedor.NOMBREPROVEEDOR };
            var TelefonoParam = new SqlParameter("@TELEFONO", SqlDbType.VarChar, 20) { Value = modeloProveedor.TELEFONO };
            var EmailParam = new SqlParameter("@EMAIL", SqlDbType.VarChar, 100) { Value = modeloProveedor.EMAIL };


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
                comando.CommandText = "MAN_PROVEEDOR"; // NOMBRE DEL PROCEDIMIENTO ALMACENADO

                //Agregar los parametros al comando
                comando.Parameters.Add(ProcesoParam);
                comando.Parameters.Add(ID_ProveedorParam);
                comando.Parameters.Add(NombreProveedorParam);
                comando.Parameters.Add(TelefonoParam);
                comando.Parameters.Add(EmailParam);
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
