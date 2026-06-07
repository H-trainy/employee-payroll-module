# Employee Payroll Run Module

A complete ASP.NET Core Web API application for managing employee payroll processing with a clean architecture implementation.

## Overview

This application replaces manual Excel-based payroll processing with a proper system that calculates monthly payroll based on attendance records. The system follows a layered architecture pattern with proper separation of concerns.

## Technology Stack

- **Backend**: ASP.NET Core 8.0 Web API (C#)
- **Database**: SQL Server with stored procedures
- **Data Access**: Dapper + ADO.NET
- **Frontend**: HTML5 + Vanilla JavaScript
- **API Documentation**: Swagger/OpenAPI

## Features Implemented

### Core Requirements ✓
1. Database schema with proper relationships and constraints
2. Seed data with 5 employees across 2 departments
3. Stored procedure for payroll calculation (usp_RunPayroll)
4. REST API with 4 endpoints
5. Interactive frontend for payroll management
6. Complete README documentation

### Bonus Features ✓
1. **HTTP 409 Conflict** - Prevents duplicate payroll runs for the same month/year
2. **Pagination** - GET /api/payroll endpoint supports page and pageSize query parameters
3. **Printable Payslip** - Individual employee payslip with professional formatting and print button

## Project Structure

```
PayrollModule/
├── Controllers/          # API controllers
├── Services/            # Business logic layer
├── Repositories/        # Data access layer
├── Models/              # DTOs and data models
├── Database/            # SQL scripts
│   ├── 00_setup_all.sql       # Complete setup script
│   ├── 01_schema.sql          # Table definitions
│   ├── 02_schema.sql          # Seed data
│   └── 03_stored_procedures.sql
├── wwwroot/             # Static frontend files
└── README.md
```

## Setup Instructions

### Prerequisites
- .NET 8.0 SDK or later
- SQL Server (LocalDB, Express, or full instance)
- A modern web browser

### Step 1: Clone/Extract Project
```bash
cd C:\Dev\PayrollModule
```

### Step 2: Database Setup

**Option A: Using sqlcmd (Recommended)**
```bash
sqlcmd -S localhost -E -i Database\00_setup_all.sql
```

**Option B: Using SQL Server Management Studio (SSMS)**
1. Open SSMS and connect to your SQL Server instance
2. Execute scripts in order:
   - `Database/01_schema.sql`
   - `Database/02_schema.sql`
   - `Database/03_stored_procedures.sql`

### Step 3: Update Connection String (if needed)

Edit `appsettings.json` if your SQL Server instance is different:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=PayrollDB;Trusted_Connection=True;TrustServerCertificate=True;Encrypt=False;"
  }
}
```

Connection string formats:
- LocalDB: `Server=(localdb)\\mssqllocaldb;Database=PayrollDB;...`
- Named Instance: `Server=localhost\\SQLEXPRESS;Database=PayrollDB;...`
- SQL Authentication: `Server=localhost;Database=PayrollDB;User Id=sa;Password=yourpassword;...`

### Step 4: Build and Run

```bash
dotnet build
dotnet run
```

The application will start at: `http://localhost:5268`

## Using the Application

### Web Interface
Navigate to `http://localhost:5268/` to access the payroll management interface.

**Features:**
- Select month and year
- Run payroll calculation
- View existing payroll runs
- Print individual employee payslips

### API Endpoints

Access Swagger documentation at: `http://localhost:5268/swagger`

#### 1. GET /api/employees
Returns all employees with their basic information.

**Response:** `200 OK`
```json
[
  {
    "employeeId": 1,
    "name": "Ravi Sharma",
    "basicSalary": 30000,
    "department": "Engineering"
  }
]
```

#### 2. POST /api/payroll/run
Triggers payroll calculation for a specific month/year.

**Request Body:**
```json
{
  "month": 6,
  "year": 2026
}
```

**Response:** `201 Created` or `409 Conflict` if already exists

#### 3. GET /api/payroll/{month}/{year}
Retrieves payroll data for a specific period. Supports pagination.

**Query Parameters:**
- `page` (optional, default: 1)
- `pageSize` (optional, default: 10, max: 100)

**Example:** `/api/payroll/6/2026?page=1&pageSize=5`

**Response:** `200 OK` or `404 Not Found`
```json
{
  "page": 1,
  "pageSize": 5,
  "totalRecords": 5,
  "totalPages": 1,
  "data": [...]
}
```

#### 4. GET /api/payroll/{runId}/slip/{employeeId}
Returns payslip data for a specific employee.

**Response:** `200 OK` or `404 Not Found`

#### 5. GET /api/payroll/{runId}/slip/{employeeId}/print
Returns a printable HTML payslip page.

