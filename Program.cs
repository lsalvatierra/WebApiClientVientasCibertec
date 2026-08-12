using GrpcServerVentasCibertec.Protos;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddGrpcClient<Categoria.CategoriaClient>(
    options => options.Address =
    new Uri(builder.Configuration["GrpcSettings:ServerUrl"]));

var app = builder.Build();

app.UseAuthorization();
app.MapControllers();


app.Run();

