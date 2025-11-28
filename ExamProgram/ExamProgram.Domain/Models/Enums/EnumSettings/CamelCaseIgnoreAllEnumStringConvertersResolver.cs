using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace ExamProgram.Domain.Models.Enums.EnumSettings;

public sealed class CamelCaseIgnoreAllEnumStringConvertersResolver
    : CamelCasePropertyNamesContractResolver
{
    protected override JsonConverter? ResolveContractConverter(Type objectType)
    {
        var t = Nullable.GetUnderlyingType(objectType) ?? objectType;
        if (t.IsEnum)
            return null;
        return base.ResolveContractConverter(objectType);
    }
}