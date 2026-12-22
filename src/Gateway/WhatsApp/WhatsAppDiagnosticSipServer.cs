using System.Text.Json.Serialization;

namespace Sufficit.Gateway.WhatsApp
{
    /// <summary>
    /// Servidor SIP cadastrado na Meta para o número. Nunca inclui credenciais SIP.
    /// </summary>
    public class WhatsAppDiagnosticSipServer
    {
        /// <summary>Endereço do servidor, como informado pela Meta.</summary>
        [JsonPropertyName("hostname")]
        public string Hostname { get; set; } = string.Empty;

        /// <summary>Porta do servidor, quando informada pela Meta.</summary>
        [JsonPropertyName("port")]
        public int? Port { get; set; }

        /// <summary>Identificador do aplicativo da Meta dono do cadastro.</summary>
        [JsonPropertyName("app_id")]
        public string? AppId { get; set; }

        /// <summary>True quando endereço e porta são os do servidor da Sufficit.</summary>
        [JsonPropertyName("own")]
        public bool Own { get; set; }
    }
}
