# Sign in to MyApp

Start the app with `dotnet run --project src/MyApp.AppHost`, open *myapp-web* from the Aspire dashboard and sign in with one of these users:

| User | Password | Roles |
|---|---|---|
| `info@coworkee.de` | `123Pa$$word!` | Administrator |
| `fgilde@gmail.com` | `123Pa$$word!` | Administrator |
| `john@coworkee.de` | `123Pa$$word!` | - |

The AirWorks web desktop *myapp-airworks* signs in the same way (it is a second client of the same sign-in) and works on the same data.

The workflow designer *myapp-elsastudio* (Elsa Studio, *Administration → Workflow designer* in the app) signs in the same way; it needs the permission `Workflows.Elsa.Manage`, which the administrators have. John is a product manager: he submits products, the administrators approve them in *Approvals*; the *Approval* column of *Products* and *Sales orders* filters by the state, *Awaiting my approval* included. Every row of brands, products and sales orders has a *History* button with restore, and deleted brands and products come back from *Deleted records* in the table toolbar. Administrators manage webhooks under *Administration → System → Webhooks* (`/cw/admin/webhooks`); the seeded example endpoint is switched off. Rule alerts (a condition on brands, products, orders, ... and who hears of it) are under *Administration → Monitoring → Alerts* (`/cw/admin/alerts`).

The *Keycloak* button on the sign-in page takes the same users with the same passwords (realm `myapp`); the app host brings the realm up to date on every start.

Visitors can also create an account on the sign-in page: they confirm their email and an administrator activates them (settings `Account.AllowRegistration`, `Account.RegistrationRequiresEmailConfirmation`, `Account.RegistrationRequiresActivation`).

## Development tools

The administrator `info@coworkee.de` signs in with the same email and password to the tools the app host starts next to the app (open them from the Aspire dashboard):

- *grafana*: dashboards over the metrics, logs and traces of every service and the app database (folder *MyApp*).
- *webdatastudio*: the app database in the browser.
- *n8n-signin*: n8n, workflow automation for integrations with other systems. It signs in at the auth server of the app through oauth2-proxy (only administrators of the system tenant get in) and then straight on as n8n's owner, the administrator above; n8n has no sign-in per user in its community edition. Its webhooks and forms (`/webhook/...`, `/form/...`) are open to other systems. The workflows read the app's addresses with `$env.APP_API_URL`, `APP_WEB_URL`, ... and call the API with the credential *MyApp API*: the key of the service user *n8n@service.invalid*, which holds only the permissions of `WithN8nPermissions` in the app host.
  The workflow *MyApp: describe new products* (`src/MyApp.AppHost/n8n/describe-products.json`) gets the webhook `products.created`, checks its signature and writes a description into products created without one: a sentence of the local model `llama3.2:1b` on *ollama* (pulled at the first start; until it is there, a plain sentence). The product shows *n8n* as the one who changed it last.
  The workflow *MyApp: flag large orders* (`src/MyApp.AppHost/n8n/large-orders.json`) gets the webhook `sales_orders.created`, checks its signature and notifies everyone of the system organisation about orders from 10,000 on (bell, link to the orders). Only orders of the system organisation reach it.
- *midway*: Midway, a debugging proxy. It signs in at the auth server of the app itself (only administrators of the system tenant get in); its capture path `/capture/capture/...` takes webhooks without sign-in, also from other systems. The setting *Route outgoing requests through Midway* (*Administration > Settings*, tab *System*, off by default) sends the outgoing calls of the services through it, HTTPS decrypted; the webhook dialog offers its capture listener as a test target. Midway records headers and bodies: switch the setting off again after debugging.
- *uptimekuma-signin*: Uptime Kuma, uptime monitoring. It signs in at the auth server of the app through oauth2-proxy (only administrators of the system tenant get in); Kuma's own login is switched off behind it. Every start keeps a monitor for each service (its `/health`) and tool, and the status page `/status/myapp`, which everyone may open without signing in. Alerts (mail, chat, webhooks) are set up under *Settings > Notifications*. Its data lives in the volume `myapp-uptimekuma-data`.
- *stirlingpdf-signin*: the PDF tools (Stirling-PDF) for the users: merge, split, compress, convert, OCR and sign PDF files. It signs in at the auth server of the app through oauth2-proxy; users of every tenant who hold the permission *PdfTools.Use* get in (the administrator has it, give it to other roles under *Administration > Roles*) and open a PDF of the app there with *Open in PDF tools* in the file display. Stirling's own login is switched off behind it; it keeps no data.

Both also offer the *Keycloak* button; users with the realm role *Administrator* are administrators there, everybody else may look.

- *aspireui*: host and try more apps and stacks next to MyApp; what you host there also shows up on the admin page *Services* of the app. Sign in as `info@coworkee.de` with the same password, or at the auth server of the app (only administrators of the system organisation get in, as AspireUI admins). Its data lives in the volume `myapp-aspireui-data`.

The users and passwords come from `src/MyApp.Migrations/DemoUsers.cs` and are seeded on the first start of an empty database. They are for development only: change them before you deploy anywhere.
