# Lab 3: Hotel Management System

**Author:** Immanuel Morris  
**Course:** CSE 5720 – Database Systems  
**Instructor:** Dr. Mudassar Ghazi  
**Date:** December 1, 2025

---

## 1. Project Overview

This project is a full-stack **Hotel Management System** built using modern web technologies. The system demonstrates the integration of:

- **ASP.NET Core Web API** (Backend)
- **SQL Server** database (created in Lab 2, accessed via SSMS)
- **React with Vite** (Frontend)

The application supports full **CRUD operations** (Create, Read, Update, Delete) for the following entities:
- **Hotels** - Manage hotel properties and locations
- **Rooms** - Track room availability, types, and pricing
- **Guests** - Store guest information
- **Bookings** - Create and view reservations linking hotels, rooms, and guests

This system demonstrates a complete three-tier architecture integrating database, business logic, and user interface layers.

---

## 2. Project Folder Structure

The submitted ZIP file contains the following structure:

```
HotelManagementSystem/
├── HotelManagementSystem.Server/    → Backend API (ASP.NET Core)
│   ├── Controllers/
│   ├── Models/
│   ├── DataAccess/
│   ├── Services/
│   └── appsettings.json
├── hotelmanagementsystem.client/    → React Frontend (Vite)
│   ├── src/
│   │   ├── App.jsx
│   │   └── App.css
│   └── package.json
├── Morris_Lab3_Report.docx          → APA formatted lab report
└── README.md                        → This file
```

---

## 3. SQL Database Setup

### Database Name
```
CSE_5720_Lab2-Hotel_Pt-2
```

### Table Structures

#### **Hotel**
| Column Name | Data Type | Constraints |
|------------|-----------|-------------|
| hotelNo | INT | PRIMARY KEY |
| hotelName | VARCHAR(200) | NOT NULL |
| city | VARCHAR(200) | NOT NULL |

#### **Room**
| Column Name | Data Type | Constraints |
|------------|-----------|-------------|
| roomNo | INT | PRIMARY KEY (Composite) |
| hotelNo | INT | PRIMARY KEY (Composite), FOREIGN KEY → Hotel(hotelNo) |
| type | VARCHAR(200) | NOT NULL |
| price | INT | NOT NULL |

**Composite Primary Key:** (roomNo, hotelNo)

#### **Guest**
| Column Name | Data Type | Constraints |
|------------|-----------|-------------|
| guestNo | INT | PRIMARY KEY |
| guestName | VARCHAR(200) | NOT NULL |
| guestAddress | VARCHAR(200) | NOT NULL |

#### **Booking**
| Column Name | Data Type | Constraints |
|------------|-----------|-------------|
| hotelNo | INT | PRIMARY KEY (Composite), FOREIGN KEY → Hotel(hotelNo) |
| guestNo | INT | PRIMARY KEY (Composite), FOREIGN KEY → Guest(guestNo) |
| roomNo | INT | PRIMARY KEY (Composite), FOREIGN KEY → Room(roomNo) |
| dateFrom | DATETIME | PRIMARY KEY (Composite) |
| dateTo | DATETIME | NOT NULL |

**Composite Primary Key:** (hotelNo, guestNo, roomNo, dateFrom)

### Foreign Key Relationships

The database implements three foreign key constraints to maintain referential integrity:

1. **FK_Booking_Hotel** - Links Booking.hotelNo to Hotel.hotelNo
2. **FK_Booking_Guest** - Links Booking.guestNo to Guest.guestNo
3. **FK_Booking_Room** - Links Booking.roomNo and Booking.hotelNo to Room (composite key)

These relationships ensure that:
- Bookings cannot be created for non-existent hotels, guests, or rooms
- Data integrity is maintained across all tables
- Cascading rules prevent orphaned records

---

## 4. How to Run the Backend (Instructor Instructions)

### Step 1 — Open Visual Studio
1. Navigate to the `HotelManagementSystem.Server` folder
2. Open `HotelManagementSystem.Server.csproj` or the solution file in **Visual Studio 2022**

### Step 2 — Confirm Connection String
Open `appsettings.json` and verify the connection string:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=MORRISRIG\\SQLEXPRESS;Database=CSE_5720_Lab2-Hotel_Pt-2;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

**Note:** If running on a different machine, update the `Server` value to match your SQL Server instance name.

### Step 3 — Run Backend
1. Press **F5** or click the green **Start** button in Visual Studio
2. Swagger UI should automatically open in your browser at:
```
https://localhost:7110/swagger
```

### Step 4 — Test Endpoints
Use Swagger to test the following API endpoints:

**GET Requests:**
- `GET /api/Hotel` - Retrieve all hotels
- `GET /api/Room` - Retrieve all rooms
- `GET /api/Guest` - Retrieve all guests
- `GET /api/Booking` - Retrieve all bookings

**POST Requests:**
- `POST /api/Hotel` - Add a new hotel
- `POST /api/Room` - Add a new room
- `POST /api/Guest` - Add a new guest
- `POST /api/Booking` - Create a new booking

**Expected Result:** All endpoints should return `200 OK` status with appropriate JSON data.

---

## 5. How to Run the Frontend (Instructor Instructions)

### Step 1 — Navigate to Client Folder
Open a terminal (Command Prompt, PowerShell, or Terminal) and navigate to the client folder:

```bash
cd hotelmanagementsystem.client
```

### Step 2 — Install Dependencies
Install all required npm packages:

```bash
npm install
```

**Note:** This step is only required the first time. Node.js and npm must be installed on your system.

### Step 3 — Run Frontend
Start the Vite development server:

```bash
npm run dev
```

