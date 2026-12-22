# InterlockBlock

Responsive business website for fly ash smart interlocking blocks, built with ASP.NET Core Razor Pages and SQLite.

## Search engine setup

The public pages include page titles and descriptions, social-sharing metadata, organization structured data, and a `robots.txt` endpoint. Set the deployed HTTPS origin so the site can publish a canonical URL and a valid sitemap (the sitemap lists the public homepage only):

```powershell
$env:Seo__SiteUrl = "https://your-public-domain.example"
dotnet run
```

Use the real production domain, without a path. Until this value is configured, canonical and sitemap URLs are intentionally omitted rather than exposing a localhost or temporary host. Submit `https://your-public-domain.example/sitemap.xml` in Google Search Console and Bing Webmaster Tools after deployment. Add accurate service locations and a verified business profile before targeting local searches; no business address or service area is currently configured.

## Run locally

```powershell
dotnet run
```

Contact enquiries are saved to `data/interlockblock.db` and the database is created automatically.

## Admin reports

The reports page is available at `/Admin`. For first-time setup, set a private one-time registration key before starting the site, then open `/Admin/Register` and create the administrator account. Registration automatically closes after the first account is created. The password is stored as a secure hash in the SQLite database.

```bash
$env:Admin__SetupKey = "use-a-separate-long-one-time-key"
dotnet run
```

While the app is running, visit `/Admin/Register`, enter the same setup key, and create the admin username and password. Sign in at `/Admin` afterward.

Keep the setup key private and do not commit it to source control. For existing deployments, `Admin__Username` and `Admin__Password` remain supported until an administrator account is registered. The admin dashboard shows total and current-month enquiries plus the latest 100 contact submissions.

After signing in, use **Manage front page** on the reports dashboard (or open `/Admin/Content`) to publish a caption with an image or video. JPG, PNG, and WebP images are limited to 10 MB; MP4 and WebM videos are limited to 50 MB. The latest 12 posts appear on the public homepage, and admins can remove posts from the content manager.

Visitors can submit customer feedback from the homepage. Reviews are saved as pending and are not publicly visible until an administrator approves them in **Manage front page**. Admins can also unpublish or delete reviews. The form asks customers to confirm they have permission for their review and display name to be published.

## Inquiry email notifications

New inquiries are emailed to `brecocraft@gmail.com`, and the customer receives an acknowledgment email. Gmail SMTP is preconfigured in `appsettings.json` (`smtp.gmail.com`, port `587`, STARTTLS); the password must be a Google App Password, not your normal Google password.

1. Sign in to the Google account that sends the email (`brecocraft@gmail.com`).
2. In Google Account **Security**, turn on **2-Step Verification**.
3. Open **App passwords**, create one for this website, and copy the generated password. Google may hide this option for some accounts; Google Workspace administrators can also restrict SMTP or app passwords.
4. In the PowerShell terminal that will run the website, set the app password and start the app:

```powershell
$env:Email__Password = "paste-the-google-app-password-here"
dotnet run
```

The environment variable applies to that terminal session; set it again in the deployment environment's secret manager for production. Do not put the app password in `appsettings.json`, commit it, or share it. The authenticated Gmail address and `FromEmail` should match (or `FromEmail` must be a configured Gmail alias). If email delivery fails, the inquiry remains saved in the admin reports and the failure is logged.
