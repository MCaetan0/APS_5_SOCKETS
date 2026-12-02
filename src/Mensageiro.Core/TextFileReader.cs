namespace Mensageiro.Core;

public static class TextFileReader
{
    public static string ReadAll(string path)
    {
        try
        {
            return File.ReadAllText(path);
        }
        catch
        {
            return string.Empty;
        }
    }
}
