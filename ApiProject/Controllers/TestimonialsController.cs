using ApiProject.WebApi.Context;
using ApiProject.WebApi.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ApiProject.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestimonialsController : ControllerBase
    {
        private readonly ApiContext _context;//Dependency Injection önlemesi yapmak için idealdir

        //private static List<Service> Testimonials = new List<Service>
        //{
        //    new Service{ServiceId=1, ServiceName="kategori1"},
        //    new Service{ServiceId=2 , ServiceName="kategori2"}
        //};

        public TestimonialsController(ApiContext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<ActionResult<List<Testimonial>>> GetService()
        {
            return Ok(await _context.Testimonials.ToListAsync());
        }
        [HttpGet("id")]
        public async Task<ActionResult<Testimonial>> GetServiceById(int id)
        {
            var testimonial = await _context.Testimonials.FindAsync(id);
            if (testimonial == null)
                return BadRequest("testimonial bulunamadı");
            return Ok(testimonial);
        }


        [HttpPost]
        public async Task<ActionResult<List<Testimonial>>> AddService(Testimonial testimonial)
        {
            _context.Testimonials.Add(testimonial);
            await _context.SaveChangesAsync();
            //return Ok(_context.Testimonials.ToList());
            return Ok("Başarılı şekilde eklendi");
            //Severity	Code	Description	Project	Path	File	Line	Source	Suppression State	Details
            // Error(active)  CS0234 The type or namespace name 'ServiceListDto' does not exist in the namespace 'ApiProjeKampi.WebUI.Dtos.ServiceDtos' (are you missing an assembly reference?)	ApiProjeKampi.WebUI C:\Users\Muhammed Baran\source\repos\ApiProject.WebUI\ApiProject.WebUI\obj\Debug\net6.0\Microsoft.CodeAnalysis.Razor.Compiler\Microsoft.NET.Sdk.Razor.SourceGenerators.RazorSourceGenerator C:\Users\Muhammed Baran\source\repos\ApiProject.WebUI\ApiProject.WebUI\obj\Debug\net6.0\Microsoft.CodeAnalysis.Razor.Compiler\Microsoft.NET.Sdk.Razor.SourceGenerators.RazorSourceGenerator\Views_Shared_Components__ServiceDefaultComponentPartial_Default_cshtml.g.cs	123	Build

        }
        [HttpPut]
        public async Task<ActionResult<List<Testimonial>>> UpdateService(Testimonial request)
        {
       _context.Testimonials.Update(request);
            await _context.SaveChangesAsync();
            return Ok("Hizmet Başarılı");

        }

        [HttpDelete]
        public async Task<ActionResult<List<Testimonial>>> DeleteService(int id)
        {
            var testimonial = await _context.Testimonials.FindAsync(id);
            if (testimonial == null)
                return BadRequest("Testimonial bulunamadı");
            _context.Testimonials.Remove(testimonial);
            await _context.SaveChangesAsync();
            return Ok(await _context.Testimonials.ToListAsync());
            //veya ok(Service) ; de olabilir

        }
    }
}
