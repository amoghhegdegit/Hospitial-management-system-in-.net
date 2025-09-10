# 🏥 Hospital Management System

A comprehensive, modern hospital management system built with ASP.NET Core MVC, featuring real-time updates, dark mode, and advanced patient care management.

## ✨ Features

### 🎨 Modern UI & Design
- **Bootstrap 5** with custom CSS variables
- **Dark Mode** toggle with persistent theme selection
- **Responsive Design** optimized for mobile and desktop
- **Modern Color Scheme** with smooth transitions

### 📊 Dashboard & Analytics
- **Interactive Dashboard** with statistics cards
- **Real-time Charts** for appointments, patients, and departments
- **Quick Action Buttons** for common tasks
- **Data Visualization** with Chart.js integration

### 🔍 Advanced Search & Filtering
- **Global Search** across all modules
- **Advanced Filters** for precise data retrieval
- **Real-time Search Results** with instant feedback

### 📅 Appointment Management
- **Drag & Drop Scheduling** with interactive calendar
- **Real-time Updates** using SignalR
- **Appointment Types** (Consultation, Follow-up, Emergency)
- **Doctor Availability** management

### 👥 Patient Management
- **Complete Patient Profiles** with medical history
- **Photo Upload** for patient identification
- **Document Management** for medical records
- **Patient Registration** with comprehensive forms

### 👨‍⚕️ Doctor & Staff Management
- **Doctor Profiles** with specializations and schedules
- **Staff Management** with role-based access
- **Department Organization** with hierarchical structure

### 🔔 Notification System
- **Real-time Notifications** for appointments and alerts
- **SignalR Integration** for live updates
- **Notification Center** with unread indicators

### 📄 Export & Reporting
- **PDF Export** for reports and documents
- **Excel Export** for data analysis
- **Comprehensive Reports** across all modules

### 📁 Document Management
- **Secure File Upload** with validation
- **Document Storage** for patient records
- **File Type Restrictions** for security
- **Download & View** capabilities

## 🛠️ Technology Stack

- **Backend**: ASP.NET Core 8.0 MVC
- **Database**: Entity Framework Core with SQL Server
- **Frontend**: Bootstrap 5, jQuery, Chart.js
- **Real-time**: SignalR for live updates
- **Authentication**: ASP.NET Core Identity
- **File Storage**: Local file system with validation

## 🚀 Getting Started

### Prerequisites

- .NET 8.0 SDK
- SQL Server (LocalDB or full instance)
- Visual Studio 2022 or VS Code

### Installation

1. **Clone the repository**
   ```bash
   git clone https://github.com/yourusername/hospital-management-system.git
   cd hospital-management-system
   ```

2. **Restore packages**
   ```bash
   dotnet restore
   ```

3. **Update database connection string**
   - Edit `appsettings.json`
   - Update the `DefaultConnection` string

4. **Run database migrations**
   ```bash
   dotnet ef database update
   ```

5. **Run the application**
   ```bash
   dotnet run
   ```

6. **Access the application**
   - Open your browser and navigate to `https://localhost:5245`
   - Default admin credentials will be seeded automatically

## 👤 Default Users

The system comes with pre-seeded users for testing:

- **Admin**: admin@hospital.com / Admin123!
- **Doctor**: doctor@hospital.com / Doctor123!
- **Receptionist**: receptionist@hospital.com / Receptionist123!
- **Nurse**: nurse@hospital.com / Nurse123!

## 📱 Usage

### Dashboard
- View real-time statistics and charts
- Quick access to common actions
- Monitor system activity

### Patient Management
- Register new patients with comprehensive forms
- Upload patient photos and documents
- View complete medical history
- Schedule appointments

### Appointment Scheduling
- Use the interactive calendar for drag-and-drop scheduling
- View doctor availability
- Manage appointment types and status

### Dark Mode
- Click the moon/sun icon in the navigation bar
- Theme preference is automatically saved
- All components adapt to the selected theme

## 🏗️ Project Structure

```
HospitalManagement/
├── Controllers/          # MVC Controllers
├── Models/              # Data Models
├── Views/               # Razor Views
├── Services/            # Business Logic Services
├── Data/                # Database Context
├── Hubs/                # SignalR Hubs
├── Migrations/          # EF Core Migrations
├── wwwroot/             # Static Files
│   ├── css/            # Stylesheets
│   ├── js/             # JavaScript Files
│   └── lib/            # Third-party Libraries
└── ViewModels/          # View Models
```

## 🔧 Configuration

### Database
- Configure connection string in `appsettings.json`
- Run migrations to set up the database schema

### File Upload
- Default upload directory: `wwwroot/uploads/`
- Supported file types: PDF, DOC, DOCX, JPG, PNG
- Maximum file size: 10MB

### SignalR
- Real-time notifications are enabled by default
- Configure connection settings in `Program.cs`

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit your changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to the branch (`git push origin feature/AmazingFeature`)
5. Open a Pull Request

## 📝 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## 🙏 Acknowledgments

- Bootstrap team for the excellent CSS framework
- Chart.js for beautiful data visualization
- SignalR for real-time communication
- Font Awesome for icons

## 📞 Support

For support and questions, please open an issue in the GitHub repository.

---

**Built with ❤️ using ASP.NET Core**