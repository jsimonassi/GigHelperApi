using System.Text.Json.Serialization;

namespace GigHelper.Responses.Timbre;

public class CreateTimbreResponse
{
        /// <summary>
        /// Id do timbre
        /// </summary>
        [JsonPropertyName("id")]
        public Guid? Id { get; init; }
        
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