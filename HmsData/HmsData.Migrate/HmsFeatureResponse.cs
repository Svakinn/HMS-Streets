using System.Text.Json.Serialization;

namespace HmsData.Migrate;

/// <summary>
/// Data contract for the HMS Stadfangaskra WFS response.
/// </summary>
public class HmsFeatureResponse
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = string.Empty;

    [JsonPropertyName("features")]
    public List<HmsFeature> Features { get; set; } = [];

    [JsonPropertyName("totalFeatures")]
    public int TotalFeatures { get; set; }

    [JsonPropertyName("numberMatched")]
    public int NumberMatched { get; set; }

    [JsonPropertyName("numberReturned")]
    public int NumberReturned { get; set; }

    [JsonPropertyName("timeStamp")]
    public DateTime? TimeStamp { get; set; }
}

public class HmsFeature
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = string.Empty;

    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("geometry")]
    public HmsGeometry? Geometry { get; set; }

    [JsonPropertyName("properties")]
    public HmsProperties? Properties { get; set; }
}

public class HmsGeometry
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = string.Empty;

    [JsonPropertyName("coordinates")]
    public double[] Coordinates { get; set; } = [];
}

public class HmsProperties
{
    [JsonPropertyName("HNITNUM")]
    public long HnitNum { get; set; }

    [JsonPropertyName("SVFNR")]
    public string SvfNr { get; set; } = string.Empty;

    [JsonPropertyName("POSTNR")]
    public int PostNr { get; set; }

    [JsonPropertyName("HEITI_NF")]
    public string HeitiNf { get; set; } = string.Empty;

    [JsonPropertyName("HUSNR")]
    public int? HusNr { get; set; }

    [JsonPropertyName("HUSMERKING")]
    public string Husmerking { get; set; } = string.Empty;

    [JsonPropertyName("N_HNIT_WGS84")]
    public decimal NHnitWgs84 { get; set; }

    [JsonPropertyName("E_HNIT_WGS84")]
    public decimal EHnitWgs84 { get; set; }

    [JsonPropertyName("LANDNR")]
    public long? LandNr { get; set; }

    [JsonPropertyName("HEINUM")]
    public long? HeiNum { get; set; }
}
