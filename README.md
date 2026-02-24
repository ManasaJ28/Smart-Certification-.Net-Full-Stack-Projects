SmartCertify is a full-stack Online Course Certification Platform built using .NET 9 Web API, Angular 19, and Azure.
This repository demonstrates how to build a scalable, secure, and production-ready application using Clean Architecture principles.

Tech Stack
Backend

.NET 9 Web API

Clean Architecture

Entity Framework Core

Fluent Validation

Background Services

Azure Functions (.NET 9 Isolated)

NSwag, Scalar (API Documentation)

Frontend

Angular 19 (Standalone Components)

Angular Signals (State Management)

Lazy Loading & Routing

HTTP Interceptors & Toastr

Cloud & DevOps

Azure App Service (F1 Free Tier)

Azure SQL Database

Azure AD B2C Authentication

Azure Functions (HTTP & Timer Triggers)

Azure Storage (Blob + SAS Tokens)

Azure Application Insights

Azure Key Vault + Managed Identity

Azure DevOps CI/CD Pipelines

Azure Policy (Cost Control)

🏗 Architecture Overview

The project follows Clean Architecture with clear separation of concerns:

Domain – Core business entities & rules

Application – Use cases, DTOs, validations

Infrastructure – EF Core, Azure services, external integrations

API – Controllers, middleware, configuration

This ensures:

Maintainability

Testability

Scalability

Clear dependency boundaries

✨ Key Features

Full CRUD APIs with PATCH support

Fluent Validation for robust input validation

Global Exception Handling

Application Insights Monitoring & Alerts

Role-Based Authorization (Azure AD B2C)

JWT Enrichment via API Connector

Background Services for DB automation

Azure Functions for email notifications

Secure Image Upload (Private Blob + SAS)

Microsoft Graph API integration

CI/CD for API, Angular & Azure Functions

🗄 Database

SQL Server / SQL Server Express

Azure SQL Database

Proper table relationships with:

Primary Keys

Foreign Keys

Constraints

Indexes

🔐 Security

Azure AD B2C Authentication

Role-Based Access Control (RBAC)

Managed Identity

Azure Key Vault

Secure Azure SQL connections

Project Setup
✅ Requirements

.NET 9 SDK

Visual Studio 2022+

SQL Server / SQL Express

SSMS or Azure Data Studio

Azure DevOps Account (for CI/CD)

Private Blob Storage with SAS tokens

Global error handling with Request ID tracking
