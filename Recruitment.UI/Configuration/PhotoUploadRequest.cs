namespace Recruitment.UI.Configuration
{
    // A record to model the incoming request from the browser
    public record PhotoUploadRequest(string Base64ImageData, string FileName, string MobileNumber);

    public static class FileUploadEndpoint
    {
        // This is an extension method. The 'this' keyword allows us to call it like app.MapFileUploadApi()
        public static void MapFileUploadApi(this IEndpointRouteBuilder app)
        {
            app.MapPost("/api/uploadphoto", async (PhotoUploadRequest request, IWebHostEnvironment env) =>
            {
                if (string.IsNullOrEmpty(request.Base64ImageData) || string.IsNullOrEmpty(request.FileName))
                {
                    return Results.BadRequest("Invalid data: Image, filename, and mobile number are required.");
                }

                try
                {
                    // Get the image data bytes from the base64 string
                    var imageDataBytes = Convert.FromBase64String(request.Base64ImageData.Split(',')[1]);

                    var livePhotoUploadPath = "UploadedFiles/LivePhoto"; // Define your consistent upload path
                    var fullUploadPath = Path.Combine(env.WebRootPath, livePhotoUploadPath);

                    if (!Directory.Exists(fullUploadPath))
                    {
                        Directory.CreateDirectory(fullUploadPath);
                    }

                    var fileExtension = Path.GetExtension(request.FileName);
                    // Use the mobile number from the request for a unique filename
                    string timestamp = DateTime.Now.ToString("yyyyMMddHHmmssfff");
                    var uniqueFileName = $"{request.MobileNumber}_LivePhoto_{timestamp}{fileExtension}";
                    var filePath = Path.Combine(fullUploadPath, uniqueFileName);

                    await File.WriteAllBytesAsync(filePath, imageDataBytes);

                    // Return the public-facing path and the final filename to the client
                    var publicPath = Path.Combine(livePhotoUploadPath, uniqueFileName).Replace("\\", "/");
                    return Results.Ok(new { FilePath = publicPath, FileName = uniqueFileName });
                }
                catch (FormatException)
                {
                    return Results.BadRequest("Invalid Base64 image data.");
                }
                catch (Exception ex)
                {
                    // In a real application, you should log this exception
                    return Results.Problem($"An error occurred while uploading the file: {ex.Message}");
                }
            });
        }
    }
}

