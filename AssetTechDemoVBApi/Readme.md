AssetTech Demo (VB.NET Web API + MVC)
A clean, lightweight VB.NET sample application demonstrating:

A VB.NET Web API endpoint (/api/assets)

SQL Server data access using a simple repository pattern

## Database Setup

1. Open SQL Server Management Studio
2. Create a new database (e.g., AssetTechDemo)
3. Open the script located in /Database/AssetTechDemo.sql
4. Run the script to create the Assets table and insert sample data
5. Update the connection string in Web.config to point to your SQL instance


An MVC front-end that consumes the API using jQuery AJAX

A polished Bootstrap UI for displaying asset inventory

This project was created as a demonstration of VB.NET backend development, API design, and basic UI integration.

GET /api/assets returns asset data from SQL Server

MVC UI at /AssetUi/Index

Clean, responsive Bootstrap table

Loading spinner for better UX

Simple, readable VB.NET code structure

Easy to run and understand — perfect for review or demonstration

/Controllers
    AssetsController.vb
    AssetUiController.vb

/Data
    AssetRepository.vb

/Models
    Asset.vb

/Views
    /AssetUi
        Index.vbhtml
    /Shared
        _Layout.vbhtml

Web.config
Global.asax

[
  { "Id": 1, "Name": "Dell Latitude 5520", "Category": "Electronics", "Region": "East" },
  { "Id": 2, "Name": "Ford F-150 Utility Truck", "Category": "Vehicle", "Region": "South" }
]
