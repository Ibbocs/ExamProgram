using System.Text.Json.Serialization;
using Newtonsoft.Json;

namespace ExamProgram.Domain.Models.Bases;

public class Response<T>
{
    [JsonPropertyName("data")]
    [System.Text.Json.Serialization.JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonProperty("data", NullValueHandling = NullValueHandling.Ignore)]
    public T? Data { get; set; }

    [Newtonsoft.Json.JsonIgnore]
    [System.Text.Json.Serialization.JsonIgnore]
    public int StatusCode { get; set; }

    [JsonPropertyName("errors")]
    [System.Text.Json.Serialization.JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonProperty("errors", NullValueHandling = NullValueHandling.Ignore)]
    public List<string>? Errors { get; set; }
}