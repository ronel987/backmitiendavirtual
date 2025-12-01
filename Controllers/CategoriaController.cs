using apimitiendavirtual.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace apimitiendavirtual.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriaController : ControllerBase
    {
        private readonly TiendaVirtualDbContext BD;

        public CategoriaController(TiendaVirtualDbContext context)
        {
            BD = context;
        }

        //GET -> /api/categoria
        [HttpGet]
        public IActionResult Categorias()
        {
            try
            {
                return Ok(BD.Categoria.ToList());
            }
            catch
            {
                return NotFound();
            }
        }

        //GET -> /api/categoria/activas
        [HttpGet("activas")]
        public IEnumerable<Categoria> CategoriasActivas()
        {
            List<Categoria> listaCategorias = new List<Categoria>();

            listaCategorias = (from c in BD.Categoria where c.Activo == true select c).ToList();

            return listaCategorias;
        }

        //GET -> /api/categoria/individual/2
        [HttpGet("individual/{id}", Name = "MostrarUnaCategoria")]
        public IActionResult MostrarCategoria(int id)
        {
            var categoria = BD.Categoria.FirstOrDefault(c => c.Id == id);
            if (categoria == null)
            {
                return NotFound();
            }
            return Ok(categoria);
        }

        //GET -> /api/categoria/estado/1 (1: activa y 0: inactiva)
        [HttpGet("estado/{id}", Name = "CategoriaPorEstado")]
        public IEnumerable<Categoria> CategoriaPorEstado(int id)
        {
            List<Categoria> listaCategorias = new List<Categoria>();

            if (id == 1)
            {
                listaCategorias = (from c in BD.Categoria where c.Activo == true select c).ToList();
            }
            if (id == 0)
            {
                listaCategorias = (from c in BD.Categoria where c.Activo == false select c).ToList();
            }

            return listaCategorias;
        }

        //POST -> /api/categoria
        [HttpPost]
        public IActionResult CrearCategoria([FromBody] Categoria ucategoria)
        {
            if (ModelState.IsValid)
            {
                BD.Categoria.Add(ucategoria);
                BD.SaveChanges();
                return new CreatedAtRouteResult("CategoriaCreada", new { id = ucategoria.Id, ucategoria });
            }
            return BadRequest(ModelState);
        }

        //PUT -> /api/categoria/2
        [HttpPut("{id}")]
        public IActionResult ModificarCategoria([FromBody] Categoria ucategoria, int id)
        {
            if (ucategoria.Id != id)
            {
                return BadRequest();
            }
            BD.Entry(ucategoria).State = EntityState.Modified;
            BD.SaveChanges();

            return Ok();
        }

        //DELETE -> /api/categoria/4
        [HttpDelete("{id}")]
        public IActionResult EliminarCategoria(int id)
        {
            var categoria = BD.Categoria.FirstOrDefault(c => c.Id == id);
            if (categoria == null)
            {
                return NotFound();
            }
            int productosAsociados = BD.Producto.Count(p => p.IdCategoria == id);
            if (productosAsociados > 0)
            {            
                // Devolvemos un 409 Conflict, 
                return Conflict(new
                {
                    mensaje = $"No se puede eliminar la categoría '{categoria.Nombre}' porque tiene {productosAsociados} producto(s) asociado(s).",
                    productos = productosAsociados
                });
            }
            try
            {
                BD.Categoria.Remove(categoria);
                BD.SaveChanges();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error al intentar eliminar la categoría.", error = ex.Message });
            }
            return Ok(new { mensaje = "Categoría eliminada exitosamente.", categoria = categoria });
        }



    }
}
