using ApiProject.WebApi.Context;
using ApiProject.WebApi.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ApiProject.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class YummyEventsController : ControllerBase
    {
        private readonly ApiContext _context;

   

        public YummyEventsController(ApiContext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<ActionResult<List<YummyEvent>>> GetYummyEvents()
        {
            return Ok(await _context.YummyEvents.ToListAsync());
        }
        [HttpGet("id")]
        public async Task<ActionResult<YummyEvent>> GetYummyEventssById(int id)
        {
            var yummyEvents = await _context.YummyEvents.FindAsync(id);
            if (yummyEvents == null)
                return BadRequest("Etkinlik bulunamadı");
            return Ok(yummyEvents);
        }


        [HttpPost]
        public async Task<ActionResult<List<YummyEvent>>> AddYummyEvents(YummyEvent yummyEvents)
        {
            _context.YummyEvents.Add(yummyEvents);
            await _context.SaveChangesAsync();
            //return Ok(_context.YummyEvents.ToList());
            return Ok("Başarılı şekilde eklendi");
            //Severity	Code	Description	Project	Path	File	Line	Source	Suppression State	Details
            // Error(active)  CS0234 The type or namespace name 'YummyEventsListDto' does not exist in the namespace 'ApiProjeKampi.WebUI.Dtos.YummyEventsDtos' (are you missing an assembly reference?)	ApiProjeKampi.WebUI C:\Users\Muhammed Baran\source\repos\ApiProject.WebUI\ApiProject.WebUI\obj\Debug\net6.0\Microsoft.CodeAnalysis.Razor.Compiler\Microsoft.NET.Sdk.Razor.SourceGenerators.RazorSourceGenerator C:\Users\Muhammed Baran\source\repos\ApiProject.WebUI\ApiProject.WebUI\obj\Debug\net6.0\Microsoft.CodeAnalysis.Razor.Compiler\Microsoft.NET.Sdk.Razor.SourceGenerators.RazorSourceGenerator\Views_Shared_Components__YummyEventsDefaultComponentPartial_Default_cshtml.g.cs	123	Build

        }
        [HttpPut]
        public async Task<ActionResult<List<YummyEvent>>> UpdateYummyEvents(YummyEvent request)
        {
            var yummyEvent = await _context.YummyEvents.FindAsync(request.YummyEventId);
            if (yummyEvent == null)
                return BadRequest("Etkinlik bulunamadı");
            yummyEvent.Title = request.Title;
            yummyEvent.Description = request.Description;
            yummyEvent.ImageUrl = request.ImageUrl;
            yummyEvent.Status = request.Status;
            yummyEvent.Price = request.Price;
          
            await _context.SaveChangesAsync();
            return Ok(await _context.YummyEvents.ToListAsync());

        }

        [HttpDelete]
        public async Task<ActionResult<List<YummyEvent>>> DeleteYummyEvents(int id)
        {
            var yummyEvent = await _context.YummyEvents.FindAsync(id);
            if (yummyEvent == null)
                return BadRequest("Etkinlik bulunamadı");
            _context.YummyEvents.Remove(yummyEvent);
            await _context.SaveChangesAsync();
            return Ok(await _context.YummyEvents.ToListAsync());
            //veya ok(YummyEvents) ; de olabilir

        }
    }
}
