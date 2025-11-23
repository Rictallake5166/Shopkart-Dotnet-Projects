---

## 🛒 ShopKart – ASP.NET MVC + Web API Application

ShopKart is a full-stack .NET web application built using **ASP.NET MVC** and later extended with a separate **ASP.NET Web API** for modular and service-based functionality.

The MVC project handles UI and core application logic, while the API project exposes selected features as HTTP services that are consumed by the MVC application.
This project demonstrates the evolution from a traditional MVC application to a service-oriented architecture.

---

## 🏗 Architecture Overview

```
Shopkart-Dotnet-Projects
│
├── ShopKartMVC   → UI + core backend logic
│       ↳ Consumes APIs from ShopKartAPI
│
└── ShopKartAPI   → Modular Web API services
```

---

## 🔧 Tech Stack

* **Frontend:** ASP.NET MVC, HTML, CSS, JavaScript
* **Backend:** ASP.NET Web API, .NET Framework / ASP.NET Core
* **Authentication:** ASP.NET Identity
* **Database:** MS SQL Server / LocalDB
* **ORM:** Entity Framework
* **Version Control:** Git & GitHub

---

## ✨ Features

### 🔐 Authentication & User Management

* User login & registration using **ASP.NET Identity**
* Secure authentication & session management
* User profile page for updating personal details

---

### 🛍 Product & Shopping Features

* 4 product categories
* Add to **Cart**
* Add to **Wishlist**
* View **Purchase History**
* Simulated checkout flow

---

### 🏬 Informational Pages

* **Home Page** with carousel & “ShopKart – Coming Soon” banner
* **Store Locator** – static offline store page
* **FAQs Page**
* **Contact Us Page**

---

## 🚀 How MVC & API Work Together

Initially, core functionality was implemented directly inside the MVC project.
Later, selected features were migrated and added into a separate **Web API project** for better modularity and scalability.

The MVC application communicates with the API via HTTP requests for certain operations.

---

## 🚀 How to Run the Project

1. Clone the repository:

```
git clone https://github.com/<your-username>/Shopkart-Dotnet-Projects.git
```

2. Open the solution in **Visual Studio**.

3. Update your connection string inside:

* `appsettings.json` or
* `web.config`

4. Run Entity Framework migrations:

```
Update-Database
```

5. Run both projects:

* First run `ShopKartAPI`
* Then run `ShopKartMVC`

---

## 🎯 What This Project Demonstrates

* Real-world ASP.NET MVC application development
* Web API integration & consumption
* ASP.NET Identity authentication
* Database design using Entity Framework
* Service-oriented architecture concepts
* Git-based project versioning

---
