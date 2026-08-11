using Business.Abstract;
using Business.Concrete;
using DataAccess.Abstract;
using DataAccess.Concrete;

var builder = WebApplication.CreateBuilder(args);



builder.Services.AddControllers();

builder.Services.AddOpenApi();
builder.Services.AddControllers();
builder.Services.AddSwaggerGen();


builder.Services.AddScoped<ICityDAL, EfCityDAL>();
builder.Services.AddScoped<ICityService, CityManager>();

builder.Services.AddScoped<IBrandDAL, EfBrandDAL>();
builder.Services.AddScoped<IBrandService, BrandManager>();
builder.Services.AddScoped<ICarAnnouncementDAL, EfCarAnnouncementDAL>();
builder.Services.AddScoped<ICarAnnouncementService, CarAnnouncementManager>();

builder.Services.AddScoped<IModelDAL, EfModelDAL>();

builder.Services.AddScoped<IModelService, ModelManager>();


builder.Services.AddScoped<IBanTypeDAL, EfBanTypeDAL>();

builder.Services.AddScoped<IBanTypeService, BanTypeManager>();

var app = builder.Build();


if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseSwagger();
app.UseSwaggerUI();
app.UseAuthorization();

app.MapControllers();

app.Run();
