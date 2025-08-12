# TransferHub API

A comprehensive .NET Core Web API for managing investment fund transfers, accounts, and transactions.

## Project Overview

TransferHub API is a robust financial management system that handles:
- **Investors**: Manage investor profiles and KYC status
- **Funds**: Track mutual funds with NAV and fund types
- **Accounts**: Link investors to funds with account management
- **Transactions**: Handle purchases, redemptions, and transfers
- **Dividends**: Manage dividend distributions and reinvestment options
- **Intermediaries**: Track brokers, banks, and distribution partners

## Technology Stack

- **.NET 8.0** - Latest .NET framework
- **ASP.NET Core Web API** - RESTful API framework
- **Entity Framework Core** - ORM for data access
- **In-Memory Database** - For development and testing
- **Swagger/OpenAPI** - API documentation and testing

## Project Structure

```
TransferHubAPI/
├── Controllers/          # API Controllers
│   ├── InvestorsController.cs
│   ├── FundsController.cs
│   ├── AccountsController.cs
│   ├── TransactionsController.cs
│   ├── DividendsController.cs
│   └── IntermediariesController.cs
├── Data/                 # Database Context
│   └── ApplicationDbContext.cs
├── Models/               # Entity Models
│   ├── Investor.cs
│   ├── Fund.cs
│   ├── Account.cs
│   ├── Transaction.cs
│   ├── Dividend.cs
│   └── Intermediary.cs
├── Services/             # Business Services
│   └── DataSeederService.cs
└── Program.cs           # Application entry point
```

## API Endpoints

### Investors
- `GET /api/Investors` - Get all investors
- `GET /api/Investors/{id}` - Get investor by ID
- `POST /api/Investors` - Create new investor
- `PUT /api/Investors/{id}` - Update investor
- `DELETE /api/Investors/{id}` - Delete investor

### Funds
- `GET /api/Funds` - Get all funds
- `GET /api/Funds/{id}` - Get fund by ID
- `POST /api/Funds` - Create new fund
- `PUT /api/Funds/{id}` - Update fund
- `DELETE /api/Funds/{id}` - Delete fund

### Accounts
- `GET /api/Accounts` - Get all accounts
- `GET /api/Accounts/{id}` - Get account by ID
- `GET /api/Accounts/investor/{investorId}` - Get accounts by investor
- `GET /api/Accounts/fund/{fundId}` - Get accounts by fund
- `POST /api/Accounts` - Create new account
- `PUT /api/Accounts/{id}` - Update account
- `DELETE /api/Accounts/{id}` - Delete account

### Transactions
- `GET /api/Transactions` - Get all transactions
- `GET /api/Transactions/{id}` - Get transaction by ID
- `GET /api/Transactions/account/{accountId}` - Get transactions by account
- `GET /api/Transactions/type/{type}` - Get transactions by type
- `GET /api/Transactions/daterange?startDate={date}&endDate={date}` - Get transactions by date range
- `POST /api/Transactions` - Create new transaction
- `PUT /api/Transactions/{id}` - Update transaction
- `DELETE /api/Transactions/{id}` - Delete transaction

### Dividends
- `GET /api/Dividends` - Get all dividends
- `GET /api/Dividends/{id}` - Get dividend by ID
- `GET /api/Dividends/fund/{fundId}` - Get dividends by fund
- `GET /api/Dividends/daterange?startDate={date}&endDate={date}` - Get dividends by date range
- `POST /api/Dividends` - Create new dividend
- `PUT /api/Dividends/{id}` - Update dividend
- `DELETE /api/Dividends/{id}` - Delete dividend

### Intermediaries
- `GET /api/Intermediaries` - Get all intermediaries
- `GET /api/Intermediaries/{id}` - Get intermediary by ID
- `GET /api/Intermediaries/type/{type}` - Get intermediaries by type
- `POST /api/Intermediaries` - Create new intermediary
- `PUT /api/Intermediaries/{id}` - Update intermediary
- `DELETE /api/Intermediaries/{id}` - Delete intermediary

## Data Models

### Investor
```json
{
  "investorID": 0,
  "name": "string",
  "address": "string",
  "email": "string",
  "phone": "string",
  "kycStatus": "string"
}
```

### Fund
```json
{
  "fundID": 0,
  "name": "string",
  "nav": 0.0,
  "currency": "string",
  "fundType": "string"
}
```

### Account
```json
{
  "accountID": 0,
  "investorID": 0,
  "fundID": 0,
  "unitsHeld": 0.0,
  "accountType": "string",
  "status": "string"
}
```

### Transaction
```json
{
  "transactionID": 0,
  "accountID": 0,
  "type": "string",
  "amount": 0.0,
  "units": 0.0,
  "date": "2024-01-01T00:00:00",
  "status": "string"
}
```

## Getting Started

### Prerequisites
- .NET 8.0 SDK
- Visual Studio 2022 or VS Code

### Running the Application

1. **Clone or navigate to the project directory**
   ```bash
   cd TransferHubCode/TransferHubAPI
   ```

2. **Restore dependencies**
   ```bash
   dotnet restore
   ```

3. **Build the project**
   ```bash
   dotnet build
   ```

4. **Run the application**
   ```bash
   dotnet run
   ```

5. **Access the API**
   - Swagger UI: `https://localhost:7xxx/swagger`
   - API Base URL: `https://localhost:7xxx/api`

### Sample Data

The application automatically seeds the in-memory database with sample data including:
- 6 Investors with various KYC statuses
- 5 Funds (Equity, Debt, Hybrid types)
- 9 Accounts linking investors to funds
- 15 Transactions (purchases, redemptions, transfers)
- 10 Dividend records
- 4 Intermediaries (brokers, banks, partners)

## Features

- **In-Memory Database**: Perfect for development and testing
- **Automatic Data Seeding**: Populated with realistic sample data
- **CORS Enabled**: Ready for frontend integration
- **Swagger Documentation**: Interactive API documentation
- **RESTful Design**: Standard HTTP methods and status codes
- **Entity Relationships**: Proper foreign key relationships
- **Data Validation**: Model validation attributes
- **Error Handling**: Appropriate HTTP status responses

## Development Notes

- The in-memory database is reset on each application restart
- All controllers include full CRUD operations
- Navigation properties are included for related data
- Unique constraints are enforced (e.g., investor email, account per fund)
- Date-based filtering is available for transactions and dividends

## Next Steps

For production deployment, consider:
- Replace in-memory database with SQL Server/PostgreSQL
- Add authentication and authorization
- Implement logging and monitoring
- Add input validation and error handling middleware
- Configure environment-specific settings
- Add unit and integration tests 