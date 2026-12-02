using System;
using System.Text;

namespace Sufficit.Telephony.Audio
{
    /// <summary>
    /// Rules for the name a person gives to an audio. Playback addresses native revisions by id, so the
    /// title is free text ("Aviso de linha ativa"), not a file name. It stays unique per customer, ignoring
    /// case, and must fit the stored column: up to <see cref="MaxLength"/> characters of the Latin-1 range,
    /// which covers Portuguese accents.
    /// </summary>
    public static class AudioTitle
    {
        /// <summary>Longest title accepted; matches the stored column.</summary>
        public const int MaxLength = 50;

        /// <summary>
        /// Trims, collapses inner whitespace and validates. Returns null and fills <paramref name="error"/>
        /// (Portuguese, shown to the user) when the text cannot be a title.
        /// </summary>
        public static string? TryNormalize(string? text, out string? error)
        {
            error = null;
            var builder = new StringBuilder();
            var space = false;
            foreach (var c in (text ?? string.Empty).Trim())
            {
                if (char.IsWhiteSpace(c)) { space = true; continue; }
                if (char.IsControl(c) || c == '/' || c == '\\' || c > 'ÿ')
                {
                    error = $"O nome não aceita o caractere \"{c}\". Use letras, números, espaços e pontuação comum.";
                    return null;
                }
                if (space && builder.Length > 0) builder.Append(' ');
                space = false;
                builder.Append(c);
            }

            if (builder.Length == 0) { error = "Informe um nome para o áudio."; return null; }
            if (builder.Length > MaxLength) { error = $"Use até {MaxLength} caracteres no nome do áudio."; return null; }
            return builder.ToString();
        }

        /// <summary>Same as <see cref="TryNormalize"/>, throwing <see cref="ArgumentException"/> on invalid text.</summary>
        public static string Normalize(string? text)
            => TryNormalize(text, out var error) ?? throw new ArgumentException(error, nameof(text));
    }
}
