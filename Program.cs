var builder = WebApplication.CreateBuilder(args);

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// 👇 ACTÍVALO SIEMPRE (para pruebas)
app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();

// Endpoint de prueba
app.MapGet("/", () => "API funcionando");

app.Run();