using AltimetrikWebApi.BusinessLogic;
using AltimetrikWebApi.Data;
using Microsoft.AspNetCore.Mvc;

namespace AltimetrikWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PeopleController : ControllerBase
    {
        private readonly IRepository<Person> _repository;

        public PeopleController(IRepository<Person> repository)
        {
            _repository = repository;
        }

        [HttpGet]
        [Route("/api/getall")]
        public IActionResult GetAll()
        {
            return Ok(_repository.GetAll());
        }

        [HttpGet]
        [Route("/api/getbyid/{id}")]
        public IActionResult GetById(int id)
        {
            try
            {
                return Ok(_repository.Get(id));
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpPost]
        [Route("/api/add")]
        public IActionResult Add(Person person)
        {
            person.Id = _repository.Add(person);
            return Created($"https://localhost:7205/api/getbyid/{person.Id}", person);
        }
    }
}
