using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Proyecto_Zomai.Data;
using Proyecto_Zomai.Modelos;
using System.Data;

namespace Proyecto_Zomai.Repositorio
{
    public class LoginRepositorio
    {
        public readonly ApplicationDbContext _contextDb;

        public LoginRepositorio( ApplicationDbContext dbContext)
        {
            _contextDb = dbContext; 
        }

        public async Task<DataSet> EjecutarLogin(LoginUsuario usuario)
        {
            var UsuarioParam = new SqlParameter("@Usuario", SqlDbType.VarChar, 50) { Value = usuario.Usuario ?? (object)DBNull.Value };
            var ContrasenaParam = new SqlParameter("@Password", SqlDbType.VarChar, 50) { Value = usuario.Contrasena ?? (object)DBNull.Value };

            var RespuestaParam = new SqlParameter("@RESPUESTA", SqlDbType.VarChar, 200)
            {
                Direction = ParameterDirection.Output
            };

            // declarar la variable dataset para almacenar e resultado del sp
            var dataset = new DataSet();

            using (var comando = _contextDb.Database.GetDbConnection().CreateCommand())
            {
                comando.CommandType = CommandType.StoredProcedure;
                comando.CommandText = "SP_VALIDARLOGIN";

                //Agregar los parametros al comando
                comando.Parameters.Add(UsuarioParam);
                comando.Parameters.Add(ContrasenaParam);
                comando.Parameters.Add(RespuestaParam);

                using (var data = new SqlDataAdapter((SqlCommand)comando))
                {
                    // llenar el DataSet con los resultados del procedimiento almacenado
                    // Task.Run ejecuta una funcion callback = () =>{}
                    await Task.Run(() =>
                    {
                        data.Fill(dataset);
                    }
                    );
                }
                return dataset;
            }
        }
    }
}
