namespace HSEBank.ImportExport;

public interface IExportVisitor
{
    string Export(object data);
}