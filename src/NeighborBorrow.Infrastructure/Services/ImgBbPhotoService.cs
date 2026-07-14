using System.Text.Json;
using NeighborBorrow.Application.Interfaces;
using Microsoft.Extensions.Configuration;

namespace NeighborBorrow.Infrastructure.Services;

public class ImgBbPhotoService(IConfiguration config) : IPhotoService
{
    public async Task<string> UploadPhotoAsync(Stream stream, string fileName)
    {
        using var client = new HttpClient();
        var apiKey = config["ImgBb:ApiKey"];

        using var content = new MultipartFormDataContent();

        using var ms = new MemoryStream();
        await stream.CopyToAsync(ms);
        var fileBytes = ms.ToArray();

        var imageContent = new ByteArrayContent(fileBytes);
        content.Add(imageContent, "image", fileName);

        var response = await client.PostAsync($"https://api.imgbb.com/1/upload?key={apiKey}", content);
        
        if (!response.IsSuccessStatusCode)
        {
            var errorText = await response.Content.ReadAsStringAsync();
            throw new Exception($"Ошибка ImgBB: {errorText}");
        }

        var resultJson = await response.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(resultJson);
        
        return doc.RootElement
            .GetProperty("data")
            .GetProperty("url")
            .GetString() ?? string.Empty;
    }
}