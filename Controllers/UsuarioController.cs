using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Proyecto_Zomai.Modelos;
using Proyecto_Zomai.Repositorio;
using System.Data;


namespace Proyecto_Zomai.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    //[Authorize]

    public class UsuarioController : ControllerBase
    {

        private readonly UsuarioRepositorio _usuarioRepositorio;

        // inyectando el repositorio en el constructor
        public UsuarioController(UsuarioRepositorio usuarioRepositorio)
        {
            _usuarioRepositorio = usuarioRepositorio;
        }

        //DECORADOR PARA DEFINIR QUE ESTE METODO RESPONDE A SOLICITUDES HTTP GET

        [HttpGet]
        public async Task<IActionResult> ObtenerUsuario()
        {
            var modeloUsuario = new Usuario
            {
                PROCESO = 90,
                ID_USUARIO = 0,
                NombreUsuario = "",
                ContrasenaHash = "",
                CorreoElectronico = "",
                NombreCompleto = "",
                FechaDeCreacion = DateTime.Now,
                UltimoAcceso = DateTime.Now,
                Activo = 0,
                Rol = ""
            };







            var respuestaSP = await _usuarioRepositorio.EjecutarSPUsuario(modeloUsuario);

            var listaRespuesta = new List<Dictionary<string, object>>();

            foreach (DataRow fila in respuestaSP.Tables[0].Rows)
            {
                var filaDatos = new Dictionary<string, object>();

                foreach (DataColumn columna in respuestaSP.Tables[0].Columns)
                {
                    filaDatos[columna.ColumnName] = fila[columna];
                }

                listaRespuesta.Add(filaDatos);
            }



            return new OkObjectResult(listaRespuesta);
        }

        [HttpPost]
        public async Task<IActionResult> CrearUsuario([FromBody] Usuario modeloUsuario)
        {
            var respuesta = await _usuarioRepositorio.EjecutarSPUsuario(modeloUsuario);
            if (respuesta != null)
            {
                return Ok();
            }
            else
            {
                return StatusCode(500, "Error en el servidor interno");
            }

        }

        [HttpPut]
        public async Task<IActionResult> ActualizarUsuario([FromBody] Usuario modeloUsuario)
        {
            var respuesta = await _usuarioRepositorio.EjecutarSPUsuario(modeloUsuario);
            if (respuesta != null)
            {
                return Ok();
            }
            else
            {
                return StatusCode(500, "Error en el servidor interno");
            }

        }

        [HttpDelete]
        public async Task<IActionResult> EliminarUsuario(int ID_USUARIO)
        {
            var modeloUsuario = new Usuario
            {
                PROCESO = 3,
                ID_USUARIO = 0,
                NombreUsuario = "",
                ContrasenaHash = "",
                CorreoElectronico = "",
                NombreCompleto = "",
                FechaDeCreacion = DateTime.Now,
                UltimoAcceso = DateTime.Now,
                Activo = 0,
                Rol = ""

            };

            var respuesta = await _usuarioRepositorio.EjecutarSPUsuario(modeloUsuario);
            if (respuesta != null)
            {
                return Ok();
            }
            else
            {
                return StatusCode(500, "Error en el servidor interno");
            }
        }

    }
}
