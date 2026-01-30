
using System.Text.Json;

namespace Entity_Convertion_Practice.JsonDAL;

internal class JsonDAL<T> : IJsonDAL<T>
{
    private readonly string _path;
    private readonly JsonSerializerOptions _options;

    public JsonDAL(string path)
    {
        _path = path;
        _options = new JsonSerializerOptions() { WriteIndented = true };
    }

    public string GetPath() => _path;

    public void SaveChanges(ICollection<T>? items)
    {
        string jsonStr = JsonSerializer.Serialize(items, _options);
        File.WriteAllText(_path, jsonStr);
    }

    public ICollection<T>? Load()
    {
        string jsonStr = File.ReadAllText(_path);
        return JsonSerializer.Deserialize<ICollection<T>>(jsonStr, _options);
    }
}