### Step 4 — Open Application
The terminal will display a local URL, typically:
```
http://localhost:5173
```

Open this URL in your web browser to access the application.

**Important:** The backend API must remain running for the frontend to function properly. Keep both Visual Studio (backend) and the terminal (frontend) running simultaneously.

---

## 6. How to Use the Application

The Hotel Management System provides an intuitive user interface with the following capabilities:

### Add Hotel
- Enter hotel name and city
- Click "Save Hotel" to add to database
- Receives confirmation alert upon success

### Add Room
- Enter hotel number (must exist in Hotel table)
- Specify room number, type, and price
- Click "Save Room" to add to database

### Add Guest
- Enter guest name and address
- Click "Save Guest" to add to database

### Create Booking
- Enter hotel number, guest number, and room number (all must exist)
- Select check-in date (dateFrom) and check-out date (dateTo)
- Click "Save Booking" to create reservation

### View All Bookings
- Scroll to the "All Bookings" section at the bottom
- Click "Load Bookings" button to refresh the list
- Displays all bookings from the database with:
  - Hotel number
  - Guest number
  - Room number
  - Check-in and check-out dates

The system automatically fetches data from the SQL Server database through the ASP.NET Core API and displays it in real-time.

---

## 7. Backend Architecture Summary

The backend follows a **three-layer architecture** pattern for separation of concerns:

### Data Access Layer (Repositories)
Located in `DataAccess/` folder:
- **HotelRepository.cs** - Handles all database operations for Hotel table
- **RoomRepository.cs** - Manages Room table queries
- **GuestRepository.cs** - Manages Guest table queries
- **BookingRepository.cs** - Manages Booking table queries and complex joins

Each repository uses **Dapper** (micro-ORM) for efficient SQL query execution and object mapping.

### Business Logic Layer (Services)
Located in `Services/` folder:
- **IHotelService.cs** - Interface defining service contract
- **HotelService.cs** - Implements business logic and validation rules

The service layer sits between controllers and repositories, providing:
- Input validation
- Business rule enforcement
- Data transformation

### Presentation Layer (Controllers)
Located in `Controllers/` folder:
- **HotelController.cs** - Exposes `/api/Hotel` endpoints
- **RoomController.cs** - Exposes `/api/Room` endpoints
- **GuestController.cs** - Exposes `/api/Guest` endpoints
- **BookingController.cs** - Exposes `/api/Booking` endpoints

Controllers handle HTTP requests, coordinate with services, and return appropriate responses with status codes.

**Dependency Injection** is configured in `Program.cs` to wire all layers together, promoting loose coupling and testability.

---

## 8. Screenshots Documentation

The following screenshots demonstrate the complete functionality of the system. These are included in the submitted Word document (`Morris_Lab3_Report.docx`).

### Screenshot 1: Database Schema (SSMS Design View)
*Shows the table structure in SQL Server Management Studio with all columns, data types, and primary keys visible*

### Screenshot 2: SQL Table Data
*Displays sample data rows from Hotel, Room, Guest, and Booking tables using SELECT queries in SSMS*

### Screenshot 3: Swagger UI API Tests
*Demonstrates successful API endpoint testing with 200 OK responses for GET and POST requests*

### Screenshot 4: React Frontend Interface
*Shows the complete user interface with all forms (Add Hotel, Add Room, Add Guest, Add Booking)*

### Screenshot 5: Booking Display Results
*Displays the "All Bookings" section with data successfully retrieved from the database*

### Screenshot 6: Visual Studio Solution Explorer
*Shows the complete project structure with all folders (Models, Controllers, Services, DataAccess) and files*

### Screenshot 7: Code Samples
*Includes snippets from key files demonstrating the three-layer architecture implementation*

---

## 9. Technologies Used

**Backend:**
- ASP.NET Core 8.0 Web API
- C# 12
- Dapper (Micro-ORM)
- Microsoft.Data.SqlClient
- Swagger/OpenAPI for API documentation

**Frontend:**
- React 18
- Vite (Build tool)
- JavaScript ES6+
- CSS3 for styling

**Database:**
- Microsoft SQL Server 2019
- SQL Server Management Studio (SSMS)

**Development Tools:**
- Visual Studio Community 2022
- Node.js 20.x
- npm 10.x

---

## 10. Academic Integrity Statement

I, **Immanuel Morris**, affirm that this project was completed independently by me for CSE 5720 – Database Systems. All code, documentation, and design decisions are my own work, completed in accordance with the course requirements and academic integrity policies.

AI tools (Claude, ChatGPT) were used solely for:
- Debugging syntax errors
- Understanding ASP.NET Core and React concepts
- Generating boilerplate code structures
- Explaining technical documentation

No AI-generated code was submitted without my understanding and modification. I take full responsibility for the functionality, correctness, and design of this system.

**Signature:** Immanuel Morris  
**Date:** December 1, 2025

---

## 11. Troubleshooting

**If the backend fails to start:**
- Verify SQL Server is running
- Check connection string matches your SQL Server instance
- Ensure the database `CSE_5720_Lab2-Hotel_Pt-2` exists

**If the frontend shows no data:**
- Confirm backend is running (Swagger should be accessible)
- Check browser console (F12) for CORS or network errors
- Verify API URL in `App.jsx` matches backend port (7110)

**If npm install fails:**
- Ensure Node.js 18+ is installed
- Delete `node_modules` folder and try again
- Run `npm cache clean --force` then reinstall

---

## 12. Contact Information

**Student:** Immanuel Morris  
**Course:** CSE 5720 – Database Systems  
**Institution:** California State University, San Bernardino  
**Semester:** Fall 2025

For questions regarding this project, please contact through the course Canvas page.

---

**End of README**
