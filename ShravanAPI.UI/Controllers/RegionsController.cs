using Microsoft.AspNetCore.Mvc;
using ShravanAPI.UI.Models;
using ShravanAPI.UI.Models.DTO;
using System.Net;
using System.Text;
using System.Text.Json;

namespace ShravanAPI.UI.Controllers
{
    public class RegionsController : Controller
    {
        private readonly IHttpClientFactory httpClientFactory;

        public RegionsController(IHttpClientFactory httpClientFactory)
        {
            this.httpClientFactory = httpClientFactory;
        }

        private bool IsWriter()
        {
            var roles = HttpContext.Session.GetString("UserRoles") ?? "";
            return roles.Split(',').Contains("Writer");
        }

        [HttpGet]
        public async Task <IActionResult> Index()
        {
            List<RegionDto> response = new List <RegionDto>();
            try 
            {
                var client = httpClientFactory.CreateClient("NZWalksApi");

                var httpResponseMessage = await client.GetAsync("api/regions");

                if (httpResponseMessage.StatusCode == HttpStatusCode.Unauthorized)
                {
                    TempData["Error"] = "Please login to view Regions.";
                    return RedirectToAction("Login", "Auth");
                }


                httpResponseMessage.EnsureSuccessStatusCode();

                var regions = await httpResponseMessage.Content.ReadFromJsonAsync<IEnumerable<RegionDto>>();

                if (regions is not null)
                {
                    response.AddRange(regions);
                }


            }

            catch (Exception)
            {

                ViewBag.Error = "Unable to load regions from the API.";

            }

            return View(response);

        }


        [HttpGet]

        public IActionResult Add()
        {
            if (!IsWriter())
            {
                TempData["Error"] = "Access denied. Writer role is required to add regions.";
                return RedirectToAction("Index", "Regions");
            }

            return View();
        }


        [HttpPost]
        public async Task<IActionResult> Add(AddRegionViewModel model)
        {
            var client = httpClientFactory.CreateClient("NZWalksApi");

            var httpRequestMessage = new HttpRequestMessage()
            {
                Method = HttpMethod.Post,
                RequestUri = new Uri("api/regions", UriKind.Relative),
                Content = new StringContent(JsonSerializer.Serialize(model), Encoding.UTF8, "application/json")
            };

            var httpResponseMessage = await client.SendAsync(httpRequestMessage);

            if (httpResponseMessage.StatusCode == HttpStatusCode.Unauthorized || httpResponseMessage.StatusCode == HttpStatusCode.Forbidden)
            {
                ViewBag.Error = "You are not authorized to add regions. Please login with a Writer account.";
                return View(model);
            }

            httpResponseMessage.EnsureSuccessStatusCode();

            var respose = await httpResponseMessage.Content.ReadFromJsonAsync<RegionDto>();

            if (respose is not null)
            {
                return RedirectToAction("Index", "Regions");
            }

            return View(model);


        }

        [HttpGet]
        public async Task<IActionResult> Edit(Guid id)
        {

            if (!IsWriter())
            {
                TempData["Error"] = "Access denied. Writer role is required to edit regions.";
                return RedirectToAction("Index", "Regions");
            }

            var client = httpClientFactory.CreateClient("NZWalksApi");

            var httpResponseMessage = await client.GetAsync($"api/regions/{id}");

            if (httpResponseMessage.StatusCode == HttpStatusCode.Unauthorized)
            {
                return RedirectToAction("Login", "Auth");
            }


            if (httpResponseMessage.IsSuccessStatusCode)
            {
                var response = await httpResponseMessage.Content.ReadFromJsonAsync<RegionDto>();
                if (response is not null)
                {
                    return View(response);
                }
            }


            return View(null);
        }



        [HttpPost]
        public async Task<IActionResult> Edit(RegionDto request)
        {
            var client = httpClientFactory.CreateClient("NZWalksApi");

            var httpRequestMessage = new HttpRequestMessage()
            {
                Method = HttpMethod.Put,
                RequestUri = new Uri($"api/regions/{request.Id}", UriKind.Relative),
                Content = new StringContent(JsonSerializer.Serialize(request), Encoding.UTF8, "application/json")
            };

            var httpResponseMessage = await client.SendAsync(httpRequestMessage);

            if (httpResponseMessage.StatusCode == HttpStatusCode.Unauthorized || httpResponseMessage.StatusCode == HttpStatusCode.Forbidden)
            {
                ViewBag.Error = "You are not authorized to edit regions. Writer role is required.";
                return View(request);
            }

            
            httpResponseMessage.EnsureSuccessStatusCode();

            var respose = await httpResponseMessage.Content.ReadFromJsonAsync<RegionDto>();

            if (respose is not null)
            {
                return RedirectToAction("Index", "Regions");
            }

            return View(request);
        }
        [HttpPost]
        public async Task<IActionResult> Delete(RegionDto request)
        {
            try
            {
                var client = httpClientFactory.CreateClient("NZWalksApi");

                var httpResponseMessage = await client.DeleteAsync($"api/regions/{request.Id}");

                if (httpResponseMessage.StatusCode == HttpStatusCode.Unauthorized || httpResponseMessage.StatusCode == HttpStatusCode.Forbidden)
                {
                    TempData["Error"] = "You are not authorized to delete regions. Writer role is required.";
                    return RedirectToAction("Index", "Regions");
                }

                httpResponseMessage.EnsureSuccessStatusCode();

                return RedirectToAction("Index", "Regions");
            }
            catch (Exception)
            {
                // Log if needed
            }

            return View("Edit", request);
        }
    }
}
