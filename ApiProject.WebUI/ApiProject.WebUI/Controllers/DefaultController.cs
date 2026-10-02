using ApiProjeKampi.WebUI.Dtos.ReservationDtos;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace ApiProjeKampi.WebUI.Controllers
{
    public class DefaultController : Controller
    { private readonly IHttpClientFactory _httpClientFactory;
        public DefaultController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;

        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Index(CreateReservationDto createReservationDto)
        {
            createReservationDto.ReservationStatus = "Onay Bekliyor";
            var client = _httpClientFactory.CreateClient();
            var jsonData = JsonConvert.SerializeObject(createReservationDto);
            StringContent stringContent = new StringContent(jsonData, System.Text.Encoding.UTF8, "application/json");

            var responseMessage = await client.PostAsync("https://localhost:7021/api/Reservations", stringContent);

            if (responseMessage.IsSuccessStatusCode)
            {
                TempData["ReservationSuccess"] = "Rezervasyon Talebiniz başarıyla alınmıştır.";
                return RedirectToAction("Index");
            }
            else
            {
                // API'den hata gelirse burası çalışır
                TempData["ReservationError"] = "Bir hata oluştu, lütfen bilgilerinizi kontrol edip tekrar deneyin.";
                return RedirectToAction("Index");
            }
        }
    }
}
