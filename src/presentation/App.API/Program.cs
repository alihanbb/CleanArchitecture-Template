using App.Bus;
using App.Cache;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection(JwtOptions.Key));
var jwtOptions = builder.Configuration.GetSection(JwtOptions.Key).Get<JwtOptions>();
builder.Services.AddControllers(options =>
{
    options.Filters.Add<FluentValidationFilter>();
    options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
});

builder.Services.AddApiVersioningSetup();
builder.Services.AddRedisCache(builder.Configuration);
builder.Services.AddServices(builder.Configuration).AddPersistence(builder.Configuration);
builder.Services.AddScoped(typeof(NotFoundFilter<,>));
builder.Services.AddExceptionHandler<CriticalExsepsionHandler>();   
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddJwtAuthentication(jwtOptions);
builder.Services.AddRateLimitingConfiguration();
builder.Services.AddSwaggerDocumentation();
builder.Services.AddBusServices(builder.Configuration);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwaggerDocumentation();
    app.UseSwaggerUI();
}
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();
