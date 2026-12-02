namespace Mensageiro.Core;

public static class AppPaths
{
    public const string RelatoriosFolder = @"C:\Relatorios";

    public static void EnsureRelatoriosFolder()
    {
        Directory.CreateDirectory(RelatoriosFolder);
    }
}
