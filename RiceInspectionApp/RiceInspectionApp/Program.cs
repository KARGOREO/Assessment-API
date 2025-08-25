using RiceInspectionApp.Models;
using RiceInspectionApp.Services;

var builder = WebApplication.CreateBuilder(args);

// Bind MongoDB settings
builder.Services.Configure<MongoDBSettings>(
    builder.Configuration.GetSection("MongoDB"));

// Register ProductService
builder.Services.AddSingleton<ProductService>();
// Register generic service สำหรับ Inspection
builder.Services.AddSingleton<MongoDbGenericService<InspectionsModel>>();
builder.Services.AddSingleton<MongoDbGenericService<StandardModel>>();

// Add services to the container.
builder.Services.AddControllers();

// 🔹 เพิ่ม CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactDev", policy =>
    {
        policy.WithOrigins("http://localhost:5173") // React dev server
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// 🔹 เปิดใช้งาน CORS ก่อน Authorization
app.UseCors("AllowReactDev");

app.UseAuthorization();

app.MapControllers();

app.Run();
