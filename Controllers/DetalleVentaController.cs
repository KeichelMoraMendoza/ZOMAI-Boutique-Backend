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

    public class DetalleVentaController : ControllerBase
    {
        private readonly DetalleVentaRepositorio _detalleventaRepositorio;

        // inyectando el repositorio en el constructor
        public DetalleVentaController(DetalleVentaRepositorio detalleventaRepositorio)
        {
            _detalleventaRepositorio = detalleventaRepositorio;
        }

        //DECORADOR PARA DEFINIR QUE ESTE METODO RESPONDE A SOLICITUDES HTTP GET
        [HttpGet]

        public async Task<IActionResult> ObtenerDetalleVenta()
        {
            var modeloDetalleVenta = new DetalleVenta
            {
                PROCESO = 90,
                ID_DETALLE = 0,
                ID_VENTA = 0,
                ID_PRODUCTO = 0,
                CANTIDAD = 0,
                PRECIOUNITARIO = 0

            };







            var respuestaSP = await _detalleventaRepositorio.EjecutarSPDetalleVenta(modeloDetalleVenta);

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

        public async Task<IActionResult> CrearDetalleVenta([FromBody] DetalleVenta modeloDetalleVenta)
        {
            var respuesta = await _detalleventaRepositorio.EjecutarSPDetalleVenta(modeloDetalleVenta);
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

        public async Task<IActionResult> ActualizarDetalleVenta([FromBody] DetalleVenta modeloDetalleVenta)
        {
            var respuesta = await _detalleventaRepositorio.EjecutarSPDetalleVenta(modeloDetalleVenta);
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

        public async Task<IActionResult> EliminarDetalleVenta(int IDDetalleVenta)
        {
            var modeloDetalleVenta = new DetalleVenta
            {
                PROCESO = 90,
                ID_DETALLE = IDDetalleVenta,
                ID_VENTA = 0,
                ID_PRODUCTO = 0,
                CANTIDAD = 0,
                PRECIOUNITARIO = 0


            };

            var respuesta = await _detalleventaRepositorio.EjecutarSPDetalleVenta(modeloDetalleVenta);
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