**Response:** `200 OK` (HTML content) or `404 Not Found`

## Business Rules

### Payroll Calculation Formula

| Component | Formula |
|-----------|---------|
| Gross Pay | (Basic Salary ÷ Total Working Days) × Days Present |
| PF Deduction | 12% of Basic Salary |
| Professional Tax | Flat ₹200 per month |
| Net Pay | Gross Pay − PF − Professional Tax |

### Example Calculation

Employee: Ravi Sharma, Basic: ₹30,000, Working days: 26, Present: 24

- Gross Pay: (30,000 ÷ 26) × 24 = ₹27,692.31
- PF Deduction: 30,000 × 0.12 = ₹3,600.00
- Professional Tax: ₹200.00
- **Net Pay: 27,692.31 − 3,600 − 200 = ₹23,892.31**

## Database Schema

### Tables
- **Departments** - Department master data
- **Employees** - Employee information with salary details
- **Attendance** - Monthly attendance records
- **PayrollRuns** - Payroll execution metadata (immutable)
- **PayrollDetails** - Calculated payroll data per employee

### Key Constraints
- Unique constraint on PayrollRuns (Month, Year) prevents duplicates
- Foreign key relationships ensure data integrity
- Check constraints validate data ranges
- Indexes optimize query performance

## Assumptions Made

1. **Working Days**: Total working days per month are stored in attendance records rather than calculated
2. **Currency**: All amounts are in Indian Rupees (₹)
3. **Rounding**: All monetary calculations are rounded to 2 decimal places
4. **Attendance**: Attendance records must exist before running payroll
5. **Zero Days**: System handles edge case when employee has 0 days present
6. **Immutability**: Once finalized, payroll runs cannot be edited or deleted (enforced by unique constraint)
7. **Time Period**: Seed data uses current month/year for testing convenience

## What Would Be Added With More Time

### High Priority
1. **Unit Tests** - Comprehensive test coverage using xUnit
   - PayrollService calculation logic tests
   - Edge case handling (0 days, missing attendance)
   - Repository integration tests

2. **Authentication & Authorization** - Secure API endpoints
   - JWT-based authentication
   - Role-based access control (HR Admin, Manager, Employee)

3. **Audit Trail** - Track all payroll operations
   - Who ran payroll and when
   - Change history for employee records

### Medium Priority
4. **Error Handling** - Global exception handling middleware
5. **Logging** - Structured logging with Serilog
6. **Validation** - Fluent validation for request models
7. **Email Notifications** - Send payslips via email
8. **Export Features** - Export to PDF, Excel
9. **Department-wise Reports** - Aggregated payroll summaries

### Nice to Have
10. **Attendance Import** - Bulk import from Excel/CSV
11. **Multiple Pay Components** - HRA, DA, bonuses, overtime
12. **Tax Calculations** - Income tax computation
13. **Employee Portal** - Self-service payslip access
14. **Performance Optimization** - Caching, query optimization

## Edge Cases Handled

1. Division by zero when total working days is 0
2. Duplicate payroll run prevention (HTTP 409)
3. Missing attendance records (no payroll generated)
4. Invalid month/year ranges
5. Empty result sets (returns 404)
6. Pagination boundary conditions

## Testing the Application

### Manual Testing Workflow

1. Start application: `dotnet run`
2. Open browser: `http://localhost:5268`
3. Click "View Existing Run" to see June 2026 data (pre-loaded)
4. Try "Run Payroll" for a different month (will show error if no attendance)
5. Click print icon to view individual payslips
6. Test API via Swagger: `http://localhost:5268/swagger`

### Sample API Calls

```bash
# Get all employees
curl http://localhost:5268/api/employees

# Run payroll for June 2026
curl -X POST http://localhost:5268/api/payroll/run ^
  -H "Content-Type: application/json" ^
  -d "{\"month\":6,\"year\":2026}"

# Get payroll with pagination
curl "http://localhost:5268/api/payroll/6/2026?page=1&pageSize=3"

# Get individual payslip
curl http://localhost:5268/api/payroll/2/slip/1
```

## Code Quality Notes

- Clean architecture with separation of concerns
- Async/await throughout for better scalability
- Proper HTTP status codes (200, 201, 404, 409, 500)
- Repository pattern for data access abstraction
- Service layer for business logic isolation
- DTOs for API contracts
- Dependency injection for testability

## Contact & Support

For questions or issues during evaluation, please refer to the inline code documentation or contact the developer.

---

**Submission Date:** June 7, 2026  
**Project Duration:** ~8 hours  
**Lines of Code:** ~800 (excluding SQL and frontend)
