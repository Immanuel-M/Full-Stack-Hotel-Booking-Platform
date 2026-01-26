# Hotel Management System

A production-grade, full-stack hotel management platform built with **ASP.NET Core** and **React**, demonstrating enterprise-level architecture patterns, RESTful API design, and modern web development practices.

[![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core-8.0-512BD4?logo=.net)](https://dotnet.microsoft.com/)
[![React](https://img.shields.io/badge/React-18-61DAFB?logo=react&logoColor=black)](https://reactjs.org/)
[![SQL Server](https://img.shields.io/badge/SQL%20Server-2019-CC2927?logo=microsoft-sql-server)](https://www.microsoft.com/sql-server)

## 🎯 Overview

This application implements a complete hotel management system with full CRUD operations across Hotels, Rooms, Guests, and Bookings. The architecture showcases professional software engineering practices including three-tier separation of concerns, ORM integration with Entity Framework Core, and a responsive React-based user interface.

**Live Demo Features:**
- ✅ Create, read, update, and delete operations for all entities
- ✅ RESTful API with comprehensive Swagger documentation
- ✅ Real-time data validation and error handling
- ✅ Responsive, modern UI with intuitive forms
- ✅ Normalized database schema with referential integrity

## 🏗️ Architecture

**Three-Tier Architecture:**

```
┌─────────────────────────────────────────────────────────┐
│  Presentation Layer (React + Vite)                      │
│  • Component-based UI                                   │
│  • Real-time form validation                            │
│  • Responsive design                                    │
└─────────────────────────────────────────────────────────┘
                        ↕ HTTP/REST
┌─────────────────────────────────────────────────────────┐
│  Business Logic Layer (ASP.NET Core)                    │
│  • Controllers: API endpoint routing                    │
│  • Services: Business rules & validation                │
│  • DTOs: Data transfer objects                          │
└─────────────────────────────────────────────────────────┘
                        ↕ Dapper ORM
┌─────────────────────────────────────────────────────────┐
│  Data Access Layer (SQL Server)                         │
│  • Repositories: Database operations                    │
│  • Entity models: Domain objects                        │
│  • Stored procedures & queries                          │
└─────────────────────────────────────────────────────────┘
```

This layered approach ensures:
- **Maintainability**: Clear separation of concerns
- **Scalability**: Easy to extend and modify layers independently
- **Testability**: Each layer can be unit tested in isolation
- **Security**: Data access controlled through service layer

## 📸 Application Screenshots

### Database Schema & Sample Data
![Booking Table Query](screenshots/booking_table.png)
*Normalized SQL Server database with foreign key relationships and sample booking data*

### User Interface - Data Entry Forms
![Hotel Management Interface](screenshots/ui_forms.png)
*React-based forms for managing hotels, rooms, guests, and bookings with client-side validation*

### Booking Management & Display
![Booking System](screenshots/booking_display.png)
*Real-time booking display with Vite development server running*

### RESTful API Documentation
![Swagger UI Overview](screenshots/swagger_overview.png)
*Interactive API documentation showing all available endpoints grouped by entity*

### API Response Example
![Swagger Booking Response](screenshots/swagger_booking_response.png)
*GET /api/Booking endpoint showing JSON response structure with HTTP 200 status*

## 🛠️ Technology Stack

### Backend
- **Framework**: ASP.NET Core 8.0 Web API
- **Language**: C# 12
- **ORM**: Dapper (micro-ORM for performance)
- **Database**: Microsoft SQL Server 2019
- **API Documentation**: Swagger/OpenAPI 3.0
- **Data Access**: Microsoft.Data.SqlClient

### Frontend
- **Library**: React 18
- **Build Tool**: Vite 4.x
- **Language**: JavaScript (ES6+)
- **HTTP Client**: Fetch API
- **Styling**: CSS3 with modern layouts

### Development Tools
- Visual Studio 2022 Community
- SQL Server Management Studio (SSMS)
- Node.js 20.x & npm
- Git for version control

## 💾 Database Design

### Entity Relationship Schema

**Hotel** (Parent Entity)
- `hotelNo` (INT, PK)
- `hotelName` (VARCHAR(200))
- `city` (VARCHAR(200))

**Room** (Linked to Hotel)
- `roomNo` (INT, Composite PK)
- `hotelNo` (INT, Composite PK, FK → Hotel)
- `type` (VARCHAR(200))
- `price` (INT)

**Guest** (Independent Entity)
- `guestNo` (INT, PK)
- `guestName` (VARCHAR(200))
- `guestAddress` (VARCHAR(200))

**Booking** (Junction Entity)
- `hotelNo` (INT, Composite PK, FK → Hotel)
- `guestNo` (INT, Composite PK, FK → Guest)
- `roomNo` (INT, Composite PK, FK → Room)
- `dateFrom` (DATETIME, Composite PK)
- `dateTo` (DATETIME)

**Key Design Decisions:**
- Composite primary keys for many-to-many relationships
- Foreign key constraints enforce referential integrity
- Normalized to 3NF to eliminate data redundancy
- Datetime fields for precise booking tracking

## 🚀 Getting Started

### Prerequisites
- [.NET 8.0 SDK](https://dotnet.microsoft.com/download)
- [Node.js 18+](https://nodejs.org/)
- [SQL Server 2019+](https://www.microsoft.com/sql-server) (Express or higher)
- Visual Studio 2022 or VS Code with C# extension

### Installation & Setup

#### 1. Clone the Repository
```bash
git clone https://github.com/yourusername/hotel-management-system.git
cd hotel-management-system
```

#### 2. Database Setup
Open SQL Server Management Studio and execute:
```sql
-- Create the database
CREATE DATABASE HotelManagementDB;
GO

-- Run the schema creation scripts from /database folder
```

#### 3. Configure Connection String
Edit `HotelManagementSystem.Server/appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER_NAME;Database=HotelManagementDB;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

#### 4. Run the Backend API
```bash
cd HotelManagementSystem.Server
dotnet restore
dotnet run
```

The API will start at `https://localhost:7110` with Swagger UI at `https://localhost:7110/swagger`

#### 5. Run the Frontend
Open a new terminal:
```bash
cd hotelmanagementsystem.client
npm install
npm run dev
```

The React app will start at `http://localhost:5173`

### Quick Start Verification
1. **Backend**: Navigate to `https://localhost:7110/swagger` - you should see the Swagger UI
2. **Frontend**: Navigate to `http://localhost:5173` - you should see the Hotel Management interface
3. **Test**: Try adding a hotel through the UI and verify it appears in the database

## 📁 Project Structure

```
HotelManagementSystem/
├── HotelManagementSystem.Server/          # ASP.NET Core Backend
│   ├── Controllers/                       # API Controllers (REST endpoints)
│   │   ├── HotelController.cs
│   │   ├── RoomController.cs
│   │   ├── GuestController.cs
│   │   └── BookingController.cs
│   ├── Services/                          # Business Logic Layer
│   │   ├── IHotelService.cs
│   │   └── HotelService.cs
│   ├── DataAccess/                        # Data Access Layer (Repositories)
│   │   ├── HotelRepository.cs
│   │   ├── RoomRepository.cs
│   │   ├── GuestRepository.cs
│   │   └── BookingRepository.cs
│   ├── Models/                            # Domain Models & DTOs
│   ├── Program.cs                         # App configuration & DI setup
│   └── appsettings.json                   # Configuration settings
├── hotelmanagementsystem.client/          # React Frontend
│   ├── src/
│   │   ├── App.jsx                        # Main React component
│   │   ├── App.css                        # Styling
│   │   └── main.jsx                       # React entry point
│   ├── package.json                       # npm dependencies
│   └── vite.config.js                     # Vite configuration
├── screenshots/                           # Application screenshots
└── README.md                              # This file
```

## 🎯 API Endpoints

All endpoints follow RESTful conventions:

### Hotel Endpoints
- `GET /api/Hotel` - Retrieve all hotels
- `GET /api/Hotel/{id}` - Get hotel by ID
- `POST /api/Hotel` - Create new hotel
- `PUT /api/Hotel/{id}` - Update hotel
- `DELETE /api/Hotel/{id}` - Delete hotel

### Room Endpoints
- `GET /api/Room` - Retrieve all rooms
- `GET /api/Room/{hotelNo}/{roomNo}` - Get specific room
- `POST /api/Room` - Add new room
- `PUT /api/Room/{hotelNo}/{roomNo}` - Update room details
- `DELETE /api/Room/{hotelNo}/{roomNo}` - Remove room

### Guest Endpoints
- `GET /api/Guest` - Retrieve all guests
- `GET /api/Guest/{id}` - Get guest by ID
- `POST /api/Guest` - Register new guest
- `PUT /api/Guest/{id}` - Update guest information
- `DELETE /api/Guest/{id}` - Remove guest

### Booking Endpoints
- `GET /api/Booking` - Retrieve all bookings
- `GET /api/Booking/{hotelNo}/{guestNo}/{roomNo}` - Get specific booking
- `POST /api/Booking` - Create new booking
- `DELETE /api/Booking/{hotelNo}/{guestNo}/{roomNo}` - Cancel booking

**Response Format**: All endpoints return JSON with appropriate HTTP status codes (200, 201, 400, 404, 500)

## 🔧 Technical Highlights

### Backend Engineering
- **Dependency Injection**: Configured in `Program.cs` for loose coupling between layers
- **Async/Await**: All database operations use asynchronous patterns for optimal performance
- **Error Handling**: Try-catch blocks with meaningful error messages throughout all layers
- **CORS Configuration**: Properly configured to allow frontend communication
- **Repository Pattern**: Abstracts data access logic for better testability

### Frontend Development
- **Component Architecture**: Modular React components for each entity
- **State Management**: React hooks (useState, useEffect) for local state
- **Form Validation**: Client-side validation before API calls
- **Error Handling**: User-friendly error messages and loading states
- **Responsive Design**: CSS flexbox/grid for mobile-friendly layout

### Database Optimization
- **Indexing**: Primary keys automatically indexed for fast lookups
- **Foreign Keys**: Cascading rules prevent orphaned records
- **Normalization**: Third Normal Form (3NF) reduces redundancy
- **Query Optimization**: Dapper for efficient SQL execution without ORM overhead

## 🧪 Testing

### Manual Testing via Swagger
1. Navigate to `https://localhost:7110/swagger`
2. Expand any endpoint (e.g., `POST /api/Hotel`)
3. Click "Try it out"
4. Enter test data and execute
5. Verify 200/201 response codes

### Testing the UI
1. Open `http://localhost:5173`
2. Fill out the "Add Hotel" form
3. Submit and verify success message
4. Click "Load Bookings" to see data retrieval
5. Check SQL Server to confirm database updates

### Unit Testing (Future Enhancement)
- xUnit test projects for service layer
- Moq for mocking repositories
- Integration tests for API controllers

## 🚦 Future Enhancements

**Authentication & Authorization**
- [ ] JWT token-based authentication
- [ ] Role-based access control (Admin, Manager, Guest)
- [ ] Password hashing with bcrypt

**Advanced Features**
- [ ] Room availability search by date range
- [ ] Payment processing integration (Stripe/PayPal)
- [ ] Email confirmations for bookings
- [ ] PDF invoice generation
- [ ] Analytics dashboard with charts

**Technical Improvements**
- [ ] Entity Framework Core migration (currently using Dapper)
- [ ] Redis caching for frequently accessed data
- [ ] Docker containerization
- [ ] CI/CD pipeline with GitHub Actions
- [ ] Comprehensive unit & integration test suite

**UI/UX Enhancements**
- [ ] Date picker components for booking dates
- [ ] Room filtering and search functionality
- [ ] Mobile-responsive optimizations
- [ ] Dark mode theme

## 🐛 Troubleshooting

**Backend won't start?**
- Verify SQL Server is running
- Check connection string matches your server instance
- Ensure database exists with correct schema

**Frontend shows no data?**
- Confirm backend is running (Swagger accessible)
- Open browser DevTools (F12) → Console for errors
- Verify API URL in `App.jsx` matches backend port

**CORS errors?**
- Check `Program.cs` has CORS policy configured
- Ensure frontend origin is allowed

**Database connection fails?**
- Test connection in SSMS first
- Update `Server` name in connection string
- Enable TCP/IP in SQL Server Configuration Manager

## 📝 License

This project is available under the MIT License - see the [LICENSE](LICENSE) file for details.

## 👤 Author

**Immanuel Morris**  
Software Engineer | Full-Stack Developer

**Currently seeking**: Full-time Software Engineering opportunities | Spring 2026 graduate from California State University, San Bernardino

---

⭐ **If you find this project useful, please consider giving it a star!**

*Built with attention to software engineering best practices and production-ready architecture patterns.*
