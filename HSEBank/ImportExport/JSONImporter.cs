using System.Text.Json;

namespace HSEBank.ImportExport;

public class JsonImporter : DataImporter
{
    protected override object ParseData(string rawData)
    {
        return JsonSerializer.Deserialize<object>(rawData);
    }
}