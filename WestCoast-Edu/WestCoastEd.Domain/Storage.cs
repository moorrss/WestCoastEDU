using System.Text.Encodings.Web;
using System.Text.Json;

namespace WestCoastEd.Domain;

public class Storage<T>
{
    private static JsonSerializerOptions _options = new()
    {
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = true
    };


    public static List<T> ReadJson(string path)
    {
        _options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        var json = File.ReadAllText(path);


        var products = JsonSerializer.Deserialize<List<T>>(json, _options);

        return products ?? [];
    }

    public static void WriteJson(string path, List<T> products)
    {
        string json = JsonSerializer.Serialize(products, _options);
        File.WriteAllText(path, json);
    }
}


