namespace NeighborBorrow.Application.Interfaces;

public interface IPhotoService
{
    Task<string> UploadPhotoAsync(Stream stream, string fileName);
}