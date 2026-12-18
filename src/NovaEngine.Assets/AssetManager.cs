namespace NovaEngine.Assets;

public sealed class AssetManager
{
    private readonly Dictionary<string, IAssetLoader> _loaders = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<AssetHandle, object> _cache = new();

    public void RegisterLoader(string extension, IAssetLoader loader)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(extension);
        ArgumentNullException.ThrowIfNull(loader);
        string normalized = extension.StartsWith('.') ? extension : "." + extension;
        _loaders[normalized] = loader;
    }

    public AssetHandle Load(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        string extension = System.IO.Path.GetExtension(path);
        if (!_loaders.TryGetValue(extension, out IAssetLoader? loader))
        {
            throw new InvalidOperationException($"No asset loader is registered for extension '{extension}'.");
        }
        AssetHandle handle = new(path, loader.AssetType);
        if (_cache.ContainsKey(handle))
        {
            return handle;
        }
        using FileStream stream = File.OpenRead(path);
        object asset = loader.Load(stream);
        _cache.Add(handle, asset);
        return handle;
    }

    public object Get(AssetHandle handle) => _cache[handle];

    public T Get<T>(AssetHandle handle) => (T)_cache[handle];

    public bool IsLoaded(AssetHandle handle) => _cache.ContainsKey(handle);

    public void Unload(AssetHandle handle)
    {
        if (_cache.Remove(handle, out object? asset) && asset is IDisposable disposable)
        {
            disposable.Dispose();
        }
    }

    public void Clear()
    {
        foreach (object asset in _cache.Values)
        {
            if (asset is IDisposable disposable)
            {
                disposable.Dispose();
            }
        }
        _cache.Clear();
    }
}
