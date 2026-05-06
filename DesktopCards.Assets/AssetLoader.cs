namespace DesktopCards.Assets
{
    using System.Diagnostics;
    using System.IO.Compression;
    using System.Reflection;
    using Microsoft.Extensions.Logging;

    public partial class AssetLoader(string? assetsOverridePath = null, string? assetZipResourceId = null, ILogger<AssetLoader> logger = null)
    {
        private string AssetsOverridePath { get; } = assetsOverridePath ?? "assets";

        private string AssetZipResourceId { get; } = assetZipResourceId ?? "assets.zip";

        [LoggerMessage(Level = LogLevel.Information, Message = "Failed to load asset from file '{AssetPath}'. Falling back to embedded asset.")]
        partial void LogAssetFallback(Exception ex, string assetPath);

        protected virtual string BaseDirectory { get; } = Path.GetDirectoryName(Environment.ProcessPath) ?? Path.GetDirectoryName(Assembly.GetEntryAssembly()?.Location) ?? Environment.CurrentDirectory;

        public async Task<T> Load<T>(string assetPath, Func<Stream, Task<T>> loader)
        {
            var path = Path.Combine(this.BaseDirectory, this.AssetsOverridePath, assetPath);
            var relativePath = Path.GetRelativePath(this.BaseDirectory, path);
            if (Path.IsPathRooted(relativePath) || relativePath.StartsWith("..", StringComparison.Ordinal))
            {
                throw new ArgumentException($"Asset path '{assetPath}' is not within the base directory.");
            }

            if (File.Exists(path))
            {
                using var fileStream = File.OpenRead(path);
                try
                {
                    return await loader(fileStream).ConfigureAwait(false);
                }
                catch (Exception ex)
                {
                    this.LogAssetFallback(ex, assetPath);
                }
            }

            using var zipStream = typeof(AssetLoader).Assembly.GetManifestResourceStream(this.AssetZipResourceId);
            Debug.Assert(zipStream != null, $"Embedded zip resource '{this.AssetZipResourceId}' not found.");
            using var zip = new ZipArchive(zipStream, ZipArchiveMode.Read);
            var entry = zip.GetEntry(assetPath.Replace('\\', '/')) ?? throw new FileNotFoundException($"Asset '{assetPath}' not found in embedded zip.");
            using var entryStream = entry.Open();
            return await loader(entryStream).ConfigureAwait(false);
        }
    }
}
