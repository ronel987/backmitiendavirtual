using apimitiendavirtual.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace apimitiendavirtual.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClienteController : ControllerBase
    {
        private readonly TiendaVirtualDbContext BD;

        public ClienteController(TiendaVirtualDbContext context)
        {
            BD = context;
        }

        // GET -> /api/cliente/{id}
        [HttpGet("{id}", Name = "GetCliente")]
        public IActionResult GetCliente(int id)
        {
            var cliente = BD.Cliente.FirstOrDefault(c => c.Id == id);
            if (cliente == null) return NotFound();
            return Ok(cliente);
        }

        // POST -> /api/cliente
        [HttpPost]
        public IActionResult CrearCliente([FromBody] Cliente nuevoCliente)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            BD.Cliente.Add(nuevoCliente);
            BD.SaveChanges();

            return CreatedAtRoute("GetCliente", new { id = nuevoCliente.Id }, nuevoCliente);
        }

        // (Opcional) PUT -> /api/cliente/{id}
        [HttpPut("{id}")]
        public IActionResult ModificarCliente(int id, [FromBody] Cliente cliente)
        {
            if (cliente.Id != id) return BadRequest();
            BD.Entry(cliente).State = EntityState.Modified;
            BD.SaveChanges();
            return Ok();
        }

        // (Opcional) DELETE -> /api/cliente/{id}
        [HttpDelete("{id}")]
        public IActionResult EliminarCliente(int id)
        {
            var cliente = BD.Cliente.FirstOrDefault(c => c.Id == id);
            if (cliente == null) return NotFound();
            BD.Cliente.Remove(cliente);
            BD.SaveChanges();
            return Ok(cliente);
        }
    }
}