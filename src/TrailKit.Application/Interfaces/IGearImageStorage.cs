// Author: Alison
// Purpose: The interface for gear image storage.

namespace TrailKit.Application.Interfaces;

public interface IGearImageStorage
{
    Task<string> SaveAsync(
        Stream image,
        string extension,
        CancellationToken cancellationToken = default);
    
    Task DeleteAsync(
        string imagePath,
        CancellationToken cancellationToken = default);
}