using Prog2_Act01.Data.Utils;
using Prog2_Act01.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//////////////////////////
builder.Services.AddScoped <IFacturaService, FacturaService>(); //1.14 Inyeccion de dependencias, cada vez que se pida un IFacturaService se le da una FacturaService
                                                                //Todos los controladores que use IFacturaService van a recibir una instancia de FacturaService para cuando se pida pueda ser enviada


DataHelper.GetInstance("Data Source=LAPTOP-6Q34H8I2\\SQLEXPRESS;Initial Catalog=FACTURACION_REPOSITORY;Integrated Security=True;Trust Server Certificate=True");

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

