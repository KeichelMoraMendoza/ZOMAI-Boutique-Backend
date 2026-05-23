using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Proyecto_Zomai.Data;
using Proyecto_Zomai.Modelos;
using System.Data;

namespace Proyecto_Zomai.Repositorio
{
    public class ProductoRepositorio
    {
        // Propiedad de solo lectura para el contexto de la base de datos
        private readonly ApplicationDbContext _dbContext;

        // Inyección de Dependencia
        public ProductoRepositorio(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<DataSet> EjecutarSPProducto(Producto modeloProducto)
        {
            var ProcesoParam = new SqlParameter("@PROCESO", SqlDbType.Int) { Value = modeloProducto.PROCESO };
            var ID_ProductoParam = new SqlParameter("@ID_PRODUCTO", SqlDbType.Int) { Value = modeloProducto.ID_PRODUCTO };
            var NombreParam = new SqlParameter("@NOMBRE", SqlDbType.VarChar, 100) { Value = modeloProducto.NOMBRE };
            var DescripcionParam = new SqlParameter("@DESCRIPCION", SqlDbType.VarChar, 255) { Value = modeloProducto.DESCRIPCION };
            var PrecioParam = new SqlParameter("@PRECIO", SqlDbType.Money) { Value = modeloProducto.PRECIO };
            var StockMinimoParam = new SqlParameter("@STOCKMINIMO", SqlDbType.Int) { Value = modeloProducto.STOCKMINIMO };
            var StockActualParam = new SqlParameter("@STOCKACTUAL", SqlDbType.Int) { Value = modeloProducto.STOCKACTUAL };
            var TallaParam = new SqlParameter("@TALLA", SqlDbType.VarChar, 10) { Value = modeloProducto.TALLA };
            var ColorParam = new SqlParameter("@COLOR", SqlDbType.VarChar, 30) { Value = modeloProducto.COLOR };
            var ImagenParam = new SqlParameter("@IMAGEN", SqlDbType.VarChar, 255) { Value = modeloProducto.IMAGEN };
            var ID_CategoriaParam = new SqlParameter("@ID_CATEGORIA", SqlDbType.Int) { Value = modeloProducto.ID_CATEGORIA };
            var ID_ProveedorParam = new SqlParameter("@ID_PROVEEDOR", SqlDbType.Int) { Value = modeloProducto.ID_PROVEEDOR };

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
                comando.CommandText = "MAN_PRODUCTO"; // NOMBRE DEL PROCEDIMIENTO ALMACENADO

                //Agregar los parametros al comando
                comando.Parameters.Add(ProcesoParam);
                comando.Parameters.Add(ID_ProductoParam);
                comando.Parameters.Add(NombreParam);
                comando.Parameters.Add(DescripcionParam);
                comando.Parameters.Add(PrecioParam);
                comando.Parameters.Add(StockActualParam);
                comando.Parameters.Add(StockMinimoParam);
                comando.Parameters.Add(TallaParam);
                comando.Parameters.Add(ColorParam);
                comando.Parameters.Add(ImagenParam);
                comando.Parameters.Add(ID_CategoriaParam);
                comando.Parameters.Add(ID_ProveedorParam);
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
