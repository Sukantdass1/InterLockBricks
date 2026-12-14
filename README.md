# InterlockBlock

Responsive business website for fly ash smart interlocking blocks, built with ASP.NET Core Razor Pages and SQLite.

## Run locally

```bash
dotnet run
```

Contact enquiries are saved to `data/interlockblock.db` and the database is created automatically.

## Admin reports

Set credentials before starting the site. The reports page is available at `/Admin`.

```bash
Admin__Username=admin Admin__Password='use-a-long-unique-password' dotnet run
```

The admin dashboard shows total and current-month enquiries plus the latest 100 contact submissions. The application does not enable admin sign-in until both environment variables are set.
