using ApiProject.WebApi.Context;
using ApiProject.WebApi.Dtos.ProductDtos;
using ApiProject.WebApi.Entities;
using AutoMapper;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ApiProject.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IValidator<Product> _productValidator;
        private readonly ApiContext _context;
        private readonly IMapper _mapper;
        public ProductsController(IValidator<Product> productValidator, ApiContext context,IMapper mapper)
        {
            _productValidator = productValidator;
            _context = context;
            _mapper = mapper;
        }
        [HttpGet]
        public IActionResult ProductList()
        {
            var values = _context.Products.ToList();
            return Ok(values);
        }
        [HttpPost]
        public IActionResult CreateProduct(Product product)//dtolarla yapmak en güvenliklisidir!!!!
        {
            var validationResult = _productValidator.Validate(product);
            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors.Select(x => x.ErrorMessage));

            }

            return Ok(new { message = "Ürün başarıyla eklendi", data = product });
        }
        [HttpDelete]
        public IActionResult DeleteProduct(int id)
        {
            var values = _context.Products.Find(id);
            if (values == null)
            {
                return NotFound("Ürün bulunamadı");
            }
            _context.Products.Remove(values);
            _context.SaveChanges();
            return Ok("Ürün silindi");


        }
        [HttpGet("GetProduct")]
        public IActionResult GetProduct(int id)
        {
            var values = _context.Products.Find(id);
            if (values == null)
            {
                return NotFound("Ürün bulunamadı");
            }
            return Ok(values);
        }
        [HttpPut]
        public IActionResult UpdateProduct(Product product)
        {
            var validationResult = _productValidator.Validate(product);
            if (!validationResult.IsValid) {
                return BadRequest(validationResult.Errors.Select(x => x.ErrorMessage));
            }

            _context.Products.Update(product);
            _context.SaveChanges();
            return Ok("Ürün başarıyla güncellendi");


        }
        [HttpPost("CreateProductWithCategory")]
        public IActionResult CreateProductWithCategory(CreateProductDto createProductDto)
        {
            var values = _mapper.Map<Product>(createProductDto);
            _context.Products.Add(values);
            _context.SaveChanges();
            return Ok("İşlem Başarılı");

        }
        [HttpGet("ProductListWithCategory")]
        public IActionResult ProductListWithCategory()
        {
            var values = _context.Products.Include(x=>x.Category).ToList();
            return Ok(_mapper.Map<List<ResultProductWithCategoryDto>>(values));
 
        }
    }
}
