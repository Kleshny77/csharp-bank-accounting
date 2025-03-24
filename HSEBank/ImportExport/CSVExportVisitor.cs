using System.Reflection;

namespace HSEBank.ImportExport;

public class CsvExportVisitor : IExportVisitor
{
    public string Export(object data)
    {
        var list = data as IEnumerable<object>;
        if (list == null)
            return "";
            
        string result = "";
        bool headerWritten = false;
        foreach (var item in list)
        {
            var properties = item.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);
            if (!headerWritten)
            {
                result += string.Join(",", properties.Select(p => p.Name)) + "\n";
                headerWritten = true;
            }
            result += string.Join(",", properties.Select(p => p.GetValue(item)?.ToString() ?? "")) + "\n";
        }
        return result;
    }
}