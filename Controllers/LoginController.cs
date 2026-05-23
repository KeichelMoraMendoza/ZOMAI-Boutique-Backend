using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Proyecto_Zomai.Modelos;
using Proyecto_Zomai.Repositorio;
using System.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Security;
using System.Security.Claims;
using System.Text;

namespace Proyecto_Zomai.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class LoginController : ControllerBase
    {
        public readonly LoginRepositorio _loginRepositorio;
        public string ClaveSecreta = string.Empty;
        public LoginController(LoginRepositorio loginRepositorio, IConfiguration configuration)
        {
            _loginRepositorio = loginRepositorio;
            ClaveSecreta = configuration.GetSection("ApiSettings:Secreta").Value ?? "ClaveDefectoSuperSegura123";
        }

        [HttpPost]

        public async Task<IActionResult> Login([FromBody] LoginUsuario usuario)
        {
            var resultado = await _loginRepositorio.EjecutarLogin(usuario);

            // Verifica si el resutado es nulo lo que indica credenciales invalidas
            if (resultado == null)
            {
                return Unauthorized(new { mensaje = "Credenciales inválidas" });

            }

            var usuarioInfo = resultado.Tables[0].AsEnumerable().Select(
                    row => new
                    {

                        ID_USUARIO = row["ID_USUARIO"].ToString(),
                        NombreUsuario = row["NombreUsuario"].ToString(),
                        ContrasenaHash = row["ContrasenaHash"].ToString(),
                        CorreoElectronico = row["CorreoElectronico"].ToString(),
                        NombreCompleto = row["NombreCompleto"].ToString(),
                        FechaDeCreacion = row["FechaDeCreacion"].ToString(),
                        UltimoAcceso = row["UltimoAcceso"].ToString(),
                        Activo = row["Activo"].ToString(),
                        Rol = row["Rol"].ToString(),

                    }
                ).ToList();
            // construir el token
            // instanciar la clase jwtservice y generar el token
            var manejadorJwt = new JwtSecurityTokenHandler();

            // CONVERTIR CLAVE SECRETA EN BYTES
            var key = Encoding.ASCII.GetBytes(ClaveSecreta);

            //crear el descriptor del token con la informaciondel usuario y las credenciales de firma
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                    {
                        // Identificadores principales
                        new Claim(ClaimTypes.NameIdentifier, usuarioInfo[0].ID_USUARIO ?? ""),
                        new Claim(ClaimTypes.Name, usuarioInfo[0].NombreUsuario ?? ""),
                        new Claim(ClaimTypes.Email, usuarioInfo[0].CorreoElectronico ?? ""),
                        new Claim(ClaimTypes.Role, usuarioInfo[0].Rol ?? ""),

                        // Datos informativos para el perfil
                        new Claim("NombreCompleto", usuarioInfo[0].NombreCompleto ?? ""),
                        new Claim("FechaCreacion", usuarioInfo[0].FechaDeCreacion ?? "".ToString()),
                        new Claim("UltimoAcceso", usuarioInfo[0].UltimoAcceso?.ToString() ?? "N/A"),
                        new Claim("EstadoActivo", usuarioInfo[0].Activo ?? "".ToString()),
                    }
                ),
                Expires = DateTime.UtcNow.AddMinutes(5),
                SigningCredentials = new SigningCredentials(
                        new SymmetricSecurityKey(key),
                        SecurityAlgorithms.HmacSha256Signature
                    )
            };


            // generar el token utilizandoel manejador de jwt
            var token = manejadorJwt.CreateToken(tokenDescriptor);

            // devolver el token al cliente
            var respuestaToken = new
            {
                token = manejadorJwt.WriteToken(token),
                Usuario = usuarioInfo
            };

            // devolver el token y la informacion del usuario a cliente
            return Ok(respuestaToken);

        }

    }
}
 

