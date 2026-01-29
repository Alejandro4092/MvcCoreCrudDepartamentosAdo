using Microsoft.AspNetCore.Mvc;
using MvcCoreCrudDepartamentosAdo.Models;
using MvcCoreCrudDepartamentosAdo.Repositories;

namespace MvcCoreCrudDepartamentosAdo.Controllers
{
    public class DepartamentosController : Controller
    {
        private RepositoryDepartamentos repo;
        public DepartamentosController()
        {
            this.repo = new RepositoryDepartamentos();
        }
        public async Task<IActionResult> Index()
        {
            List<Departamento> hospitales = await this.repo.GetDepartamentosAsync();
            return View(hospitales);
        }
        public async Task<IActionResult> Details(int id)
        {
            Departamento departamento = await this.repo.FindDepartamentoAsync(id);

            return View(departamento);
        }
        public IActionResult Create()
        {
            return View();
        }

        //En los métodos POST de los controladores SI que recibimos
        //los objetos
        [HttpPost]
        public async Task<IActionResult> Create(Departamento departamento)
        {
            await this.repo.InsertDepartamentoAsync
                (departamento.IdDepartamento, departamento.Nombre
                , departamento.Localidad);
            ViewData["MENSAJE"] = "Departamento insertado";
            return RedirectToAction("Index");
        }
        public async Task<IActionResult> Edit(int id)
        {
            Departamento departamento =
                await this.repo.FindDepartamentoAsync(id);
            return View(departamento);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Departamento departamento)
        {
            await this.repo.UpdateDepartamentoAsync
                (departamento.IdDepartamento, departamento.Nombre, departamento.Localidad);
            ViewData["MENSAJE"] = "Departamento modificado";
            //DESPUES DE MODIFICAR, NOS VAMOS AL IACTIONRESULT DE INDEX
            return RedirectToAction("Index");
        }
        public async Task<IActionResult> Delete(int id)
        {
            await this.repo.DeleteDepartamentoAsync(id);
            return RedirectToAction("Index");
        }
    }
}
