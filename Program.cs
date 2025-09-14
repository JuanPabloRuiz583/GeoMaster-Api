using GeoMaster.DTOs;
using GeoMaster.Services;

var builder = WebApplication.CreateBuilder(args);

// Adiciona controllers e registra os converters polimórficos
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new Forma2DDtoConverter());
        options.JsonSerializerOptions.Converters.Add(new Forma3DDtoConverter());
    });

// Swagger e comentários XML
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
        options.IncludeXmlComments(xmlPath, includeControllerXmlComments: true);
});

// Injeção de dependência do serviço principal
builder.Services.AddScoped<ICalculadoraService, CalculadoraService>();

var app = builder.Build();

// Ativa Swagger sempre
app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "GeoMaster API v1");
    // options.RoutePrefix = string.Empty; // Descomente para Swagger na raiz
});

app.UseAuthorization();
app.MapControllers();
app.Run();
