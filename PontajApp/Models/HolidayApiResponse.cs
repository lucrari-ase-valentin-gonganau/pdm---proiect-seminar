using System;
using Newtonsoft.Json;

namespace PontajApp.Models;

public class HolidayApiResponse
{
    [JsonProperty("date")]
    public string DateString { get; set; } = string.Empty;
    
    [JsonIgnore]
    public DateTime Date => DateTime.TryParse(DateString, out var dt) ? dt : DateTime.MinValue;
    
    [JsonProperty("localName")]
    public string LocalName { get; set; } = string.Empty;
    
    [JsonProperty("name")]
    public string Name { get; set; } = string.Empty;
    
    [JsonProperty("countryCode")]
    public string CountryCode { get; set; } = string.Empty;
}