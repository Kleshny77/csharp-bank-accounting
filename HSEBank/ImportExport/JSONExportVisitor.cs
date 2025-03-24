using System.Text.Json;

namespace HSEBank.ImportExport;

public class JsonExportVisitor : IExportVisitor
{
    public string Export(object data)
    {
        return JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
    }
}