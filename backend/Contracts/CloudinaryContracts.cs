namespace AutoLatino.Backend.Contracts;

/// <summary>Identifies one app-owned Cloudinary asset for deletion.</summary>
public sealed record DeleteCloudinaryAssetRequest
{
    public required string PublicId { get; init; }
    public required string ResourceType { get; init; }
    public required bool IsPrivate { get; init; }
}
