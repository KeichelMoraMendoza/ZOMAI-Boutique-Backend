using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Proyecto_Zomai.Data;
using Proyecto_Zomai.Modelos;
using System.Data;


namespace Proyecto_Zomai.Repositorio
{
    public class CarritoRepositorio
    {
        // Propiedad de solo lectura para el contexto de la base de datos
        private readonly ApplicationDbContext _dbContext;

        // Inyección de Dependencia
        public CarritoRepositorio(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<DataSet> EjecutarSPCarrito(Carrito modeloCarrito)
        {
            var ProcesoParam = new SqlParameter("@PROCESO", SqlDbType.Int) { Value = modeloCarrito.PROCESO };
            var ID_CarritoParam = new SqlParameter("@ID_CARRITO", SqlDbType.Int) { Value = modeloCarrito.ID_CARRITO };
            var ID_UsuarioParam = new SqlParameter("@ID_USUARIO", SqlDbType.Int) { Value = modeloCarrito.ID_USUARIO };
            var ID_ProductoParam = new SqlParameter("@ID_PRODUCTO", SqlDbType.Int) { Value = modeloCarrito.ID_PRODUCTO };
            var CantidadParam = new SqlParameter("@CANTIDAD", SqlDbType.Int) { Value = modeloCarrito.CANTIDAD };
            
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
                comando.CommandText = "MAN_CARRITO"; // NOMBRE DEL PROCEDIMIENTO ALMACENADO

                //Agregar los parametros al comando
                comando.Parameters.Add(ProcesoParam);
                comando.Parameters.Add(ID_CarritoParam);
                comando.Parameters.Add(ID_UsuarioParam);
                comando.Parameters.Add(ID_ProductoParam);
                comando.Parameters.Add(CantidadParam);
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
