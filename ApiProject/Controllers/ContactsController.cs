using ApiProject.WebApi.Context;
using ApiProject.WebApi.Dtos.ContactDtos;
using ApiProject.WebApi.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ApiProject.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ContactsController : ControllerBase
    {
        private readonly ApiContext _context;
        public ContactsController(ApiContext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<ActionResult<List<Contact>>> GetContact()
        {
            return (await _context.Contacts.ToListAsync());

        }
        [HttpGet("GetContact")]
        public async Task<ActionResult<Contact>> GetContact(int id)
        {
            var contact = await _context.Contacts.FindAsync(id);
            if (contact == null)
                return BadRequest("İletişim bilgisi bulunamadı");
            return Ok(contact);
        }

        [HttpPost]
        public async Task<ActionResult<List<Contact>>> AddContact(CreateContactDto createContactDto )
        { //burada var contact= new Contact da yapabilirdik 
            Contact contact = new Contact();
            contact.MapLocation = createContactDto.MapLocation;
            contact.Adress = createContactDto.Adress;
            contact.Phone = createContactDto.Phone;
            contact.Email = createContactDto.Email;
            contact.OpenHours = createContactDto.OpenHours;
           
           await  _context.Contacts.AddAsync(contact);
            await _context.SaveChangesAsync();
            return Ok("İletişim bilgisi başarıyla eklendi");
        }
        [HttpPut]
        public async Task<ActionResult<List<Contact>>> UpdateContact(UpdateContactDto updateContactDto)
        {
            Contact contact = new Contact();
            contact= await _context.Contacts.FindAsync(updateContactDto.ContactId);
            if (contact == null)
                return BadRequest("İletişim bilgisi bulunamadı");
            contact.MapLocation = updateContactDto.MapLocation;
            contact.Adress = updateContactDto.Adress;
            contact.Phone = updateContactDto.Phone;
            contact.Email = updateContactDto.Email;
            contact.OpenHours = updateContactDto.OpenHours;
            await _context.SaveChangesAsync();
            return Ok("İletişim bilgisi başarıyla güncellendi");

        }
        [HttpDelete]
        public async Task<ActionResult<List<Contact>>> DeleteContact(int id)
        {
            var contact = await _context.Contacts.FindAsync(id);
            if (contact == null)
                return BadRequest("İletişim bilgisi bulunamadı");
            _context.Contacts.Remove(contact);
            await _context.SaveChangesAsync();
            return Ok("İletişim bilgisi başarıyla silindi");
        }


    }
}
