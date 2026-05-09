//write more
using AutoMapper;
using FluentValidation;
using FluentValidation.AspNetCore;
using Learn_.Net.Data;
using Learn_.Net.Hubs;
using Learn_.Net.Mappers;
using Learn_.Net.Middlewares;
using Learn_.Net.Repositories;
using Learn_.Net.Services;
using Learn_.Net.Validations;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Serilog;
using Serilog.Events;
using System.Text;




//original
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

//DI Common
builder.Services.AddScoped<ITaskRepository, TaskRepository>();
builder.Services.AddScoped<ITaskService, TaskService>();


builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<ICategoryService, CategoryService>();

builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IAuthService, AuthService>();

builder.Services.AddScoped<IJwtService, JwtService>();

builder.Services.AddScoped<IExportRepositories, ExportRepository>();
builder.Services.AddScoped<IExportServices, ExportService>();


//auto mapper
builder.Services.AddAutoMapper(cfg => { }, typeof(CategoryMapper));
builder.Services.AddAutoMapper(cfg => { }, typeof(TaskMapper));
builder.Services.AddAutoMapper(cfg => { }, typeof(UserMapper));


//validation
builder.Services.AddControllers();

builder.Services.AddFluentValidationAutoValidation();

builder.Services.AddValidatorsFromAssemblyContaining<CreateCatagoryValidation>();
builder.Services.AddValidatorsFromAssemblyContaining<UpdateCategoryValidation>();
builder.Services.AddValidatorsFromAssemblyContaining<CreateTaskValidation>();
builder.Services.AddValidatorsFromAssemblyContaining<UpdateTaskValidation>();
builder.Services.AddValidatorsFromAssemblyContaining<QuickUpdateTaskValidation>();
builder.Services.AddValidatorsFromAssemblyContaining<LoginValidation>();
builder.Services.AddValidatorsFromAssemblyContaining<RegisterValidation>();



// Add services to the container.
builder.Services.AddControllersWithViews();

//add the razor
builder.Services.AddRazorPages();



// thêm swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddAuthentication("Bearer")
    .AddJwtBearer("Bearer", options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,

            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],

            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!)
            ),

            ClockSkew = TimeSpan.Zero
        };

        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                var accessToken = context.Request.Query["access_token"];

                var path = context.HttpContext.Request.Path;

                if (!string.IsNullOrEmpty(accessToken) &&
                    path.StartsWithSegments("/taskNotificationHub"))
                {
                    context.Token = accessToken;
                }

                return Task.CompletedTask;
            }
        };
    });

//signalR
builder.Services.AddSignalR();

//tự chạy nền
builder.Services.AddHostedService<TaskDeadlineBackgroundService>();



//serilog
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
    .MinimumLevel.Override("Microsoft.AspNetCore", LogEventLevel.Warning)
    .MinimumLevel.Override("Microsoft.EntityFrameworkCore", LogEventLevel.Warning)
    .WriteTo.Console()
    .WriteTo.File("Logs/log-.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

builder.Host.UseSerilog();

var app = builder.Build();

//middleware bắt lỗi
app.UseMiddleware<ExceptionMiddleware>();



//auto create db
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}





// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

//viết swagger
app.UseSwagger();
app.UseSwaggerUI();

//viết jwt
app.UseAuthentication();
app.UseAuthorization();

//signalR
app.MapHub<TaskNotificationHub>("/taskNotificationHub");

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    //pattern: "{controller=Home}/{action=Index}/{id?}")
    pattern: "{controller=Auth}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
