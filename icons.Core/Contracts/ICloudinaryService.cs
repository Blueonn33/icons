using Microsoft.AspNetCore.Http;

namespace icons.Core.Contracts
{
    public interface ICloudinaryService
    {
        Task<string> UploadImageAsync(IFormFile file, string folder);
    }
}
