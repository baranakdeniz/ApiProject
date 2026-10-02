using ApiProject.WebApi.Context;
using ApiProject.WebApi.Dtos.RestaurantTableDtos;
using ApiProject.WebApi.Entities;
using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ApiProject.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RestaurantTablesController : ControllerBase
    {
        private readonly ApiContext _context; 
        private readonly IMapper _mapper;

        public RestaurantTablesController(ApiContext context, IMapper mapper)//DI Yöntemidir :)
        {
            _context = context;
            _mapper= mapper;
        }

        [HttpPost]
        public async Task<IActionResult> CreateTable(CreateRestaurantTableDto createRestaurantTableDto)
        {
            var newTable = _mapper.Map<RestaurantTable>(createRestaurantTableDto);
            newTable.Status = true; 
            await _context.RestaurantTables.AddAsync(newTable);
            await _context.SaveChangesAsync();
            return Ok("Masa Başarıyla Eklendi");
        }


        [HttpGet]
        public async Task<IActionResult> TableList()
        {
            // 1. Önce veritabanındaki tüm masaları çekiyoruz
            var tables = await _context.RestaurantTables.ToListAsync();

            // 2. Şu anki anlık tarihi ve saati alıyoruz
            var today = DateTime.Today;
            var nowTime = DateTime.Now.TimeOfDay; // Örn: 14:10:00

            // 3. Bugünün aktif (iptal edilmemiş) rezervasyonlarını çekiyoruz
            var todayReservations = await _context.Reservations
                .Where(x => x.ReservationStatus != "İptal Edildi" && x.ReservationDate.Date == today)
                .ToListAsync();

            // 4. Her bir masayı anlık saate göre kontrol ediyoruz
            foreach (var table in tables)
            {
                // Eğer admin panelden el ile (kapıdan gelen müşteri için) masayı doldurduysa ona dokunma, dolu kalsın
                if (table.Status == false) continue;

                // Bu masaya ait bugünün rezervasyonları var mı?
                var tableRes = todayReservations.Where(x => x.RestaurantTableID == table.RestaurantTableID).ToList();

                foreach (var res in tableRes)
                {
                    if (TimeSpan.TryParse(res.ReservationTime, out TimeSpan resTime))
                    {
                        // KURAL: Şu anki saat, rezervasyon saati ile bunun 2 saat sonrası arasındaysa...
                        // (Yani müşteri şu an içeride yemek yiyorsa)
                        var endTime = resTime.Add(TimeSpan.FromHours(2));

                        if (nowTime >= resTime && nowTime <= endTime)
                        {
                            // Masayı anlık olarak DOLU göster (Veritabanında kaydetmiyoruz, sadece liste ekranında dolu gösteriyoruz!)
                            table.Status = false;
                            break; // Bir tane aktif rezervasyon bulmamız o an dolu göstermek için yeterli
                        }
                    }
                }
            }

            return Ok(tables);
        }

        [HttpGet("GetTablesByCapacity/{count}/{reservationTime}")]
        public IActionResult GetTablesByCapacity(int count, string reservationTime)
        {
            // 1. Anlık olarak adminin el ile "Dolu" (Status == false) yaptığı masaları eliyoruz
            var availableTables = _context.RestaurantTables
                .Where(x => x.Status == true && x.Capacity >= count && x.Capacity <= (count + 2))
                .ToList();

            if (TimeSpan.TryParse(reservationTime, out TimeSpan targetTime))
            {
                // 🌟 DÜZELTME: Sadece BUGÜNÜN rezervasyonlarını çekiyoruz (Geçmiş günler masayı kilitlemesin!)
                var today = DateTime.Today;

                var activeReservations = _context.Reservations
                    .Where(x => x.ReservationStatus != "İptal Edildi" && x.ReservationDate.Date == today)
                    .ToList();

                var busyTableIds = new List<int>();

                foreach (var res in activeReservations)
                {
                    if (TimeSpan.TryParse(res.ReservationTime, out TimeSpan resTime))
                    {
                        // 2 saatlik oturma toleransı kontrolü
                        var startTime = resTime.Subtract(TimeSpan.FromHours(1));
                        var endTime = resTime.Add(TimeSpan.FromHours(2));

                        if (targetTime >= startTime && targetTime <= endTime)
                        {
                            busyTableIds.Add(res.RestaurantTableID);
                        }
                    }
                }

                // Çakışan masaları listeden çıkar
                availableTables = availableTables
                    .Where(x => !busyTableIds.Contains(x.RestaurantTableID))
                    .ToList();
            }

            return Ok(availableTables);
        }

        [HttpGet("ChangeTableStatus/{id}")]
        public async Task<IActionResult> ChangeTableStatus(int id)
        {
            var table = await _context.RestaurantTables.FindAsync(id);
            if (table == null)
            {
                return NotFound("Masa bulunamadı.");
            }

            // Durumu tersine çeviriyoruz (True ise False, False ise True oluyor)
            table.Status = !table.Status;

            await _context.SaveChangesAsync();
            return Ok("Masa durumu başarıyla güncellendi.");
        }

    }
}
