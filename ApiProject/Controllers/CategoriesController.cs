using ApiProject.WebApi.Context;
using ApiProject.WebApi.Entities;
using ApiProjeKampi.WebUI.Dtos.CategoryDtos;
using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ApiProject.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly ApiContext _context;//Dependency Injection önlemesi yapmak için idealdir
        private readonly IMapper _mapper;

        //private static List<Category> categories = new List<Category>
        //{
        //    new Category{CategoryId=1, CategoryName="kategori1"},
        //    new Category{CategoryId=2 , CategoryName="kategori2"}
        //};

        public CategoriesController(ApiContext context , IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        [HttpGet]
        public async Task<ActionResult<List<Category>>> GetCategory()
         {
            return Ok( await _context.Categories.ToListAsync());
        }
        [HttpGet("id")]
       public async Task<ActionResult<Category>> GetCategoryById(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null)
                return BadRequest("Kategori bulunamadı");
            return Ok(category);
        }
        [HttpGet("GetCategory")]
        public async Task<ActionResult<Category>> GetCategoryByName(int id)
        {
            var value = await _context.Categories.FindAsync(id);
            if (value == null)
                return BadRequest("Kategori bulunamadı");
            return Ok(value);
        }

        [HttpPost]
        public async Task<ActionResult<List<Category>>> CreateCategory(CreateCategoryDto createCategoryDto)
        {//burada UIdan aldığım dtoyu kullanabilir miyim ?
       var values= _mapper.Map<Category>(createCategoryDto);
            _context.Categories.Add(values);
            await _context.SaveChangesAsync();
            //return Ok(_context.Categories.ToList());
            return Ok("Başarılı şekilde eklendi");

        }
        [HttpPut]
        public async Task<ActionResult<List<Category>>> UpdateCategory (UpdateCategoryDto updateCategoryDto)
        {
 var value = _mapper.Map<Category>(updateCategoryDto);
            _context.Categories.Update(value);
            await _context.SaveChangesAsync();
            return Ok(await _context.Categories.ToListAsync());
        }

        [HttpDelete]
        public async Task<ActionResult<List<Category>>> DeleteCategory( int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if(category == null)
                return BadRequest("Kategori bulunamadı");
            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();
            return Ok(await _context.Categories.ToListAsync());
            //veya ok(category) ; de olabilir

        }
    }
}
