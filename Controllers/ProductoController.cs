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
   // [Authorize]
    public class ProductoController : ControllerBase
    {
        private readonly ProductoRepositorio _productoRepositorio;

        // inyectando el repositorio en el constructor
        public ProductoController(ProductoRepositorio productoRepositorio)
        {
            _productoRepositorio = productoRepositorio;
        }

        //DECORADOR PARA DEFINIR QUE ESTE METODO RESPONDE A SOLICITUDES HTTP GET
        
        [HttpGet]

        public async Task<IActionResult> ObtenerProducto()
        {
            var modeloProducto = new Producto
            {
                PROCESO = 90,
                ID_PRODUCTO = 0,
                NOMBRE = "",
                DESCRIPCION = "",
                PRECIO = 0,
                STOCKMINIMO = 0,
                STOCKACTUAL = 0,
                TALLA = "",
                COLOR = "",
                IMAGEN = "",
                ID_CATEGORIA = 0,
                ID_PROVEEDOR = 0
            };







            var respuestaSP = await _productoRepositorio.EjecutarSPProducto(modeloProducto);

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

        public async Task<IActionResult> CrearProducto([FromBody] Producto modeloProducto)
        {
            var respuesta = await _productoRepositorio.EjecutarSPProducto(modeloProducto);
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

        public async Task<IActionResult> ActualizarProducto([FromBody] Producto modeloProducto)
        {
            var respuesta = await _productoRepositorio.EjecutarSPProducto(modeloProducto);
            if (respuesta != null)
            {
                return Ok();
            }
            else
            {
                return StatusCode(500, "Error en el servidor interno");
            }

        }

        [HttpDelete("{id}")]


        public async Task<IActionResult> EliminarProducto(int id)
        {
            var modeloProducto = new Producto
            {
                PROCESO = 3,
                ID_PRODUCTO = id,
                NOMBRE = "",
                DESCRIPCION = "",
                PRECIO = 0,
                STOCKMINIMO = 0,
                STOCKACTUAL = 0,
                TALLA = "",
                COLOR = "",
                IMAGEN = "",
                ID_CATEGORIA = 0,
                ID_PROVEEDOR = 0

            };

            var respuesta = await _productoRepositorio.EjecutarSPProducto(modeloProducto);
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
