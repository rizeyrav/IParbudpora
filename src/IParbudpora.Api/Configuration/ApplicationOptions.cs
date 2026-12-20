namespace IParbudpora.Api.Configuration;

// Memetakan bagian konfigurasi "Application" dari appsettings.json ke dalam kelas ApplicationOptions
public sealed class ApplicationOptions
{
    public const string SectionName = "Application";
    public string Name { get; set; } = string.Empty;
    public string Version { get; set; } = string.Empty;
    public string Environment { get; set; } = string.Empty;
}