# Budget MVC - Personal Finance Tracker

A personal finance management application built with ASP.NET Core MVC and Entity Framework Core, allowing users to track income and expenses through transactions organized by categories.

## 🚀 Features

- **Transaction Management**: Create, read, update, and delete financial transactions
- **Category Organization**: Organize transactions into customizable categories
- **Modal-Based Operations**: All CRUD operations handled through modals for seamless UX
- **Search Functionality**: Search transactions by name
- **Advanced Filtering**: Filter transactions by category and date range
- **Dashboard View**: Visual overview of your financial data
- **Cascading Deletes**: Automatically removes associated transactions when a category is deleted

## 🛠️ Technologies

- **.NET 10.0**: Latest .NET framework
- **ASP.NET Core MVC**: Web application framework
- **Entity Framework Core 10.0.2**: ORM for database operations
- **SQL Server**: Database provider
- **Bootstrap**: Frontend framework
- **jQuery**: JavaScript library for enhanced interactivity

## 📋 Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [SQL Server](https://www.microsoft.com/sql-server) (LocalDB, Express, or full version)
- Visual Studio 2026 or Visual Studio Code (recommended)

## ⚙️ Installation & Setup

1. **Clone the repository**
2. **Configure the database connection**

Update the connection string in `appsettings.json`:

```
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=BudgetMvcDb;Trusted_Connection=True;"
}
```

3. **Publish the application**

   Using Visual Studio:
   - Right-click the project in Solution Explorer
   - Select **Publish**
   - Choose **Folder** as the target
   - Configure the target location

   Using CLI:
   ```bash
   dotnet publish -c Release -o ./publish
   ```

4. **Run the application**

   Using Visual Studio:
   - Press `F5` or click on the **IIS Express** button

   Using CLI:
   ```bash
   dotnet ./publish/BudgetMvc.dll
   ```

The application will automatically:
- Create the database
- Seed sample data (in Development mode)
- Launch at `https://localhost:5001` (or similar)

## 📁 Project Structure

## 💾 Database Schema

### CategoryModel
- `Id` (int, PK)
- `Name` (string, max 30 characters, required)
- `Transactions` (ICollection)

### TransactionModel
- `Id` (int, PK)
- `Name` (string, max 50 characters, required)
- `Amount` (decimal, range: 0.01 - 10,000,000)
- `Date` (DateTime)
- `CategoryId` (int, FK)
- `Category` (CategoryModel)

## 🎯 Usage

### Managing Categories
1. Navigate to the Categories section
2. Click "Add Category" to create a new category
3. Edit or delete categories using the modal dialogs
4. Note: Deleting a category will remove all associated transactions

### Managing Transactions
1. Navigate to the Transactions section
2. Click "Add Transaction" to record income or expenses
3. Assign each transaction to a category
4. Use the search bar to find specific transactions
5. Apply filters to view transactions by category or date range

## ⚠️ Development Notes

- In **Development mode**, the database is automatically recreated on each application start with seed data
- This behavior is controlled in `Program.cs` and should be modified for production use
- All database operations use Entity Framework Core (no raw SQL)

## 🤝 Contributing

Contributions are welcome! Please feel free to submit a Pull Request.

## 📄 License

This project is open source and available under the [MIT License](LICENSE).

## 👤 Author

**Nathan Jenner**
- GitHub: [@NathanJenner](https://github.com/NathanJenner)

## 📝 Requirements Fulfilled

This project was built to meet the following requirements:
- ✅ Personal finance transaction recording
- ✅ Two linked tables (Transaction & Category)
- ✅ Entity Framework Core implementation
- ✅ Each transaction has a required category
- ✅ Cascading deletes for categories
- ✅ SQL Server database
- ✅ Modal-based CRUD operations
- ✅ Transaction search functionality
- ✅ Filter by category and date