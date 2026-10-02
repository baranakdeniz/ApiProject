using ApiProject.WebApi.Context;
using ApiProject.WebApi.Entities;
using ApiProjeKampi.WebApi.Dtos.ReservationDtos;
using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ApiProjeKampi.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReservationsController : ControllerBase
    {
        private readonly ApiContext _context;
        private readonly IMapper _mapper;

     

        public ReservationsController(ApiContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        [HttpGet]
        public async Task<ActionResult<List<Reservation>>> GetReservation()
        {
            return Ok(await _context.Reservations.ToListAsync());
        }
        [HttpGet("id")]
        public async Task<ActionResult<Reservation>> GetReservationById(int id)
        {
            var Reservation = await _context.Reservations.FindAsync(id);
            if (Reservation == null)
                return BadRequest("Rezervasyon bulunamadı");
            return Ok(Reservation);
        }
        [HttpGet("GetReservation")]
        public async Task<ActionResult<Reservation>> GetReservationByName(int id)
        {
            var value = await _context.Reservations.FindAsync(id);
            if (value == null)
                return BadRequest("Rezervasyon bulunamadı");
            return Ok(value);
        }

        [HttpPost]
        public async Task<ActionResult<List<Reservation>>> CreateReservation(CreateReservationDto createReservationDto)
        {
            var selectedTable = await _context.RestaurantTables.FindAsync(createReservationDto.RestaurantTableID);

            // DÜZELTME: selectedTable.Status == false kontrolünü buradan kaldırıyoruz!
            // Çünkü artık masanın Status alanı false olmasa bile saat çakışması varsa sistem zaten engelleyecek.
            if (selectedTable == null || selectedTable.Capacity < createReservationDto.CountofPeople)
            {
                return BadRequest("Seçtiğiniz masa bulunamadı veya kapasitesi yetersiz.");
            }

            var values = _mapper.Map<Reservation>(createReservationDto);
            values.ReservationStatus = "Onay Bekliyor";
            values.RestaurantTableID = selectedTable.RestaurantTableID;

            // GÜVENLİK ADIMI: Eğer UI'dan tarih boş gelirse veya patlarsa garantiye alalım
            if (values.ReservationDate == DateTime.MinValue)
            {
                values.ReservationDate = DateTime.Today;
            }

            _context.Reservations.Add(values);

            // !!! CRITICAL DÜZELTME !!!
            // selectedTable.Status = false;  <--- BU SATIRI TAMAMEN SİLDİK/KAPATTIK!
            // Artık internet rezervasyonları masanın ana durumunu (Status) bozmayacak.

            await _context.SaveChangesAsync();

            return Ok($"{selectedTable.TableName} başarıyla rezerve edildi.");
        }

        [HttpPut]
        public async Task<ActionResult<List<Reservation>>> UpdateReservation(UpdateReservationDto updateReservationDto)
        {
            var value = _mapper.Map<Reservation>(updateReservationDto);
            _context.Reservations.Update(value);
            await _context.SaveChangesAsync();
            return Ok(await _context.Reservations.ToListAsync());
        }

        [HttpDelete]
        public async Task<ActionResult<List<Reservation>>> DeleteReservation(int id)
        {
            var Reservation = await _context.Reservations.FindAsync(id);
            if (Reservation == null)
                return BadRequest("Rezervasyon bulunamadı");
            _context.Reservations.Remove(Reservation);
            await _context.SaveChangesAsync();
            return Ok(await _context.Reservations.ToListAsync());
            //veya ok(Reservation) ; de olabilir

        }

        [HttpGet("GetTotalReservationCount")]
        public IActionResult GetTotalReservationCount()
        {
            var value = _context.Reservations.Count();
            return Ok(value);
        }

        [HttpGet("GetTotalCustomerCount")]
        public IActionResult GetTotalCustomerCount()
        {
            var value = _context.Reservations.Sum(x => x.CountofPeople);
            return Ok(value);
        }

        [HttpGet("GetPendingReservations")]
        public IActionResult GetPendingReservations()
        {
            var value = _context.Reservations.Where(x => x.ReservationStatus == "Onay Bekliyor").Count();
            return Ok(value);
        }

        [HttpGet("GetApprovedReservations")]
        public IActionResult GetApprovedReservations()
        {
            var value = _context.Reservations.Where(x => x.ReservationStatus == "Onaylandı").Count();
            return Ok(value);
        }

        [HttpGet("GetReservationStats")]
        public IActionResult GetReservationStats()
        {
            
            var rawData = _context.Reservations
                .GroupBy(r => new { r.ReservationDate.Year, r.ReservationDate.Month })
                .Select(g => new
        {
            g.Key.Year,
            g.Key.Month,
            // .ToLower() ve .Contains() kullanarak daha esnek bir arama yapıyoruz
            Approved = g.Count(x => x.ReservationStatus.Trim() == "Onaylandı"),
            Pending = g.Count(x => x.ReservationStatus.Trim() == "Onay Bekliyor"),
            Canceled = g.Count(x => x.ReservationStatus.Trim() == "İptal Edildi")
        })
        .OrderBy(x => x.Year).ThenBy(x => x.Month)
        .ToList();

            // 2. Bellekte DTO'ya çevirme
            var result = rawData.Select(x => new ReservationChartDto
            {
                // SQL'deki 2025 verilerini "Tem 2025" şeklinde güzelce yazar
                Month = new DateTime(x.Year, x.Month, 1).ToString("MMM yyyy"),
                Approved = x.Approved,
                Pending = x.Pending,
                Canceled = x.Canceled
            }).ToList();

            return Ok(result);
         
        }
    }
}
