using PrecinhoBOT.Api.Repository;
using PrecinhoBOT.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(options =>
        options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<ICategoriaRepository, CategoriaRepository>();
builder.Services.AddSingleton<ILojaRepository, LojaRepository>();
builder.Services.AddSingleton<IProdutoRepository, ProdutoRepository>();
builder.Services.AddSingleton<IOfertaProdutoRepository, OfertaProdutoRepository>();
builder.Services.AddSingleton<ICanalNotificacaoRepository, CanalNotificacaoRepository>();
builder.Services.AddSingleton<IHistoricoPrecoRepository, HistoricoPrecoRepository>();
builder.Services.AddSingleton<IPromocaoPublicadaRepository, PromocaoPublicadaRepository>();

builder.Services.AddScoped<ICategoriaService, CategoriaService>();
builder.Services.AddScoped<ILojaService, LojaService>();
builder.Services.AddScoped<IProdutoService, ProdutoService>();
builder.Services.AddScoped<IOfertaProdutoService, OfertaProdutoService>();
builder.Services.AddScoped<ICanalNotificacaoService, CanalNotificacaoService>();
builder.Services.AddScoped<IHistoricoPrecoService, HistoricoPrecoService>();
builder.Services.AddScoped<IPromocaoPublicadaService, PromocaoPublicadaService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();
