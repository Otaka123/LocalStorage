using FileStorage.Infrastructure.DI;
using Common.infrastructure.DependencyInjection;
using Identity.Infrastructure.DI;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddHttpContextAccessor();

// 📌 تسجيل المكتبة الأولى: FileStorage
builder.Services.AddApplication(); // فيه AddFileStorageServices + MediatR
builder.Services.AddFileStorageConfig(builder.Configuration);

// 📌 تسجيل المكتبة الثانية: Common
builder.Services.AddCommonServices(builder.Configuration);

// 📌 تسجيل الـ Localization
builder.Services.AddJsonLocalizationServices("Resources", "messages");

// Controllers + Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddApiVersioning(options =>
{
    options.AssumeDefaultVersionWhenUnspecified = true;
    options.DefaultApiVersion = new Microsoft.AspNetCore.Mvc.ApiVersion(1, 0);
    options.ReportApiVersions = true; // يضيف الهيدر "api-supported-versions"
});

// لو بتستخدم ApiExplorer للـ Swagger
builder.Services.AddVersionedApiExplorer(options =>
{
    options.GroupNameFormat = "'v'VVV"; // v1, v1.1, ...
    options.SubstituteApiVersionInUrl = true;
});

var app = builder.Build();

// 📌 تفعيل الـ Localization
app.UseJsonLocalization("en", new[] { "en", "ar" });

// Middlewares
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
