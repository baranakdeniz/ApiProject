using ApiProject.WebApi.Context;
using ApiProject.WebApi.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiProject.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChefsController : ControllerBase
    {
        private readonly ApiContext _context;
        public ChefsController(ApiContext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<ActionResult<List<Chef>>> GetChef()
        {
          var chefs = _context.Chefs.ToList();
            return Ok(chefs);
        }
        [HttpPost]
        public async Task<ActionResult<List<Chef>>> AddChef(Chef chef)
        {
            _context.Chefs.Add(chef);
            await _context.SaveChangesAsync();
            return Ok("Şef başarıyla eklendi");
        }
        [HttpDelete]
        public async Task<ActionResult<List<Chef>>> DeleteChef(int id)
        {
            var chef = await _context.Chefs.FindAsync(id);
            if (chef == null)
                return BadRequest("Şef bulunamadı");
            _context.Chefs.Remove(chef);
            await _context.SaveChangesAsync();
            return Ok("Şef başarıyla silindi");
        }
        [HttpGet("GetChef")]
        public async Task<ActionResult<Chef>> GetChefById(int id)
        {
            var chef = await _context.Chefs.FindAsync(id);
            if (chef == null)
                return BadRequest("Şef bulunamadı");
            return Ok(chef);
        }
        [HttpPut]
        public async Task<ActionResult<List<Chef>>> UpdateChef(Chef request)
        {
            var chef = await _context.Chefs.FindAsync(request.ChefId);
            if (chef == null)
                return BadRequest("Şef bulunamadı");

            chef.NameSurname = request.NameSurname;
            chef.Title = request.Title;
            chef.Description = request.Description;
            chef.ImageUrl = request.ImageUrl;
            //bunları yapmak yerine daha farklı yöntem var hep böyle güncellemek zor olacak _context.Chefs.Update(request); yaparak da olabilirdi
            await _context.SaveChangesAsync();
            return Ok("Şef başarıyla güncellendi");
        }
    }
}
