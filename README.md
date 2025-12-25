
# StripeDebitCreditDemo

A demo .NET Core 8 Web API project showing **Stripe debit (charges) and credit (refunds)** operations.

## Features
- Create charges (debit)
- Refund charges (credit)
- Secure webhook handling
- Stateless demo, test-mode ready

## Tech Stack
- .NET Core 8
- Stripe.NET SDK
- Swagger/OpenAPI for testing

## Setup
1. Clone the repo
2. Set Stripe API keys in `appsettings.json`
3. Run `dotnet restore` and `dotnet run`
4. Test endpoints via Swagger UI or Postman

## API Endpoints
- `POST /api/payment/charge` – Charge customer
- `POST /api/payment/refund` – Refund charge
- `POST /api/webhook` – Handle Stripe events
