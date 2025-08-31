using Microsoft.AspNetCore.Mvc.RazorPages;
using Perusahaan.Web.Models;
using System.Text.Json;

namespace Perusahaan.Web.Pages
{
    public class IndexModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public List<PegawaiDetail> PegawaiList { get; set; } = new();

        public IndexModel(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task OnGetAsync()
        {
            var client = _httpClientFactory.CreateClient();

            var apiUrl = "https://localhost:7101/api/pegawai";

            try
            {
                var response = await client.GetAsync(apiUrl);

                if (response.IsSuccessStatusCode)
                {
                    var responseStream = await response.Content.ReadAsStreamAsync();
                    var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                    PegawaiList = await JsonSerializer.DeserializeAsync<List<PegawaiDetail>>(responseStream, options) ?? new();
                }
            }
            catch (Exception ex)
            {
                
            }
        }
    }
}