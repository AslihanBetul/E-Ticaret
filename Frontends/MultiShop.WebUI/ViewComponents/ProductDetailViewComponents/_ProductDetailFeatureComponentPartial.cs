using Microsoft.AspNetCore.Mvc;
using MultiShop.DtoLayer.CatalogDtos.ProductDtos;
using MultiShop.DtoLayer.CatalogDtos.ProductImageDtos;
using Newtonsoft.Json;

namespace MultiShop.WebUI.ViewComponents.ProductDetailViewComponents
{


    public class _ProductDetailFeatureComponentPartial:ViewComponent
    {

        private readonly IHttpClientFactory _httpClientFactory;

        public _ProductDetailFeatureComponentPartial(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }
        public async Task<IViewComponentResult> InvokeAsync(string id)
        {
            if (string.IsNullOrEmpty(id))
                return View(new UpdateProductDto());

            var client = _httpClientFactory.CreateClient();
            var responseMessage =
                await client.GetAsync($"https://localhost:7070/api/Products/{id}");

            if (!responseMessage.IsSuccessStatusCode)
                return View(new UpdateProductDto());

            var jsonData = await responseMessage.Content.ReadAsStringAsync();
            var values = JsonConvert.DeserializeObject<UpdateProductDto>(jsonData);

            return View(values ?? new UpdateProductDto());
        }


    }
}
