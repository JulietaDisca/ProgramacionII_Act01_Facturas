using Microsoft.AspNetCore.Mvc;
using Prog2_Act01.Domain;
using Prog2_Act01.Services;

namespace Prog2_Act02.Controllers
{
    [ApiController] //1.9 Indica que es un controlador de API
    [Route("api/[controller]")] //1.9 Define la ruta donde va  a estar el controlador
    public class FacturaController : ControllerBase, IGenericApiController<Factura>
    {
        private readonly IFacturaService _service;  //1.10 Para acceder a los metodos que tenga la interfaz
        //Usas las interfaces para no estar ligado a las clases concretas
        public FacturaController(IFacturaService service)  //1.11 Inyeccion de dependencias
        {
            _service = service;
        }

        [HttpGet] //1.12 Indica que es un metodo GET, Get porque traes datos
        public IActionResult GetAll()  //1.12 Implementacion de los metodos de la interfaz
        {
            try
            {
                return Ok(_service.GetAllFacturas()); //1.13 devuelves ok porque todo ha ido bien, y llamas al metodo del servicio
            }
            catch (Exception ex)
            {
                // manejar la excepción (por ejemplo, registrar el error)
                return StatusCode(500);
            }
        }

        [HttpPost] //1.14 Indica que es un metodo POST, Post porque envias datos
        public IActionResult Create(Factura entity)
        {
            return Ok(_service.SaveFactura(entity));
        }

        [HttpDelete] //1.15 Indica que es un metodo DELETE, Delete porque borras datos
        public IActionResult Delete(int id)
        {
            throw new NotImplementedException();
        }

        [HttpGet("{id}")] //1.16 Indica que es un metodo GET, Get porque traes datos, y que recibe un parametro id
        public IActionResult GetById(int id)
        {
            throw new NotImplementedException();
        }

        [HttpPut] //1.17 Indica que es un metodo PUT, Put porque actualizas datos
        public IActionResult Update(Factura entity)
        {
            throw new NotImplementedException();
        }
    }
}
