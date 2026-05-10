using CheckPoint002.Models;
using Microsoft.AspNetCore.Mvc;

namespace CheckPoint002.Controllers
{
    public class UsuarioController : Controller
    {
        private static List<Usuario> _usuarios = new List<Usuario>();
        private static int _proximoId = 1;

        public IActionResult Index()
        {
            return View(_usuarios);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Usuario usuario)
        {
            usuario.Id = _proximoId++;
            _usuarios.Add(usuario);
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            var usuario = _usuarios.FirstOrDefault(u => u.Id == id);
            if (usuario == null) return NotFound();
            return View(usuario);
        }

        [HttpPost]
        public IActionResult Edit(Usuario usuarioEditado)
        {
            var usuario = _usuarios.FirstOrDefault(u => u.Id == usuarioEditado.Id);
            if (usuario == null) return NotFound();

            usuario.Nome = usuarioEditado.Nome;
            usuario.Email = usuarioEditado.Email;
            usuario.Senha = usuarioEditado.Senha;
            usuario.Telefone = usuarioEditado.Telefone;

            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var usuario = _usuarios.FirstOrDefault(u => u.Id == id);
            if (usuario == null) return NotFound();
            return View(usuario);
        }

        [HttpPost]
        public IActionResult DeleteConfirmed(int id)
        {
            var usuario = _usuarios.FirstOrDefault(u => u.Id == id);
            if (usuario != null) _usuarios.Remove(usuario);
            return RedirectToAction("Index");
        }
    }
}
