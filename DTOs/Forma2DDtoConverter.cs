using GeoMaster.DTOs;
using System.Text.Json;
using System.Text.Json.Serialization;

public class Forma2DDtoConverter : JsonConverter<Forma2DDto>
{
    public override Forma2DDto? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        // Lê o objeto inteiro como JsonElement
        var element = JsonSerializer.Deserialize<JsonElement>(ref reader, options);

        if (!element.TryGetProperty("tipo", out var tipoProp))
            throw new JsonException("Campo 'tipo' obrigatório.");

        var tipo = tipoProp.GetString()?.ToLowerInvariant();

        return tipo switch
        {
            "circulo" => element.Deserialize<CirculoDto>(options),
            "retangulo" => element.Deserialize<RetanguloDto>(options),
            _ => throw new JsonException($"Tipo '{tipo}' não suportado para 2D.")
        };
    }

    public override void Write(Utf8JsonWriter writer, Forma2DDto value, JsonSerializerOptions options)
    {
        JsonSerializer.Serialize(writer, (object)value, value.GetType(), options);
    }
}
