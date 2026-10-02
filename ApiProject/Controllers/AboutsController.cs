using ApiProject.WebApi.Context;
using ApiProject.WebApi.Entities;
using ApiProjeKampi.WebApi.Dtos.AboutDtos;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ApiProject.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AboutsController : ControllerBase
    {
        private readonly ApiContext _context;//Dependency Injection uygulaması yapmak için idealdir
        private readonly IMapper _mapper;

        //private static List<About> Abouts = new List<About>
        //{
        //    new About{AboutId=1, AboutName="kategori1"},
        //    new About{AboutId=2 , AboutName="kategori2"}
        //};

        public AboutsController(ApiContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        [HttpGet]
        public async Task<ActionResult<List<About>>> GetAbout()
        {
            return Ok(await _context.Abouts.ToListAsync());
        }
        [HttpGet("id")]
        public async Task<ActionResult<About>> GetAboutById(int id)
        {
            var About = await _context.Abouts.FindAsync(id);
            if (About == null)
                return BadRequest("Kategori bulunamadı");
            return Ok(About);
        }
        [HttpGet("GetAbout")]
        public async Task<ActionResult<About>> GetAboutByName(int id)
        {
            var value = await _context.Abouts.FindAsync(id);
            if (value == null)
                return BadRequest("Kategori bulunamadı");
            return Ok(value);
        }

        [HttpPost]
        public async Task<ActionResult<List<About>>> CreateAbout(CreateAboutDto createAboutDto)
        {//burada UIdan aldığım dtoyu kullanabilir miyim ?
            var values = _mapper.Map<About>(createAboutDto);
            _context.Abouts.Add(values);
            await _context.SaveChangesAsync();
            //return Ok(_context.Abouts.ToList());
            return Ok("Başarılı şekilde eklendi");

        }
        [HttpPut]
        public async Task<ActionResult<List<About>>> UpdateAbout(UpdateAboutDto updateAboutDto)
        {
            var value = _mapper.Map<About>(updateAboutDto);
            _context.Abouts.Update(value);
            await _context.SaveChangesAsync();
            return Ok(await _context.Abouts.ToListAsync());
        }

        [HttpDelete]
        public async Task<ActionResult<List<About>>> DeleteAbout(int id)
        {
            var About = await _context.Abouts.FindAsync(id);
            if (About == null)
                return BadRequest("Kategori bulunamadı");
            _context.Abouts.Remove(About);
            await _context.SaveChangesAsync();
            return Ok(await _context.Abouts.ToListAsync());
            //veya ok(About) ; de olabilir

        }
    }
}
