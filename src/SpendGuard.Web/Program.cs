// =============================================================================
// File: Program.cs
// Mục đích: Điểm khởi chạy (Entry Point) của ứng dụng ASP.NET Core SpendGuard.Web.
// Tác dụng: Khởi tạo WebApplicationBuilder, nạp ServiceConfigs, cấu hình Middleware và mở partial class Program cho FunctionalTests.
// =============================================================================

using SpendGuard.Web.Configurations;
using SpendGuard.Web.Endpoints;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddServiceConfigs(builder.Configuration);

var app = builder.Build();

app.UseAppMiddleware();
app.MapHealthEndpoints();

app.Run();

public partial class Program
{
}
