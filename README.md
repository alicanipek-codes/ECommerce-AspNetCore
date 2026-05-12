# 🛒 AspNetCore-ECommerce

A full-featured e-commerce web application built with **ASP.NET Core MVC**, following layered architecture principles and modern .NET development practices.

---

## 🚀 Features

- 🔐 User authentication & authorization
- 🛍️ Product listing, detail, and category management
- 🛒 Shopping cart & order management
- 💳 Credit card payment integration via **Web API**
- 📧 SMS & email notification system
- 🧾 E-invoice generation module
- 🔍 SEO optimization & sitemap integration
- 📊 Comprehensive **Admin Panel** (full CMS capabilities)
- 🧩 Component-based header/footer architecture
- 📱 Mobile responsive design (Bootstrap)
- 🗄️ Database-driven dynamic content (zero hard-coding)

---

## 🏗️ Architecture

```
├── Presentation Layer   → ASP.NET Core MVC (Views, Controllers)
├── Business Layer       → Service classes, business logic
├── Data Access Layer    → Entity Framework Core + ADO.NET + Dapper
└── Database Layer       → MSSQL (Stored Procedures, Functions, Triggers, Views)
```

---

## 🛠️ Tech Stack

| Layer | Technology |
|-------|-----------|
| Backend | C#, ASP.NET Core MVC |
| API | Web API (REST) |
| Frontend | HTML5, CSS3, Bootstrap, JavaScript, jQuery, AJAX |
| Database | MSSQL, T-SQL |
| ORM | Entity Framework Core, ADO.NET, Dapper, LINQ |
| Architecture | Layered Architecture, MVC Pattern |
| Other | SEO, Sitemap, JSON, XML |

---

## 📦 Getting Started

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- [SQL Server](https://www.microsoft.com/en-us/sql-server/sql-server-downloads)
- [Visual Studio 2022](https://visualstudio.microsoft.com/)

### Installation

1. Clone the repository
```bash
git clone https://github.com/alicanipek-codes/AspNetCore-ECommerce.git
cd AspNetCore-ECommerce
```

2. Update `appsettings.json` with your database connection string
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER;Database=ECommerceDb;Trusted_Connection=True;"
  }
}
```

3. Run database migrations or execute the SQL scripts in `/Database` folder

4. Run the application
```bash
dotnet run
```

---

## 📸 Screenshots

> _Screenshots coming soon_

---

## 👤 Author

**Alican İPEK**  
Full Stack Developer | .NET Core | Backend Developer  
📧 ipekalican03@gmail.com  
🔗 [GitHub](https://github.com/alicanipek-codes)  
📍 Karşıyaka, İzmir, Türkiye

---

## 📄 License

This project is for portfolio purposes.
