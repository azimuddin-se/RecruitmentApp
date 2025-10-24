using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Mime;
using System.Text;
using System.Web;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;
using Microsoft.AspNetCore.StaticFiles;

namespace Recruitment.BLL.FileHelper
{
    public class FileHelper
    {
        private static readonly string UploadFolder = "C:/inetpub/wwwroot/UploadedFiles/Photo";

        //public static string GetPhotoPath(string? fileName)
        //{
        //    if (string.IsNullOrWhiteSpace(fileName))
        //        return Path.Combine(UploadFolder, "default-avatar.png");

        //    string fullPath = Path.Combine(UploadFolder, fileName);
        //    var path = File.Exists(fullPath) ? fullPath : Path.Combine(UploadFolder, "default-avatar.png");
        //    var contentType = "image/jpeg";
        //    return new FilePathResult(path, contentType);
        //}

        public static string GetBase64Image(string filePath)
        {
            if (!File.Exists(filePath))
                return string.Empty;

            var provider = new FileExtensionContentTypeProvider();
            if (!provider.TryGetContentType(filePath, out string? mimeType))
            {
                mimeType = "application/octet-stream";
            }

            byte[] imageBytes = File.ReadAllBytes(filePath);
            string base64String = Convert.ToBase64String(imageBytes);
            return $"data:{mimeType};base64,{base64String}";
        }
    }
            
}
