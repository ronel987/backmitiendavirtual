using apimitiendavirtual.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace apimitiendavirtual.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuarioController : ControllerBase
    {
        private readonly TiendaVirtualDbContext BD;

        public UsuarioController(TiendaVirtualDbContext contex)
        {
            BD = contex;
        }

        //GET -> /api/usuario
        [HttpGet]
        public IEnumerable<Usuario> ListaDeUsuarios()
        {
            return BD.Usuario.ToList();
        }

        //GET -> /api/usuario/1
        [HttpGet("{id}", Name = "UsuarioCreado")]
        public IActionResult DevolverUsuario(int id)
        {
            var usuario = BD.Usuario.FirstOrDefault(u => u.Id == id);

            if (usuario == null)
            {
                return NotFound();
            }

            return Ok(usuario);
        }

        //POST -> /api/usuario
        [HttpPost()]
        public IActionResult CrearUsuario([FromBody] Usuario datos_usuario)
        {
            if (ModelState.IsValid)
            {
                //guardas datos de usuario --> BD de SQL Sever
                BD.Usuario.Add(datos_usuario);
                BD.SaveChanges();

                return new CreatedAtRouteResult("UsuarioCreado", new { id = datos_usuario.Id }, datos_usuario);
            }

            return BadRequest(ModelState);
        }

        //PUT -> /api/usuario/1 (Para la actualización)
        [HttpPut("{id}")]
        public IActionResult ModificarUsuario([FromBody] Usuario datos_usuario, int id)
        {
            if (datos_usuario.Id != id)
            {
                return BadRequest();
            }

            BD.Entry(datos_usuario).State = EntityState.Modified;
            BD.SaveChanges();

            return Ok();
        }

        //DELETE -> /api/usuario/7 (Para la eliminación)
        [HttpDelete("{id}")]
        public IActionResult EliminarUsuario(int id)
        {

            var usuario = BD.Usuario.FirstOrDefault(u => u.Id == id);

            if (usuario == null)
            {
                return NotFound();
            }

            BD.Usuario.Remove(usuario);
            BD.SaveChanges();

            return Ok(usuario);
        }


    }
}
