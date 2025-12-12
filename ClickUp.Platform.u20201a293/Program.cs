using System.Globalization;
using ClickUp.Platform.u20201a293.Shared.Infrastructure.Interfaces.ASP.Configuration;
using ClickUp.Platform.u20201a293.Shared.Infrastructure.Persistence.EFC;
using ClickUp.Platform.u20201a293.Shared.Infrastructure.Persistence.EFC.Repositories;
using ClickUp.Platform.u20201a293.Space.Infrastructure.Persistence.EFC.Repositories;
using ClickUp.Platform.u20201a293.Folder.Infrastructure.Persistence.EFC.Repositories;
using ClickUp.Platform.u20201a293.Space.Domain.Repositories;
using ClickUp.Platform.u20201a293.Folder.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseMySql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        new MySqlServerVersion(new Version(8, 0, 36))
    );
});


builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<ISpaceRepository, SpaceRepository>();
builder.Services.AddScoped<IFolderRepository, FolderRepository>();


builder.Services.AddLocalization();

var supportedCultures = new[]
{
    new CultureInfo("en"),
    new CultureInfo("en-US"),
    new CultureInfo("es"),
    new CultureInfo("es-PE")
};

builder.Services.Configure<RequestLocalizationOptions>(opts =>
{
    opts.DefaultRequestCulture = new Microsoft.AspNetCore.Localization.RequestCulture("en");
    opts.SupportedCultures = supportedCultures;
    opts.SupportedUICultures = supportedCultures;
    opts.ApplyCurrentCultureToResponseHeaders = true;
});


builder.Services.AddControllers(options =>
{
    options.Conventions.Add(new KebabCaseRouteNamingConvention());
});


builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "ClickUp Platform API",
        Version = "v1",
        Description = "RESTful API for ClickUp Organization Hub",
        Contact = new Microsoft.OpenApi.Models.OpenApiContact
        {
            Name = "José",
            Email = "jose@example.com"
        }
    });
});


var app = builder.Build();


var localizationOptions = app.Services.GetRequiredService<
    Microsoft.Extensions.Options.IOptions<RequestLocalizationOptions>>().Value;

app.UseRequestLocalization(localizationOptions);


if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}


app.UseHttpsRedirection();
app.MapControllers();


using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    if (!context.Set<ClickUp.Platform.u20201a293.Space.Domain.Model.Aggregates.Space>().Any())
    {
        context.Set<ClickUp.Platform.u20201a293.Space.Domain.Model.Aggregates.Space>().AddRange(
            new()
            {
                WorkSpaceId = 4,
                Name = "school",
                State = ClickUp.Platform.u20201a293.Space.Domain.Model.Enums.EState.Active,
                ColorTag = "AABBCC"
            },
            new()
            {
                WorkSpaceId = 3,
                Name = "family",
                State = ClickUp.Platform.u20201a293.Space.Domain.Model.Enums.EState.Inactive,
                ColorTag = "A52019"
            },
            new()
            {
                WorkSpaceId = 2,
                Name = "friends",
                State = ClickUp.Platform.u20201a293.Space.Domain.Model.Enums.EState.Active,
                ColorTag = "00913F"
            },
            new()
            {
                WorkSpaceId = 6,
                Name = "sport",
                State = ClickUp.Platform.u20201a293.Space.Domain.Model.Enums.EState.Active,
                ColorTag = "F5F5DC"
            }
        );

        context.SaveChanges();
    }
}

app.Run();
