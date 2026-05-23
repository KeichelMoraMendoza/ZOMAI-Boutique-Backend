using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Proyecto_Zomai.Data;
using Proyecto_Zomai.Modelos;
using System.Data;


namespace Proyecto_Zomai.Repositorio
{
    public class UsuarioRepositorio
    {

        // Propiedad de solo lectura para el contexto de la base de datos
        private readonly ApplicationDbContext _dbContext;

        // Inyección de Dependencia
        public UsuarioRepositorio(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<DataSet> EjecutarSPUsuario(Usuario modeloUsuario)
        {
            var ProcesoParam = new SqlParameter("@PROCESO", SqlDbType.Int) { Value = modeloUsuario.PROCESO };
            var ID_UsuarioParam = new SqlParameter("@ID_USUARIO", SqlDbType.Int) { Value = modeloUsuario.ID_USUARIO };
            var NombreUsuarioParam = new SqlParameter("@NOMBREUSUARIO", SqlDbType.VarChar, 20) { Value = modeloUsuario.NombreUsuario};
            var ContrasenaParam = new SqlParameter("@CONTRASENA", SqlDbType.VarChar, 256) { Value = modeloUsuario.ContrasenaHash };
            var CorreoElectronicoParam = new SqlParameter("@CORREOELECTRONICO", SqlDbType.VarChar, 100) { Value = modeloUsuario.CorreoElectronico };
            var NombreCompletoParam = new SqlParameter("@NOMBRECOMPLETO", SqlDbType.VarChar, 100) { Value = modeloUsuario.NombreCompleto };
            var ActivoParam = new SqlParameter("@ACTIVO", SqlDbType.Int) { Value = modeloUsuario.Activo };
            var RolParam = new SqlParameter("@ROL", SqlDbType.VarChar, 50) { Value = modeloUsuario.Rol };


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
                comando.CommandText = "MAN_USUARIO"; // NOMBRE DEL PROCEDIMIENTO ALMACENADO

                //Agregar los parametros al comando
                comando.Parameters.Add(ProcesoParam);
                comando.Parameters.Add(ID_UsuarioParam);
                comando.Parameters.Add(NombreUsuarioParam);
                comando.Parameters.Add(ContrasenaParam);
                comando.Parameters.Add(CorreoElectronicoParam);
                comando.Parameters.Add(NombreCompletoParam);
                comando.Parameters.Add(ActivoParam);
                comando.Parameters.Add(RolParam);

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
