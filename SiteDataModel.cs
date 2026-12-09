namespace Krulos;

public class SiteDataModel
{

    public string Id { get; set; }
    public string Name { get; set; }
    public string Type { get; set; }
    public string Eps { get; set; }
    public HashSet<string> PosIPs { get; set; } = new HashSet<string>();
    public HashSet<string> PinpadIPs { get; set; } = new HashSet<string>();
    public HashSet<string> MiniPosIPs { get; set; } = new HashSet<string>();
    public string FccIP { get; set; }
    public string PcHorusIP { get; set; }
    public string BackOfficeIP { get; set; }
    public bool IsSibs { get; set; }
    public bool IsBoSaas { get; set; }



}
