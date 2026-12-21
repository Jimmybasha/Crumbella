# Crumbella

An ASP.NET Core MVC storefront for a cookie shop: product browsing, a shopping cart, checkout, order history and email order confirmations, with ASP.NET Core Identity for accounts and roles.

Built with .NET 8, Entity Framework Core and PostgreSQL.

## Running it locally

You need the .NET 8 SDK and a PostgreSQL server.

```
cd Crumbella
dotnet restore
dotnet run
```

The development connection string in `appsettings.json` expects a local database called `crumbella` with the user `postgres`. Change it, or override it with the `ConnectionStrings__DefaultConnectionString` environment variable. On first start the app creates the schema and seeds the sample cookies.

## Configuration

Nothing secret is stored in this repository. These values are read from configuration, which on a host means environment variables:

| Setting | Environment variable | What it is |
| --- | --- | --- |
| `ConnectionStrings:DefaultConnectionString` | `ConnectionStrings__DefaultConnectionString` | PostgreSQL connection string |
| `Seed:AdminPassword` | `Seed__AdminPassword` | Password for the seeded `admin-user` account. Without it that account is not created. |
| `Seed:UserPassword` | `Seed__UserPassword` | Password for the seeded `app-user` account. Without it that account is not created. |
| `Mailjet:ApiKey` | `Mailjet__ApiKey` | Mailjet API key used to send order confirmations over HTTPS |
| `Mailjet:SecretKey` | `Mailjet__SecretKey` | Mailjet secret key that goes with the API key |
| `Mailjet:SenderEmail` | `Mailjet__SenderEmail` | Sender address, for example `crumbella.eg@gmail.com` |
| `Mailjet:SenderName` | `Mailjet__SenderName` | Name the confirmation email comes from, `Crumbella` by default |

Order confirmations are sent through Mailjet's transactional email API over HTTPS. SMTP is not used: the free hosting plan blocks the SMTP ports, so an SMTP send never leaves the server.

## Deploying

The included `Dockerfile` builds and runs the app in a container. Set the variables above in the host's environment.
