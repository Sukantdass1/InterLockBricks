using InterlockBlock.Data;
using InterlockBlock.Email;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using System.Text;
using System.Xml.Linq;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();
builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("Email"));
builder.Services.AddSingleton<InquiryEmailSender>();
builder.Services.AddSingleton(new ContactStore(
    Path.Combine(builder.Environment.ContentRootPath, "data", "interlockblock.db")));
builder.Services.AddSingleton<SitePostStore>();
builder.Services.AddSingleton<IPasswordHasher<AdminAccount>, PasswordHasher<AdminAccount>>();
builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Admin";
        options.AccessDeniedPath = "/Admin";
        options.Cookie.Name = "InterlockBlock.Admin";
        options.Cookie.HttpOnly = true;
        options.Cookie.IsEssential = true;
        options.Cookie.SameSite = SameSiteMode.Strict;
        options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
    });

var app = builder.Build();
var configuredSiteUrl = builder.Configuration["Seo:SiteUrl"]?.Trim();
var siteOrigin = Uri.TryCreate(configuredSiteUrl, UriKind.Absolute, out var configuredUri)
    && (configuredUri.Scheme == Uri.UriSchemeHttps || configuredUri.Scheme == Uri.UriSchemeHttp)
        ? new Uri(configuredUri.GetLeftPart(UriPartial.Authority))
        : null;

var contactStore = app.Services.GetRequiredService<ContactStore>();
Directory.CreateDirectory(Path.Combine(app.Environment.ContentRootPath, "data"));
await contactStore.InitializeAsync();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
}

app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/robots.txt", () =>
{
    var robots = "User-agent: *\nDisallow: /Admin\n";
    if (siteOrigin is not null)
    {
        robots += $"Sitemap: {new Uri(siteOrigin, "sitemap.xml").AbsoluteUri}\n";
    }

    return Results.Text(robots, "text/plain");
});

app.MapGet("/sitemap.xml", () =>
{
    if (siteOrigin is null)
    {
        return Results.NotFound();
    }

    XNamespace sitemapNamespace = "http://www.sitemaps.org/schemas/sitemap/0.9";
    var sitemap = new XDocument(
        new XElement(sitemapNamespace + "urlset",
            new XElement(sitemapNamespace + "url",
                new XElement(sitemapNamespace + "loc", siteOrigin.AbsoluteUri)),
            new XElement(sitemapNamespace + "url",
                new XElement(sitemapNamespace + "loc", new Uri(siteOrigin, "/About").AbsoluteUri))));

    return Results.Content(sitemap.ToString(SaveOptions.DisableFormatting), "application/xml", Encoding.UTF8);
});

app.MapRazorPages();

app.Run();
