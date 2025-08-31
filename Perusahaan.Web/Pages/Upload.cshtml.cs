using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Perusahaan.Web.Pages
{
    public class UploadModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;

        [BindProperty]
        public IFormFile FileUpload { get; set; }

        public string? UploadStatusMessage { get; set; }
        public bool IsSuccess { get; set; }

        public UploadModel(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (FileUpload == null || FileUpload.Length == 0)
            {
                IsSuccess = false;
                UploadStatusMessage = "Silakan pilih file untuk di-upload.";
                return Page();
            }

            var client = _httpClientFactory.CreateClient();

            var apiUrl = "https://localhost:7101/api/pegawai/upload";

            using (var content = new MultipartFormDataContent())
            {
                var fileContent = new StreamContent(FileUpload.OpenReadStream());
                fileContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(FileUpload.ContentType);
                content.Add(fileContent, "file", FileUpload.FileName);

                try
                {
                    var response = await client.PostAsync(apiUrl, content);

                    if (response.IsSuccessStatusCode)
                    {
                        IsSuccess = true;
                        UploadStatusMessage = "File berhasil di-upload dan diproses!";
                    }
                    else
                    {
                        IsSuccess = false;
                        var errorContent = await response.Content.ReadAsStringAsync();
                        UploadStatusMessage = $"Gagal meng-upload file. Status: {response.StatusCode}. Pesan: {errorContent}";
                    }
                }
                catch (Exception ex)
                {
                    IsSuccess = false;
                    UploadStatusMessage = $"Terjadi error saat menghubungi API: {ex.Message}";
                }
            }

            return Page();
        }
    }
}