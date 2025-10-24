using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;
using SixLabors.ImageSharp.Formats.Jpeg;

namespace Recruitment.UI.Configuration
{
    public class ResizeImg
    {
        public async Task<byte[]> ResizeImageAsync(Stream imageStream, int maxWidth, int maxHeight, int quality = 80)
        {
            // Load the image from the stream
            using var image = await Image.LoadAsync(imageStream);

            // Calculate the new dimensions while preserving the aspect ratio
            var options = new ResizeOptions
            {
                Mode = ResizeMode.Max,
                Size = new Size(maxWidth, maxHeight)
            };
            image.Mutate(x => x.Resize(options));

            // Create a memory stream to save the resized image
            using var outputStream = new MemoryStream();

            // Save the image to the stream as a JPEG with the specified quality
            // JPEG is great for photos and significantly reduces file size.
            await image.SaveAsJpegAsync(outputStream, new JpegEncoder { Quality = quality });

            // Return the byte array of the resized image
            return outputStream.ToArray();
        }
    }
}
