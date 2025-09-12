using Microsoft.AspNetCore.Mvc;

namespace Prog2_Act02.Controllers
{
    public interface IGenericApiController <T> where T : class
    {
        IActionResult GetAll();
        IActionResult GetById(int id);
        IActionResult Update(T entity);
        IActionResult Create(T entity);
        IActionResult Delete(int id);
    }
}
