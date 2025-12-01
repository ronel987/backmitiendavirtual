using apimitiendavirtual.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace apimitiendavirtual.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PedidosController : ControllerBase
    {
        private readonly TiendaVirtualDbContext BD;

        public PedidosController(TiendaVirtualDbContext context)
        {
            BD = context;
        }

        //GET -> /api/pedidos
        [HttpGet]
        public IEnumerable<Pedido> Pedidos()
        {
            return BD.Pedido.ToList();
        }

        //GET /api/pedidos/2
        [HttpGet("{id}", Name = "PedidoCreado")]
        public IActionResult Pedido(int id)
        {
            // Obtener el pedido incluyendo las entidades relacionadas para evitar crear nuevos contextos
            var pedido = BD.Pedido
                .Include(p => p.IdClienteNavigation)
                .Include(p => p.IdTarjetaNavigation)
                .Include(p => p.PedidoDetalles)
                .ThenInclude(pd => pd.IdProductoNavigation)
                .FirstOrDefault(p => p.Id == id);

            if (pedido == null)
                return NotFound();

            return Ok(pedido);
        }

        //POST -> /api/pedidos
        [HttpPost]
        public IActionResult CrearPedido([FromBody] Pedido pedido)
        {            
            //Pedido pedido = new Pedido();
            pedido.IdCliente = 2;
            pedido.IdTarjeta = 1;
            pedido.FechaHora = DateTime.Now;
            pedido.Estado = "EN PROCESO";
            decimal totalCalculado = 0;
            
            if (pedido.PedidoDetalles != null && pedido.PedidoDetalles.Any())
            {
                foreach (var detalle in pedido.PedidoDetalles)
                {                    
                    totalCalculado += detalle.SubTotal ?? 0;
                }
            }
            pedido.Total = totalCalculado;
            //si viene con PedidoDetalles se agregan en auto
            if (ModelState.IsValid)
            {
                BD.Pedido.Add(pedido);
                BD.SaveChanges();
                return new CreatedAtRouteResult("PedidoCreado", new { id = pedido.Id }, pedido);
            }
            return BadRequest(ModelState);
        }

        //PUT -> /api/pedidos/1
        [HttpPut("{id}")]
        public IActionResult AcualizarPedido([FromBody] Pedido pedido, int id)
        {
            if (pedido.Id != id)
            {
                return BadRequest();
            }

            BD.Entry(pedido).State = EntityState.Modified;
            BD.SaveChanges();

            return Ok();
        }

        //DELETE -> /api/pedidos/2 (Para la eliminación)
        [HttpDelete("{id}")]
        public IActionResult EliminarPedido(int id)
        {

            var pedido = BD.Pedido.FirstOrDefault(u => u.Id == id);

            if (pedido == null)
            {
                return NotFound();
            }

            BD.Pedido.Remove(pedido);
            BD.SaveChanges();

            return Ok(pedido);
        }

        // Usar el contexto inyectado en instancias del controlador en lugar de crear nuevos contextos
        private Cliente ObtenerCliente(int pIdCliente)
        {
            return BD.Cliente.FirstOrDefault(c => c.Id == pIdCliente);
        }

        private Tarjeta ObtenerTerjeta(int pIdTarjeta)
        {
            return BD.Tarjeta.FirstOrDefault(t => t.Id == pIdTarjeta);
        }


    }
}
