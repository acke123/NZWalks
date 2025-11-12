using Microsoft.AspNetCore.Mvc;
using NZWalks.UI.Models;
using NZWalks.UI.Models.DTO;
using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace NZWalks.UI.Controllers
{
    public class RegionsController : Controller
    {
        private readonly IHttpClientFactory httpClientFactory;

        public RegionsController(IHttpClientFactory httpClientFactory)
        {
            this.httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> Index()
        {
            List<RegionDto> response = new List<RegionDto>();
            //get all regions from web API
            try
            {
                var client = httpClientFactory.CreateClient();
                var httpResponseMsg = await client.GetAsync("https://localhost:7043/api/regions");

                httpResponseMsg.EnsureSuccessStatusCode();
                //var stringResponseBody = await httpResponseMsg.Content.ReadAsStringAsync()
                response.AddRange(await httpResponseMsg.Content.ReadFromJsonAsync<IEnumerable<RegionDto>>());

                //ViewBag.Response = stringResponseBody;
            }
            catch (Exception)
            {

                throw;
            }

            return View(response);
        }

        [HttpGet]
        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Add(AddRegionViewModel model)
        {
            var client = httpClientFactory.CreateClient();
            var httpRequestMsg = new HttpRequestMessage()
            {
                Method = HttpMethod.Post,
                RequestUri = new Uri("https://localhost:7043/api/regions"),
                Content = new StringContent(JsonSerializer.Serialize(model),Encoding.UTF8,"application/json")
            };
            var httpResponseMsg = await client.SendAsync(httpRequestMsg);
            httpResponseMsg.EnsureSuccessStatusCode();

            var response = await httpResponseMsg.Content.ReadFromJsonAsync<RegionDto>();

            if (response is not null) {
                return RedirectToAction("Index", "Regions");
            }
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Edit(Guid id)
        {
            //ViewBag.id = id;
            var client = httpClientFactory.CreateClient();
            var response = await client.GetFromJsonAsync<RegionDto>($"https://localhost:7043/api/regions/{id.ToString()}");

            if (response is not null)
            {
                return View(response);
            }
            return View(null);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(RegionDto request)
        {
            var client = httpClientFactory.CreateClient();
            var httpRequestMsg = new HttpRequestMessage()
            {
                Method = HttpMethod.Put,
                RequestUri = new Uri($"https://localhost:7043/api/regions/{request.Id}"),
                Content = new StringContent(JsonSerializer.Serialize(request), Encoding.UTF8, "application/json")
            };
            var httpResponseMsg = await client.SendAsync(httpRequestMsg);
            httpResponseMsg.EnsureSuccessStatusCode();

            var response = await httpResponseMsg.Content.ReadFromJsonAsync<RegionDto>();

            if (response is not null)
            {
                return RedirectToAction("Index", "Regions");
            }
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Delete(Guid id)
        {
            try
            {
                var client = httpClientFactory.CreateClient();
                var httpResponseMsg = await client.DeleteAsync($"https://localhost:7043/api/regions/{id}");

                httpResponseMsg.EnsureSuccessStatusCode();

                return RedirectToAction("Index", "Regions");
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}