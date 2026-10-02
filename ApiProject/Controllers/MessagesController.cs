using ApiProject.WebApi.Context;
using ApiProject.WebApi.Dtos.MessageDtos;
using ApiProject.WebApi.Entities;
using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiProject.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MessagesController : ControllerBase
    {
        private readonly ApiContext _context;
        private readonly IMapper _mapper;
        public MessagesController(ApiContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        [HttpGet]
        public IActionResult GetMessage()
        {
            var values = _context.Messages.ToList();
            return Ok(_mapper.Map<List<ResultMessageDto>>(values));

        }
        [HttpPost]
        public IActionResult CreateMessage(CreateMessageDto createMessageDto)
        {
            var values = _mapper.Map<Message>(createMessageDto);
            _context.Messages.Add(values);
            _context.SaveChanges();
            return Ok("Mesajınız başarıyla iletildi");
        }
        [HttpPut]
        public IActionResult UpdateMessage(UpdateMessageDto updateMessageDto)
        {
            var values = _context.Messages.Find(updateMessageDto.MessageId);
            _mapper.Map(updateMessageDto, values);
            _context.SaveChanges();
            return Ok("Mesaj durumu güncellendi");

        }
        [HttpDelete]
        public IActionResult DeleteMessage(int id)
        {
            var values = _context.Messages.Find(id);
            if (values == null)
            {
                return NotFound("Mesaj bulunamadı");
            }
            _context.Messages.Remove(values);
            _context.SaveChanges();
            return Ok("Mesaj silindi");
        }

        [HttpGet("GetMessage")]
        public IActionResult GetMessage(int id)
        {
            var value = _context.Messages.Find(id);
            return Ok(_mapper.Map<GetByIdMessageDto>(value));
        }

        [HttpGet("MessageListIsReadFalse")]
        public IActionResult MessageListIsReadFalse()
        {
            var values=_context.Messages.Where(x => x.IsRead == false).ToList();
            return Ok(values);
        }
    }
}