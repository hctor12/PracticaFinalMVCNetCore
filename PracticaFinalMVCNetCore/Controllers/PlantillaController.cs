using Microsoft.AspNetCore.Mvc;
using PracticaFinalMVCNetCore.Models;
using PracticaFinalMVCNetCore.Repositories;

namespace PracticaFinalMVCNetCore.Controllers
{
    public class PlantillaController : Controller
    {
        private RepositoryPlantilla repo;

        public PlantillaController()
        {
            this.repo = new RepositoryPlantilla();
        }

        public IActionResult Index()
        {
            List<Empleado> empleados = this.repo.GetPlantilla();
            return View(empleados);
        }

        public IActionResult Details(int id)
        {
            Empleado emp = this.repo.FindEmpleado(id);
            return View(emp);
        }
        public async Task<IActionResult> Delete(int id)
        {
            await this.repo.DeleteEmpleado(id);
            return RedirectToAction("Index");
        }

        public IActionResult Update(int id)
        {
            Empleado emp = this.repo.FindEmpleado(id);
            return View(emp);
        }

        public IActionResult Create()
        {
            return View();
        }

        public IActionResult BuscadorPlantilla()
        {
            ViewData["FUNCIONES"] = this.repo.GetFunciones();
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> Update(Empleado emp)
        {
            await this.repo.UpsertEmpleadoAsync(emp.HOSPITAL_COD, emp.SALA_COD, emp.EMPLEADO_NO, emp.APELLIDO, emp.FUNCION, emp.T, emp.SALARIO);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Create(Empleado emp)
        {
            await this.repo.UpsertEmpleadoAsync(emp.HOSPITAL_COD, emp.SALA_COD, emp.EMPLEADO_NO, emp.APELLIDO, emp.FUNCION, emp.T, emp.SALARIO);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult BuscadorPlantilla(string funcion)
        {
            ViewData["FUNCIONES"] = this.repo.GetFunciones();
            ResumenPlantilla resumen = this.repo.GetEmpleadosFuncion(funcion);
            return View(resumen);
        }
    }
}
