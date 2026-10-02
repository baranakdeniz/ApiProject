using ApiProject.WebApi.Context;
using ApiProject.WebApi.Dtos.FeatureDtos;
using ApiProject.WebApi.Entities;
using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace ApiProject.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FeaturesController : ControllerBase
    {
        private readonly IMapper _mapper;
        private readonly ApiContext _context;
        public FeaturesController(IMapper mapper, ApiContext context)
        {
            _mapper = mapper;
            _context = context;
        }

        [HttpGet]
        public IActionResult FeatureList()
        {
            var values = _context.Features.ToList();
            return Ok(_mapper.Map<List<ResultFeatureDto>>(values));

        }


        [HttpPost]
        public async Task<IActionResult> CreateFeature(CreateFeatureDto createFeatureDto)
        {
            // 1. Gelen veriyi kontrol et (Boş geliyorsa boşuna işlem yapma)
            if (createFeatureDto == null) return BadRequest("Veri boş gelemez");

            // 2. Mapping: DTO'dan Entity'ye çevir
            var value = _mapper.Map<Feature>(createFeatureDto);

            // 3. Veritabanına ekle
            _context.Features.Add(value);

            // 4. ASENKRON KAYDET (Çok önemli!)
            await _context.SaveChangesAsync();

            return Ok("İşlem Başarılı");
        }
        [HttpPut]
        public IActionResult UpdateFeature(UpdateFeatureDto updateFeatureDto)
        {
            var value = _context.Features.Find(updateFeatureDto.FeatureId);
            if (value == null)
            {
                return NotFound("Feature bulunamadı");
            }
            _mapper.Map(updateFeatureDto, value);
            _context.SaveChanges();
            return Ok("İşlem Başarılı");//bu yöntem daha kullanışlı ve güvenli

            //var value=_mapper.Map<Feature>(updateFeatureDto);
            //_context.Features.Update(value);
            //_context.SaveChanges();
            //return Ok("İşlem Başarılı");

        }
        [HttpDelete]
        public IActionResult DeleteFeature(int id)
        {
            var value = _context.Features.Find(id);
            if (value == null)
            {
                return NotFound("Feature bulunamadı");
            }
            _context.Features.Remove(value);
            _context.SaveChanges();
            return Ok("İşlem Başarılı");
        }
        [HttpGet("GetFeatures")]
        public IActionResult GetFeature(int id)
        {
            var value = _context.Features.Find(id);
            if (value == null)
            {
                return NotFound("Feature bulunamadı");
            }
            return Ok(_mapper.Map<GetByIdFeatureDto>(value));
        }

    }
}