namespace Lab5Lib;

public class FileWriter : IWriter
{
    private string filename;

    public string FileName 
    {
        get => filename; 
    }

    public FileWriter(string? filename = null)
    {
        this.filename = filename ?? Constant.FileName;
    }

    public string? Save(string? message)
    {
        File.WriteAllText(filename, message);
        return this.filename;
    }
}
