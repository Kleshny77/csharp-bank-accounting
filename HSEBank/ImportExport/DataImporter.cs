namespace HSEBank.ImportExport;

public abstract class DataImporter
{
    public object ImportData(string filePath)
    {
        string rawData = File.ReadAllText(filePath);
        return ParseData(rawData);
    }
        
    protected abstract object ParseData(string rawData);
}