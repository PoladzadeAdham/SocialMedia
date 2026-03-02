using CloudinaryDotNet.Actions;
using CloudinaryDotNet;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using SocialMedia.Buisness.Services.Abstractions;
using System.Net;
using SocialMedia.Buisness.Dtos.CloudinaryDto;

namespace SocialMedia.Buisness.Services.Implementations
{
    public class CloudinaryService : ICloudinaryService
    {
        private readonly CloudinaryOptionsDto _options;
        private readonly IConfiguration _configuration;
        private readonly Cloudinary _cloudinary;


        public CloudinaryService(IConfiguration configuration)
        {
            _configuration = configuration;

            _options = configuration.GetSection("CloudinarySettings").Get<CloudinaryOptionsDto>() ?? new();

            var myAccount = new Account { ApiKey = _options.ApiKey, ApiSecret = _options.ApiSecret, Cloud = _options.CloudName };

            _cloudinary = new Cloudinary(myAccount);
            _cloudinary.Api.Secure = true;
        }

        public async Task<string> FileUploadAsync(IFormFile file)
        {
            string fileName = string.Concat(Guid.NewGuid(), file.FileName.Substring(file.FileName.LastIndexOf('.')));

            var uploadResult = new ImageUploadResult();
            if (file.Length > 0)
            {
                using var stream = file.OpenReadStream();
                var uploadParams = new ImageUploadParams
                {
                    File = new FileDescription(fileName, stream),
                    Folder = "MPA101"
                };
                uploadResult = await _cloudinary.UploadAsync(uploadParams);
            }
            string url = uploadResult.SecureUrl.ToString();

            return url;
        }

        public async Task<bool> FileDeleteAsync(string filePath)
        {

            if(filePath == null) return false;
            try
            {
                string publicIdWithExtension = filePath.Substring(filePath.LastIndexOf("MPA101"));
                string publicId = publicIdWithExtension.Substring(0, publicIdWithExtension.LastIndexOf('.'));

                var deleteParams = new DelResParams()
                {
                    PublicIds = new List<string> { publicId },
                    Type = "upload",
                    ResourceType = ResourceType.Image
                };
                var result = await _cloudinary.DeleteResourcesAsync(deleteParams);

                return result.StatusCode == HttpStatusCode.OK;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
        }
    }

}

