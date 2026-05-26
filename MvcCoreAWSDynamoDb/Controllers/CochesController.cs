using Microsoft.AspNetCore.Mvc;
using MvcCoreAWSDynamoDb.Models;
using MvcCoreAWSDynamoDb.Services;

namespace MvcCoreAWSDynamoDb.Controllers
{
    public class CochesController : Controller
    {
        private ServiceDynamoDB service;

        public CochesController(ServiceDynamoDB service)
        {
            this.service = service;
        }

        public async Task<IActionResult> Index()
        {
            var coches = await service.GetCochesAsync();
            return View(coches);
        }
        [HttpPost]
        public async Task<IActionResult> Index(string marca)
        {
            var coches = await service.GetCochesMarcaAsync(marca);
            return View(coches);
        }
        public async Task<IActionResult> Details(int id)
        {
            var coche = await service.GetCocheAsync(id);
            return View(coche);
        }
        public async Task<IActionResult> Delete(int id)
        {
            await service.DeleteCocheAsync(id);
            return RedirectToAction("Index");
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(Coche coche,string motor,string tipo,int caballos,int potencia)   
        {
            if (motor != null)
            {
                coche.Motor = new Motor
                {
                    Tipo = tipo,
                    Caballos = caballos,
                    Potencia = potencia
                };
            }

            await service.CreateCocheAsync(coche);
            return RedirectToAction("Index");
        }



    }
}
