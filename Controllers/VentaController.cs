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

    public class VentaController : ControllerBase
    {
        private readonly VentaRepositorio _ventaRepositorio;

        // inyectando el repositorio en el constructor
        public VentaController(VentaRepositorio ventaRepositorio)
        {
            _ventaRepositorio = ventaRepositorio;
        }

        //DECORADOR PARA DEFINIR QUE ESTE METODO RESPONDE A SOLICITUDES HTTP GET
        [HttpGet]
        public async Task<IActionResult> ObtenerVenta()
        {
            var modeloVenta = new Venta
            {
                PROCESO = 90,
                ID_VENTA = 0,
                ID_USUARIO = 0,
                FECHA = DateTime.Now,
                TOTAL = 0

            };







            var respuestaSP = await _ventaRepositorio.EjecutarSPVenta(modeloVenta);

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
        public async Task<IActionResult> CrearVenta([FromBody] Venta modeloVenta)
        {
            var respuesta = await _ventaRepositorio.EjecutarSPVenta(modeloVenta);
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
        public async Task<IActionResult> ActualizarVenta([FromBody] Venta modeloVenta)
        {
            var respuesta = await _ventaRepositorio.EjecutarSPVenta(modeloVenta);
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
        public async Task<IActionResult> EliminarVenta(int IDVenta)
        {
            var modeloVenta = new Venta 
            {
                PROCESO = 3,
                ID_VENTA = IDVenta,
                ID_USUARIO = 0,
                FECHA = DateTime.Now,
                TOTAL = 0


            };

            var respuesta = await _ventaRepositorio.EjecutarSPVenta(modeloVenta);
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
