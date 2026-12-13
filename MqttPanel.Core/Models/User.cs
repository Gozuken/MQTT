using System.Text.Json.Serialization;

namespace MqttPanel.Core.Models;

public class User : BaseEntity
{
    public string Username { get; set; } = "";

    [JsonIgnore]
    public string PasswordHash { get; set; } = "";

    public string Role { get; set; } = "User";
}
