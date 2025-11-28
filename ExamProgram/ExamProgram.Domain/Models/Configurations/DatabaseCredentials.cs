using System.Text.Json.Serialization;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;

namespace ExamProgram.Domain.Models.Configurations;

public class DatabaseCredentials(string name, string password, string port, string userName, string host)
{
    public DatabaseCredentials() : this(string.Empty, string.Empty, string.Empty,
        string.Empty, string.Empty)
    {
    }

    [JsonPropertyName("db_name")]
    [JsonProperty("db_name")]
    [ConfigurationKeyName("db_name")]
    public string Name { get; set; } = name;

    [JsonPropertyName("db_password")]
    [JsonProperty("db_password")]
    [ConfigurationKeyName("db_password")]
    public string Password { get; set; } = password;

    [JsonPropertyName("db_port")]
    [JsonProperty("db_port")]
    [ConfigurationKeyName("db_port")]
    public string Port { get; set; } = port;

    [JsonPropertyName("db_username")]
    [JsonProperty("db_username")]
    [ConfigurationKeyName("db_username")]
    public string UserName { get; set; } = userName;

    [JsonPropertyName("db_host")]
    [JsonProperty("db_host")]
    [ConfigurationKeyName("db_host")]
    public string Host { get; set; } = host;

    public override string ToString()
        =>
            $"Server={Host},{Port};Database={Name};User Id={UserName};Password={Password};TrustServerCertificate=True;Pooling=true;";
}