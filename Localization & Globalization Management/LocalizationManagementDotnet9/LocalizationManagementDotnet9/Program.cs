using LocalizationManagementDotnet9.Models;
using LocalizationManagementDotnet9.Services;
using System.Globalization;
using Microsoft.AspNetCore.Localization;
using Microsoft.Extensions.Localization;
using LocalizationManagementDotnet9;
using LocalizationManagementDotnet9.Dtos;
using LocalizationManagementDotnet9.Common;
using LocalizationManagementDotnet9.Mappings;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddLocalization(options =>
{
    options.ResourcesPath = "Resources";
});

var localizationSection =
    builder.Configuration.GetSection("Localization");

var defaultCulture =
    localizationSection.GetValue<string>("DefaultCulture")
    ?? "en-US";

var cultureNames =
    localizationSection
        .GetSection("SupportedCultures")
        .Get<string[]>()
    ?? ["en-US"];

var supportedCultures = cultureNames
    .Select(name => new CultureInfo(name))
    .ToArray();

if (!supportedCultures.Any(culture =>
        string.Equals(
            culture.Name,
            defaultCulture,
            StringComparison.OrdinalIgnoreCase)))
{
    throw new InvalidOperationException(
        "Default culture must be a supported culture.");
}

builder.Services.Configure<RequestLocalizationOptions>(options =>
{
    options.DefaultRequestCulture =
        new RequestCulture(defaultCulture);

    options.SupportedCultures = supportedCultures;

    options.SupportedUICultures = supportedCultures;

    options.FallBackToParentCultures = true;

    options.FallBackToParentUICultures = true;

    options.RequestCultureProviders.Clear();

    options.RequestCultureProviders.Add(
        new AcceptLanguageHeaderRequestCultureProvider());

    options.ApplyCurrentCultureToResponseHeaders = true;
});

builder.Services.AddSingleton<ProductService>();

var app = builder.Build();

app.UseRequestLocalization();

app.Use(async (context, next) =>
{
    context.Response.Headers.Append(
        "Vary",
        "Accept-Language");

    await next(context);
});

app.MapGet("/products", (ProductService service) =>
{
    var products = service.GetProducts()
        .Select(ProductMapper.ToDto)
        .ToList();

    return Results.Ok(products);
});

app.MapGet("/products/{id:int}", (
    int id,
    ProductService service,
    IStringLocalizer<SharedResource> localizer) =>
{
    var product = service.GetProduct(id);

    if (product is null)
    {
        return Results.NotFound(
            ErrorResponseFactory.Create(
                ErrorCodes.ProductNotFound,
                localizer));
    }

    var dto = ProductMapper.ToDto(product);

    return Results.Ok(dto);
});

app.MapPost("/products", (
    CreateProductRequest request,
    ProductService service,
    IStringLocalizer<SharedResource> localizer) =>
{
    var result = service.CreateProduct(request);

    if (!result.IsSuccess)
    {
        return Results.BadRequest(
            ErrorResponseFactory.Create(
                result.ErrorCode!,
                localizer));
    }

    var product = result.Value!;

    var dto = ProductMapper.ToDto(product);

    var response = new CreateProductResponse(
    localizer[MessageKeys.ProductCreated].Value,
    dto);

    return Results.Created(
        $"/products/{product.Id}",
        response);
});

if (app.Environment.IsDevelopment())
{
    app.MapGet("/culture", () =>
    {
        return Results.Ok(new
        {
            Culture = CultureInfo.CurrentCulture.Name,

            UICulture = CultureInfo.CurrentUICulture.Name
        });
    });
}

app.Run();