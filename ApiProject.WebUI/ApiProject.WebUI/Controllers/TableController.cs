using ApiProjeKampi.WebUI.Dtos.TableDtos;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace ApiProjeKampi.WebUI.Controllers
{
    public class TableController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        public TableController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> Index()
        {
            var client = _httpClientFactory.CreateClient();
         
            var responseMessage = await client.GetAsync("https://localhost:7021/api/RestaurantTables");

            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<ResultTableDto>>(jsonData);

                // Eğer values null ise boş bir liste gönderiyim ki View patlamasın
                return View(values ?? new List<ResultTableDto>());
            }

            // API'den hata gelirse de boş liste gönderiyoruz
            return View(new List<ResultTableDto>());
        }

        public async Task<IActionResult> ChangeStatus(int id)
        {
            var client = _httpClientFactory.CreateClient();
            // API portunu kontrol et (7021)
            var responseMessage = await client.GetAsync($"https://localhost:7021/api/RestaurantTables/ChangeTableStatus/{id}");

            if (responseMessage.IsSuccessStatusCode)
            {
                return RedirectToAction("Index"); 
            }

            return RedirectToAction("Index");
        }
    }
}
