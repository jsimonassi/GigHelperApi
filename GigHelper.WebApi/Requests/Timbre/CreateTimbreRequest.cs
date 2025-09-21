using System.Text.Json.Serialization;

namespace GigHelper.Requests.Timbre;

public class CreateTimbreRequest
{
        /// <summary>
        /// Nome do timbre que será salvo
        /// </summary>
        [JsonPropertyName("name")]
        public string? Name { get; init; }

        /// <summary>
        /// Valor midi associado
        /// </summary>
        [JsonPropertyName("midiValue")]
        public List<int>? MidiValue { get; set; }
}