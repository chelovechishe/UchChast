namespace Domain.Entities;

public class AdditionalDocs
{
    public long Id { get; set; }
    public long StudentId { get; set; }
    
    // Флаги наличия
    public bool IsPassScaned { get; set; } = false;
    public bool IsSnilsScaned { get; set; } = false;
    public bool IsEdDocScaned { get; set; } = false;
    public bool IsContractScaned { get; set; } = false;
    public bool IsPhotoScaned { get; set; } = false;
    public bool Is086yScaned { get; set; } = false;
    public bool IsMillDocScaned { get; set; } = false;
    public bool IsApplicationScaned { get; set; } = false;

    // Пути к файлам (относительно wwwroot)
    public string? PassScanPath { get; set; }
    public string? SnilsScanPath { get; set; }
    public string? EdDocScanPath { get; set; }
    public string? ContractScanPath { get; set; }
    public string? PhotoScanPath { get; set; }
    public string? Spravka086yScanPath { get; set; }
    public string? MillDocScanPath { get; set; }
    public string? ApplicationScanPath { get; set; }

    public Student? Student { get; set; }
}