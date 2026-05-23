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

    public class ProveedorController : ControllerBase
    {
        private readonly ProveedorRepositorio _proveedorRepositorio;

        // inyectando el repositorio en el constructor
        public ProveedorController(ProveedorRepositorio proveedorRepositorio)
        {
            _proveedorRepositorio = proveedorRepositorio;
        }

        //DECORADOR PARA DEFINIR QUE ESTE METODO RESPONDE A SOLICITUDES HTTP GET
        [HttpGet]
        public async Task<IActionResult> ObtenerProveedor()
        {
            var modeloProveedor = new Proveedor
            {
                PROCESO = 90,
                ID_PROVEEDOR = 0,
                NOMBREPROVEEDOR = "",
                TELEFONO = "",
                EMAIL = ""

            };







            var respuestaSP = await _proveedorRepositorio.EjecutarSPProveedor(modeloProveedor);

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
        public async Task<IActionResult> CrearProveedor([FromBody] Proveedor modeloProveedor)
        {
            var respuesta = await _proveedorRepositorio.EjecutarSPProveedor(modeloProveedor);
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
        public async Task<IActionResult> ActualizarProveedor([FromBody] Proveedor modeloProveedor)
        {
            var respuesta = await _proveedorRepositorio.EjecutarSPProveedor(modeloProveedor);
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
        public async Task<IActionResult> EliminarProveedor(int IDProveedor)
        {
            var modeloProveedor = new Proveedor
            {
                PROCESO = 3,
                ID_PROVEEDOR = IDProveedor,
                NOMBREPROVEEDOR = "",
                TELEFONO = "",
                EMAIL = ""

            };

            var respuesta = await _proveedorRepositorio.EjecutarSPProveedor(modeloProveedor);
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
