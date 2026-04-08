using Microsoft.AspNetCore.Http;

namespace Portfolio.Application.Interfaces.Services
{
    public interface ICloudinaryService
    {
        Task<string?> UploadImageAsync(IFormFile file, string folder = "portfolio/images");
        Task<string?> UpdateImageAsync(IFormFile newFile, string? existingUrl, string folder = "portfolio/images");
        Task<string?> UploadPdfAsync(IFormFile file, string folder = "portfolio/pdfs");
    }
}
