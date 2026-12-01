using CloudinaryDotNet;

namespace AutoLatino.Backend.Services;

public static class CloudinaryAssetPolicy
{
    public static bool TryResolvePublicId(
        string suppliedId,
        string resourceType,
        bool isPrivate,
        out string publicId)
    {
        publicId = string.Empty;
        if (resourceType is not ("image" or "raw") || string.IsNullOrWhiteSpace(suppliedId))
            return false;

        var path = suppliedId.Trim();
        if (Uri.TryCreate(path, UriKind.Absolute, out var uri)
            && (uri.Scheme == Uri.UriSchemeHttps || uri.Scheme == Uri.UriSchemeHttp))
        {
            if (!string.Equals(uri.Host, "res.cloudinary.com", StringComparison.OrdinalIgnoreCase)
                && !uri.Host.EndsWith(".res.cloudinary.com", StringComparison.OrdinalIgnoreCase))
                return false;

            var segments = uri.AbsolutePath
                .Split('/', StringSplitOptions.RemoveEmptyEntries)
                .Select(Uri.UnescapeDataString)
                .ToList();
            var deliveryIndex = segments.FindIndex(segment => segment is "upload" or "private");
            if (deliveryIndex < 1
                || !string.Equals(segments[deliveryIndex - 1], resourceType, StringComparison.Ordinal)
                || !string.Equals(segments[deliveryIndex], isPrivate ? "private" : "upload", StringComparison.Ordinal))
            {
                return false;
            }

            segments = segments.Skip(deliveryIndex + 1).ToList();
            if (segments.Count > 0
                && segments[0].Length > 1
                && segments[0][0] == 'v'
                && long.TryParse(segments[0][1..], out _))
            {
                segments.RemoveAt(0);
            }

            path = string.Join('/', segments);
        }

        if (path.Contains('\\', StringComparison.Ordinal)
            || path.Split('/').Any(segment => segment is "." or ".." || segment.Length == 0))
        {
            return false;
        }

        if (resourceType == "image")
            path = RemoveImageExtension(path);

        var isVehicleImage = path.StartsWith("autolatino-sql/vehiculos/", StringComparison.Ordinal);
        var isCreditAsset = path.StartsWith("autolatino-sql/creditos/", StringComparison.Ordinal);
        if (resourceType == "raw")
        {
            if (!isPrivate || !isCreditAsset)
                return false;
        }
        else if (!(isVehicleImage && !isPrivate) && !(isCreditAsset && isPrivate))
        {
            return false;
        }

        publicId = path;
        return true;
    }

    public static string BuildPrivateUrl(Cloudinary cloudinary, string publicId, string resourceType)
    {
        return cloudinary.Api.UrlImgUp
            .ResourceType(resourceType)
            .Type("private")
            .Signed(true)
            .Secure(true)
            .BuildUrl(publicId);
    }

    private static string RemoveImageExtension(string publicId)
    {
        var extension = Path.GetExtension(publicId);
        return extension.Equals(".jpg", StringComparison.OrdinalIgnoreCase)
            || extension.Equals(".jpeg", StringComparison.OrdinalIgnoreCase)
            || extension.Equals(".png", StringComparison.OrdinalIgnoreCase)
                ? publicId[..^extension.Length]
                : publicId;
    }
}
