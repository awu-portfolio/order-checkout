# Bookstore Checkout Web App (ASP.NET Core MVC)

This project is an **ASP.NET Core MVC application** built in C# to simulate a checkout system for a local bookstore.  
It demonstrates **object-oriented programming (OOP)** concepts such as abstract classes, inheritance, and enums while showing the interaction between **models, views, and controllers** in the MVC pattern.  

---

## Features
- Two customer types with different business rules:  
  - **Walk-up customers**: pay sales tax (8.75%), provide optional name.  
  - **Wholesale customers**: provide a customer code, pay delivery fee (unless preferred), no sales tax.  
- Checkout forms for each customer type with validation rules.  
- Calculation of subtotals, tax, delivery fee, and total cost.  
- Summary pages displaying order details and totals.  

---

## Tech Stack
- C# / .NET 8  
- ASP.NET Core MVC  
- Razor views (`.cshtml`)  
- In-memory models (no external DB)  

---

## Run Locally
1. Clone the repo and navigate into the project folder.  
2. Run the app:  
   ```bash
   dotnet run
3.	Open your browser at http://localhost:5000 (port may vary — check the terminal output).
4.	Stop the server anytime with Ctrl+C.
