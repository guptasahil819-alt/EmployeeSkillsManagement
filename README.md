# Employee Skills Management Application

## Overview

A simple Employee and Skills management application built using ASP.NET Core MVC, .NET 8 and Entity Framework Core.

The application allows users to create, view, edit and delete employees with multiple skills.

---

## Technology Used

- .NET 8
- ASP.NET Core MVC
- Entity Framework Core 8
- SQL Server
- Bootstrap

---

## Database

Database used:

SQL Server

Reason:
SQL Server integrates well with .NET applications and provides good support with Entity Framework Core.

---

## Features

- Employee CRUD operations
- Employee skill management
- Many-to-many relationship between Employee and Skill
- Server-side validation
- Client-side validation
- Skill seed data

---

## Database Design

### Employee Table

Contains:

- Id
- FirstName
- LastName
- DateOfBirth
- Phone


### Skill Table

Contains:

- Id
- Name


### EmployeeSkill Table

Junction table for many-to-many relationship.

An employee can have multiple skills and a skill can belong to multiple employees.

---

## Setup Instructions

### Prerequisites

Install:

- .NET 8 SDK
- SQL Server


### Configure Database

Update connection string in:
Example :

Server=LAPTOP-9UEM78N8\SAHILSERVER;
Database=EmployeeSkillsDB;
Trusted_Connection=True;
TrustServerCertificate=True;

---

## Create Database

Run:

dotnet ef database update

---

## Run Application

Run:

dotnet run

Open the URL shown in terminal.

---

## Project Structure


Controllers
Models
Data
ViewModels
Views
Migrations