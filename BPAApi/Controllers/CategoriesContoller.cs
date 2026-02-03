using BPAApi.Repositories;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RouteAttribute = Microsoft.AspNetCore.Mvc.RouteAttribute;


namespace BPAApi.Controllers
{
    [ApiController]
    //  http://localhost:5035/api/Categories

    [Route("api/[controller]")]
    public class CategoriesController : ControllerBase
    {
        // get post delete update(put/patch) 

        public readonly IRepository _repository;

        public CategoriesController(IRepository repository)
        {
            _repository=repository;
        }


        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var categories = await _repository.GetAll(orderExpression:c=>c.Name,isDescending:true).ToListAsync();
        
            return StatusCode(StatusCodes.Status200OK, categories);
        }
        

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            if(id==null || id < 1)
            {
                return BadRequest();
            }

            var category = await _repository.GetById(id);
            if (category == null)
            {
                return NotFound();
            } 

            return StatusCode(StatusCodes.Status200OK, category);
        }   

        [HttpPost]
        public async Task<IActionResult> Create([FromForm] CreateCategoryDTO createCategoryDTO)
        {

            Category category= new Category
            {
                Name=createCategoryDTO.Name,
            };
          await  _repository.AddSync(category);
          await  _repository.SaveChangeAsync();
 
            return StatusCode(StatusCodes.Status201Created, category);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
             if(id==null || id < 1)
            {
                return BadRequest();
            }

            var category =await _repository.GetById(id);
            if (category == null)
            {
                return NotFound();
            } 

            _repository.Delete(category);   
            await _repository.SaveChangeAsync();
            return NoContent();
        }
         
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id,string name)
        {
              if(id==null || id < 1)
            {
                return BadRequest();
            }

            var category = await _repository.GetById(id);
            if (category == null)
            {
                return NotFound();
            }

            category.Name = name;

            await _repository.SaveChangeAsync();
            return NoContent();
        }

    }
}




// Controller => request, response, DTO və return DTO
// IService => DTO validation,entity creating, entity to DTO
// IRepository=> DB access



// IEnumarable
// IQueryable
// ICollection
// IList