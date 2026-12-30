using System;

namespace Sufficit.Telephony
{
    /// <summary>Customer default outbound presentation number. Null restores automatic selection.</summary>
    public sealed class CustomerCallerIdPreference
    {
        public const string PropertyKey = "outbound-caller-id";
        public Guid ContextId { get; set; }
        public string? Number { get; set; }

        // Read-only inventory from the server. Null means that the inventory was not supplied.
        public string[]? AvailableNumbers { get; set; }
        public string? EffectiveNumber { get; set; }
        public bool InvalidPreference { get; set; }
        public int InvalidExtensionCount { get; set; }

        public string? GetBlockingReason()
        {
            if (AvailableNumbers == null) return "Não foi possível conferir a BINA de saída.";
            if (AvailableNumbers.Length == 0) return "Vincule um DID convencional ativo ao cliente. Números 0800 só recebem chamadas.";
            if (InvalidPreference) return "A BINA escolhida não está mais disponível. Selecione outro DID nas preferências de telefonia.";
            if (EffectiveNumber == null) return "Há vários DIDs disponíveis. Escolha a BINA padrão nas preferências de telefonia.";
            return null;
        }
    }
}
