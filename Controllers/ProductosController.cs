using apimitiendavirtual.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace apimitiendavirtual.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductosController : ControllerBase
    {
        private readonly TiendaVirtualDbContext BD;

        public ProductosController(TiendaVirtualDbContext context)
        {
            BD = context;
        }

        //GET -> /api/productos
        [HttpGet]
        public IEnumerable<Producto> Productos()
        {
            return BD.Producto
        .Include(p => p.IdMarcaNavigation) 
        .Include(p => p.IdCategoriaNavigation) 
        .ToList();
        }

        //GET -> /api/productos/destacados
        [HttpGet("destacados")]
        public IEnumerable<Producto> ProductosDestacados()
        {
            List<Producto> listaProductos = new List<Producto>();

            listaProductos = (from p in BD.Producto
                              where p.Destacado == true && p.Activo == true
                              select p).ToList();

            return listaProductos;
        }

        //GET -> /api/productos/porcategoria/2
        [HttpGet("porcategoria/{id}")]
        public IEnumerable<Producto> ProductosPorCategoria(int id)
        {
            var listaProductos = BD.Producto
            .Include(p => p.IdMarcaNavigation) // <--- ESTA ES LA CLAVE
            .Where(p => p.Activo == true && p.IdCategoria == id)
            .ToList();
            return listaProductos;
        }

        //GET -> /api/productos/producto/2
        [HttpGet("producto/{id}")]
        public IActionResult Producto(int id)
        {
            // Use a projection that EF Core can translate to SQL and that avoids loading full navigation collections
            var producto = BD.Producto
                .Where(p => p.Id == id)
                .Select(p => new
                {
                    p.Id,
                    p.IdCategoria,
                    p.IdMarca,
                    p.Nombre,
                    p.Descripcion,
                    p.Precio,
                    p.Url,
                    p.Destacado,
                    p.Activo,
                    Categoria = p.IdCategoriaNavigation == null ? null : new
                    {
                        p.IdCategoriaNavigation.Id,
                        p.IdCategoriaNavigation.Nombre,
                        p.IdCategoriaNavigation.Activo
                    },
                    Marca = p.IdMarcaNavigation == null ? null : new
                    {
                        p.IdMarcaNavigation.Id,
                        p.IdMarcaNavigation.Nombre
                    }
                })
                .FirstOrDefault();

            if (producto == null)
                return NotFound();

            return Ok(producto);
        }

        // keep helper methods if needed elsewhere; do not call them inside EF projections
        private Categoria ObtenerCategoria(int p_id_cat)
        {
            return BD.Categoria.FirstOrDefault(c => c.Id == p_id_cat)!;
        }

        private Marca ObtenerMarca(int p_id_mar)
        {
            return BD.Marca.FirstOrDefault(m => m.Id == p_id_mar)!;
        }


    }
}
