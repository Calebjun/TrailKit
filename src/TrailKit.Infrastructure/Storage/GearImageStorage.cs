// Author: Alison
// Purpose: The implementation of gear image storage.

using TrailKit.Application.Interfaces;
using Microsoft.Extensions.Options;

namespace TrailKit.Infrastructure.Storage;

public class GearImageStorage : IGearImageStorage
{
    private readonly string _storageDirectory;
    
    private static readonly HashSet<string> AllowedExtensions = new(
        StringComparer.OrdinalIgnoreCase)
    {
        ".jpg",
        ".jpeg",
        ".png",
        ".webp"
    };

    public GearImageStorage(IOptions<GearImageStorageOptions> options)
    {
        _storageDirectory = options.Value.StorageDirectory;

        if (string.IsNullOrWhiteSpace(_storageDirectory))
        {
            throw new InvalidOperationException(
                "Storage directory is not configured. Please set the 'StorageDirectory' property in GearImageStorageOptions.");
        }

        Directory.CreateDirectory(_storageDirectory);
    }
    
    public async Task<string> SaveAsync(
        Stream image,
        string extension,
        CancellationToken cancellationToken = default)
    {
        if (!AllowedExtensions.Contains(extension))
        {
            throw new InvalidOperationException(
                $"Invalid file extension '{extension}'. Allowed extensions are: {string.Join(", ", AllowedExtensions)}");
        }
        // generate unique filename
        string fileName = $"{Guid.NewGuid()}{extension}";
        
        // build file path
        string filePath = Path.Combine(
            _storageDirectory,
            fileName);

        // save uploaded image
        await using (var fileStream = new FileStream(
            filePath,
            FileMode.CreateNew,
            FileAccess.Write,
            FileShare.None,
            81920,
            FileOptions.Asynchronous))
        {
            await image.CopyToAsync(fileStream, cancellationToken);
        }
        
        // return relative path
        return $"/images/gear/{fileName}";
    }
    
    public Task DeleteAsync(
        string imagePath,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(imagePath))
            return Task.CompletedTask;
        
        // extract only filename
        string fileName = Path.GetFileName(
            imagePath.Replace('\\', '/'));
        
        if (string.IsNullOrWhiteSpace(fileName))
            return Task.CompletedTask;
        
        string filePath = Path.Combine(
            _storageDirectory,
            fileName);

        if (File.Exists(filePath))
        {
            cancellationToken.ThrowIfCancellationRequested();
            File.Delete(filePath);
        }
        return Task.CompletedTask;
    }
    
}