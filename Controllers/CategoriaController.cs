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

    public class CategoriaController : ControllerBase
    {
        private readonly CategoriaRepositorio _categoriaRepositorio;

        // inyectando el repositorio en el constructor
        public CategoriaController(CategoriaRepositorio categoriaRepositorio)
        {
            _categoriaRepositorio = categoriaRepositorio;
        }

        //DECORADOR PARA DEFINIR QUE ESTE METODO RESPONDE A SOLICITUDES HTTP GET
        [HttpGet]

        public async Task<IActionResult> ObtenerCategoria()
        {
            var modeloCategoria = new Categoria
            {
                PROCESO = 90,
                ID_CATEGORIA = 0,
                NOMBRECATEGORIA = "",
                DESCRIPCION = ""

            };







            var respuestaSP = await _categoriaRepositorio.EjecutarSPCategoria(modeloCategoria);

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

        public async Task<IActionResult> CrearCategoria([FromBody] Categoria modeloCategoria)
        {
            var respuesta = await _categoriaRepositorio.EjecutarSPCategoria(modeloCategoria);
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

        public async Task<IActionResult> ActualizarCategoria([FromBody] Categoria modeloCategoria)
        {
            var respuesta = await _categoriaRepositorio.EjecutarSPCategoria(modeloCategoria);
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

        public async Task<IActionResult> EliminarCategoria(int id)
        {
            var modeloCategoria = new Categoria
            {
                PROCESO = 3,
                ID_CATEGORIA = id ,
                NOMBRECATEGORIA = "",
                DESCRIPCION = ""

            };

            var respuesta = await _categoriaRepositorio.EjecutarSPCategoria(modeloCategoria);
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

