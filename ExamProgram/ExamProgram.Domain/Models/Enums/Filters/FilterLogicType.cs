using System.Text.Json.Serialization;
using Newtonsoft.Json.Converters;

namespace ExamProgram.Domain.Models.Enums.Filters;

[JsonConverter(typeof(JsonStringEnumConverter))]
[Newtonsoft.Json.JsonConverter(typeof(StringEnumConverter))]
public enum FilterLogicType
{
    And,
    Or
}