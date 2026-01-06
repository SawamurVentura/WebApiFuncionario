using System.Text.Json.Serialization;

namespace WebApiFuncionario.Enums
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum TurnoEnum
    {
        Manhã,
        Tarde,
        Noite   
    }
}
