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
    [Authorize]

    public class CarritoController : ControllerBase
    {
        private readonly CarritoRepositorio _carritoRepositorio;

        // inyectando el repositorio en el constructor
        public CarritoController(CarritoRepositorio carritoRepositorio)
        {
            _carritoRepositorio = carritoRepositorio;
        }

        //DECORADOR PARA DEFINIR QUE ESTE METODO RESPONDE A SOLICITUDES HTTP GET
        [HttpGet]
        public async Task<IActionResult> ObtenerCarrito()
        {
            var modeloCarrito = new Carrito
            {
                PROCESO = 90,
                ID_CARRITO = 0,
                ID_USUARIO = 0,
                ID_PRODUCTO = 0,
                CANTIDAD = 0

            };







            var respuestaSP = await _carritoRepositorio.EjecutarSPCarrito(modeloCarrito);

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

        public async Task<IActionResult> CrearCarrito([FromBody] Carrito modeloCarrito)
        {
            var respuesta = await _carritoRepositorio.EjecutarSPCarrito(modeloCarrito);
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

        public async Task<IActionResult> ActualizarCarrito([FromBody] Carrito modeloCarrito)
        {
            var respuesta = await _carritoRepositorio.EjecutarSPCarrito(modeloCarrito);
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

        public async Task<IActionResult> EliminarCarrito(int IDCarrito)
        {
            var modeloCarrito = new Carrito
            {
                PROCESO = 3,
                ID_CARRITO = IDCarrito,
                ID_USUARIO = 0,
                ID_PRODUCTO = 0,
                CANTIDAD = 0


            };

            var respuesta = await _carritoRepositorio.EjecutarSPCarrito(modeloCarrito);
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
