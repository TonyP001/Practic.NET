using CapaNegocio3;
using Capaentidad3;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApplication3.Controllers
{
    public class TipoMedicamentoCController : Controller
    {
        // GET: TipoMedicamentoCController
        public ActionResult Index()
        {
            return View();
        }

        // GET: TipoMedicamentoCController/Details/5
        public ActionResult Inicio()
        {
            return View();
        }

        // GET: TipoMedicamentoCController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: TipoMedicamentoCController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: TipoMedicamentoCController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: TipoMedicamentoCController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: TipoMedicamentoCController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: TipoMedicamentoCController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
        [HttpGet]
        public JsonResult ListarMedicina()
        {
            TipoMedicamentoN Busines = new TipoMedicamentoN();
            var lista = Busines.listarMedicina();
            return Json(lista);
        }


    }
}
