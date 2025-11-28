using System.Text.Json.Serialization;
using ExamProgram.Domain.Models.Configurations;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;

namespace ExamProgram.Domain.Models.Configs;

public class ExamProgramConfigs(
    DatabaseCredentials database,
    string environment)
{
    public ExamProgramConfigs() : this(new DatabaseCredentials(), string.Empty)
    {
    }

    [JsonPropertyName("db_credentials")]
    [JsonProperty("db_credentials")]
    [ConfigurationKeyName("db_credentials")]
    public DatabaseCredentials Database { get; set; } = database;

    [JsonPropertyName("environment")]
    [JsonProperty("environment")]
    [ConfigurationKeyName("environment")]
    public string Environment { get; set; } = environment;
}