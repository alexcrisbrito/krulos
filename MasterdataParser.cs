using CsvHelper;
using CsvHelper.Configuration;
using Krulos;
using System.Globalization;
using System.Text;

public class MasterdataParser
{
    public static string masterdataFileUrl = "masterdata.csv";

    private static Dictionary<string, SiteDataModel> masterdata = new Dictionary<string, SiteDataModel>();

    public static Dictionary<string, SiteDataModel> parse(string masterdataFileUrl)
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        using var reader = new StreamReader(masterdataFileUrl, Encoding.GetEncoding(1252));


        var config = new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            HasHeaderRecord = true,
            MissingFieldFound = null,      // ignore missing columns gracefully
            BadDataFound = null,           // skip bad rows instead of throwing
            TrimOptions = TrimOptions.Trim // auto-trim whitespace
        };

        using var csv = new CsvReader(reader, config);


        var records = csv.GetRecords<dynamic>();
        foreach (var row in records)
        {
            // Get existing site or create a new one
            if (!masterdata.TryGetValue(row.WCODE, out SiteDataModel site))
            {
                site = new SiteDataModel
                {
                    Id = row.WCODE,
                    Name = row.LOCAL + " " + row.MORADA,
                    IsSibs = row.SIBS == "TRUE",
                    IsBoSaas = row.BOSaaS == "TRUE",
                    Type = row.COT
                };

                masterdata[row.WCODE] = site;
            }

            // Now just add the IP to the existing site
            switch (row.EQUIP.ToUpperInvariant())
            {
                case "SITE SYSTEM": site.PosIPs.Add(row.IP_CORP); break;
                case "COMBOX": site.PinpadIPs.Add(row.IP_CORP); break;
                case "MINIPOS": site.MiniPosIPs.Add(row.IP_CORP); break;
                case "FCC": site.FccIP = row.IP_CORP; break;
                case "PC HORUS": site.PcHorusIP = row.IP_CORP; break;
                case "BACK OFFICE": site.BackOfficeIP = row.IP_CORP; break;
                case "EPS": site.Eps = row.IP_CORP; break;
            }
        }

        return masterdata;
    }


}
