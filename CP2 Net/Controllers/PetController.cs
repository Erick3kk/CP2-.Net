using CheckPoint002.Models;
using Microsoft.AspNetCore.Mvc;

namespace CheckPoint002.Controllers
{
    public class PetController : Controller
    {
        private static List<Pet> _pets = new List<Pet>();
        private static int _proximoId = 1;

        public IActionResult Index()
        {
            return View(_pets);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Pet pet)
        {
            pet.Id = _proximoId++;
            _pets.Add(pet);
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            var pet = _pets.FirstOrDefault(p => p.Id == id);
            if (pet == null) return NotFound();
            return View(pet);
        }

        [HttpPost]
        public IActionResult Edit(Pet petEditado)
        {
            var pet = _pets.FirstOrDefault(p => p.Id == petEditado.Id);
            if (pet == null) return NotFound();

            pet.UsuarioId = petEditado.UsuarioId;
            pet.Nome = petEditado.Nome;
            pet.Raca = petEditado.Raca;
            pet.Idade = petEditado.Idade;
            pet.Peso = petEditado.Peso;
            pet.Sexo = petEditado.Sexo;
            pet.Doencas = petEditado.Doencas;

            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var pet = _pets.FirstOrDefault(p => p.Id == id);
            if (pet == null) return NotFound();
            return View(pet);
        }

        [HttpPost]
        public IActionResult DeleteConfirmed(int id)
        {
            var pet = _pets.FirstOrDefault(p => p.Id == id);
            if (pet != null) _pets.Remove(pet);
            return RedirectToAction("Index");
        }
    }
}
