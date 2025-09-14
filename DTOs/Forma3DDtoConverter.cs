using GeoMaster.DTOs;
using System.Text.Json;
using System.Text.Json.Serialization;

public class Forma3DDtoConverter : JsonConverter<Forma3DDto>
{
    public override Forma3DDto? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;

        if (!root.TryGetProperty("tipo", out var tipoProp))
            throw new JsonException("Campo 'tipo' obrigatório.");

        var tipo = tipoProp.GetString()?.ToLowerInvariant();

        return tipo switch
        {
            "esfera" => JsonSerializer.Deserialize<EsferaDto>(root.GetRawText(), options),
            _ => throw new JsonException($"Tipo '{tipo}' não suportado para 3D.")
        };
    }

    public override void Write(Utf8JsonWriter writer, Forma3DDto value, JsonSerializerOptions options)
    {
        JsonSerializer.Serialize(writer, (object)value, value.GetType(), options);
    }
}
