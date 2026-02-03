using Microsoft.AspNetCore.Mvc;
using PracticaFinalMVCNetCore.Models;
using PracticaFinalMVCNetCore.Repositories;

namespace PracticaFinalMVCNetCore.Controllers
{
    public class UsuariosTajamarController : Controller
    {
        private RepositoryUsuariosTajamar repo;

        public UsuariosTajamarController()
        {
            this.repo = new RepositoryUsuariosTajamar();
        }

        public IActionResult Index()
        {
            List<UsuarioResumen> usuarios = this.repo.GetUsuarios();
            return View(usuarios);
        }

        public async Task<IActionResult> Details(int id)
        {
            UsuarioDetalle detalle = await this.repo.GetUsuarioDetalleAsync(id);
            return View(detalle);
        }
    }
}
