# 🧺 Laundrly (Laundry Management System)

<div align="center">

[![.NET Framework](https://img.shields.io/badge/.NET%20Framework-4.7.2-512BD4?style=for-the-badge&logo=dotnet)](https://dotnet.microsoft.com/)
[![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=c-sharp&logoColor=white)](https://docs.microsoft.com/en-us/dotnet/csharp/)
[![SQL Server](https://img.shields.io/badge/SQL%20Server-CC2927?style=for-the-badge&logo=microsoft-sql-server&logoColor=white)](https://www.microsoft.com/en-us/sql-server/)
[![Windows Forms](https://img.shields.io/badge/Windows%20Forms-0078D4?style=for-the-badge&logo=windows&logoColor=white)](https://docs.microsoft.com/en-us/dotnet/desktop/winforms/)

Sistem Manajemen Transaksi dan Layanan Laundry Berbasis Desktop

*Aplikasi desktop terintegrasi untuk mengelola operasional laundry (layanan kiloan/satuan dan paket prepaid) dengan tracking status transaksi secara real-time, manajemen karyawan, dan role-based access control*

[Dokumentasi](#dokumentasi) • [Instalasi](#instalasi) • [Fitur](#fitur-utama) • [Struktur](#struktur-project)

</div>

---

## Daftar Isi

- [Tentang Project](#tentang-project)
- [Fitur Utama](#fitur-utama)
- [Teknologi yang Digunakan](#teknologi-yang-digunakan)
- [Prasyarat](#prasyarat)
- [Instalasi](#instalasi)
- [Konfigurasi Database](#konfigurasi-database)
- [Cara Menjalankan](#cara-menjalankan)
- [UI Wireframes](#ui-wireframes)
- [Struktur Project](#struktur-project)
- [Dokumentasi Database](#dokumentasi-database)
- [Workflow Aplikasi](#workflow-aplikasi)
- [Kontak](#kontak)

---

## Tentang Project

**Laundrly** adalah aplikasi desktop Windows Forms yang dibangun untuk mendigitalisasi dan menyederhanakan manajemen operasional outlet laundry (Laundrly). Aplikasi ini memfasilitasi pencatatan transaksi drop-off (deposit), pembelian paket prepaid (prabayar), manajemen jenis layanan laundry (kiloan/satuan), serta pengelolaan data karyawan dengan sistem keamanan role-based access control yang robust.

### Latar Belakang

Project ini dikembangkan untuk meminimalkan human error pada pencatatan transaksi laundry konvensional, mempercepat pencarian data pakaian customer, dan mengoptimalkan monitoring performa outlet. Dengan dukungan .NET Framework dan SQL Server, aplikasi ini menyediakan platform yang cepat, aman, dan responsif bagi staf transaksi maupun pihak manajemen.

### Target Pengguna

| Laundress (Management Staff) | Cashier (Transaction Staff) |
|:---:|:---:|
| Kelola data karyawan | Input transaksi deposit laundry |
| Kelola master layanan | Input pembelian paket prepaid |
| Kelola master paket laundry | View transaksi & update status selesai |
| Monitoring operasional | Add new customer data |

---

## Fitur Utama

### Sistem Keamanan & Autentikasi
- **Login berbasis Role** - Autentikasi menggunakan Email dan Password dengan otorisasi otomatis berdasarkan Job ID.
- **Role-based Access Control** - Menu manajemen (Manage Employee, Manage Service, Manage Package) khusus untuk Laundress, sedangkan menu transaksi (Deposit, Prepaid Package, View Transaction) khusus untuk Cashier.

### Manajemen Sumber Daya (Management Area)
- **Manage Employee** - CRUD (Create, Read, Update, Delete) data karyawan lengkap dengan informasi personal, gaji, dan jabatan (Job).
- **Manage Service** - CRUD jenis layanan laundry lengkap dengan kategori, satuan unit (kg, meter, dll), tarif, dan estimasi waktu pengerjaan.
- **Manage Package** - CRUD paket promo prabayar (Prepaid) yang menggabungkan jenis layanan tertentu dengan kuota unit dan harga paket menarik.

### Manajemen Transaksi (Transaction Area)
- **Transaction Deposit** - Pencatatan drop-off cucian customer, penambahan customer baru secara cepat (Add Customer), pemilihan multi-layanan, serta opsi pembayaran menggunakan saldo paket prepaid (jika tersedia).
- **Transaction Prepaid Package** - Registrasi pembelian kuota paket prabayar oleh customer.
- **View Transaction** - Monitoring status seluruh transaksi, pencarian cepat, serta aksi penyelesaian item cucian secara detail (CompletedDateTime).

---

## Teknologi yang Digunakan

<div align="center">

### Core Technologies

[![C Sharp](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=c-sharp&logoColor=white)](https://docs.microsoft.com/en-us/dotnet/csharp/)
[![.NET Framework](https://img.shields.io/badge/.NET%20Framework-4.7.2-512BD4?style=for-the-badge&logo=dotnet)](https://dotnet.microsoft.com/)
[![Windows Forms](https://img.shields.io/badge/Windows%20Forms-0078D4?style=for-the-badge&logo=windows&logoColor=white)](https://docs.microsoft.com/en-us/dotnet/desktop/winforms/)

### Database & ORM

[![SQL Server](https://img.shields.io/badge/SQL%20Server-CC2927?style=for-the-badge&logo=microsoft-sql-server&logoColor=white)](https://www.microsoft.com/en-us/sql-server/)
[![LINQ to SQL](https://img.shields.io/badge/LINQ%20to%20SQL-512BD4?style=for-the-badge&logo=dotnet)](https://docs.microsoft.com/en-us/dotnet/framework/data/adonet/sql/linq/)

### Development Tools

[![Visual Studio](https://img.shields.io/badge/Visual%20Studio-5C2D91?style=for-the-badge&logo=visual-studio&logoColor=white)](https://visualstudio.microsoft.com/)
[![SQL Server Management Studio](https://img.shields.io/badge/SSMS-CC2927?style=for-the-badge&logo=microsoft-sql-server&logoColor=white)](https://docs.microsoft.com/en-us/sql/ssms/)

</div>

---

### Frontend
- **Windows Forms (WinForms)** - Desktop UI framework untuk aplikasi Windows desktop.
- **Data Binding & GridView Control** - Sinkronisasi data real-time dengan grid interaktif.

### Backend & Database
- **LINQ to SQL** - Object-relational mapping (ORM) untuk query database yang cepat dan type-safe.
- **SQL Server** - Database relasional enterprise untuk menyimpan data transaksi secara persisten.

#### Database Schema

![Database Diagram](wireframe/databaseDiagram.png)

**Entity Relationships:**
- Job → Employee (1:N)
- Customer → HeaderDeposit (1:N)
- Customer → PrepaidPackage (1:N)
- Employee → HeaderDeposit (1:N)
- Category → Service (1:N)
- Unit → Service (1:N)
- Service → Package (1:N)
- Service → DetailDeposit (1:N)
- Package → PrepaidPackage (1:N)
- HeaderDeposit → DetailDeposit (1:N)
- PrepaidPackage → DetailDeposit (1:N, opsional)

---

## UI Wireframes

### Login Form
Form autentikasi karyawan menggunakan Email dan Password.

![Login Form](wireframe/loginForm.png)

### Manage Employee Form
Menu administrasi manajemen data karyawan untuk Laundress.

![Manage Employee Form](wireframe/manageEmployeeForm.png)

### Manage Service Form
Menu untuk mengelola tipe layanan laundry, tarif per unit, serta estimasi pengerjaan.

![Manage Service Form](wireframe/manageServiceForm.png)

### Manage Package Form
Menu untuk mengkonfigurasi paket hemat prepaid (prabayar) laundry.

![Manage Package Form](wireframe/managePackageForm.png)

### Transaction Deposit Form
Menu utama kasir untuk menginput order laundry customer, memilih layanan, dan menentukan metode pembayaran.

![Transaction Deposit Form](wireframe/transactionDepositForm.png)

### Transaction Prepaid Package Form
Menu registrasi penjualan kuota paket laundry prabayar kepada customer.

![Transaction Prepaid Package Form](wireframe/transactionPrepaidPackageForm.png)

### View Transaction Form
Dashboard monitoring transaksi laundry beserta pencarian dan tombol penyelesaian item pengerjaan laundry.

![View Transaction Form](wireframe/viewTransactionForm.png)

---

## Prasyarat

Sebelum memulai, pastikan Anda telah menginstall:

### 1. Visual Studio 2019/2022 atau lebih baru
- Download dari [https://visualstudio.microsoft.com/](https://visualstudio.microsoft.com/)
- Pilih workload: **Desktop development with C#**

### 2. .NET Framework 4.7.2
- Tersedia pada instalasi Visual Studio 2019/2022

### 3. SQL Server 2016 atau lebih baru
- Download dari [https://www.microsoft.com/en-us/sql-server/sql-server-downloads](https://www.microsoft.com/en-us/sql-server/sql-server-downloads)
- Atau gunakan **SQL Server Express**

### 4. SQL Server Management Studio (SSMS)
- Download dari [https://docs.microsoft.com/en-us/sql/ssms/download-sql-server-management-studio-ssms](https://docs.microsoft.com/en-us/sql/ssms/download-sql-server-management-studio-ssms)

---

## Instalasi

### 1. Clone Repository

```bash
git clone https://github.com/username/Laundrly.git
cd Laundrly
```

### 2. Open Project di Visual Studio

1. Buka **Visual Studio**
2. Pilih **File → Open → Project/Solution**
3. Buka file `Laundrly.sln`
4. Tunggu Visual Studio memproses project

### 3. Restore Solution

```bash
# Right-click pada Solution → Restore NuGet Packages
# atau gunakan Package Manager Console:
Update-Package -Reinstall
```

---

## Konfigurasi Database

### 1. Setup Database Connection

Edit file `App.config` di dalam folder `Laundrly/` dan sesuaikan connection string SQL Server Anda:

```xml
<?xml version="1.0" encoding="utf-8" ?>
<configuration>
    <configSections>
    </configSections>
    <connectionStrings>
        <add name="Laundrly.Properties.Settings.LaundrlyDbConnectionString"
            connectionString="Data Source=YourDbNameHere;Initial Catalog=LaundrlyDb;Integrated Security=True;TrustServerCertificate=True"
            providerName="System.Data.SqlClient" />
    </connectionStrings>
    <startup> 
        <supportedRuntime version="v4.0" sku=".NETFramework,Version=v4.7.2" />
    </startup>
</configuration>
```

### 2. Configuring App.config

Update connection string di `App.config` agar sesuai dengan instance SQL Server Anda. Berikut panduan konfigurasi:

![App.config Configuration Guide](https://res.cloudinary.com/dxztacmkj/image/upload/v1781501974/AppConfig_pccqek.png)

**Parameter Connection String:**

| Parameter | Deskripsi | Contoh |
|-----------|-----------|---------|
| `Data Source` | Nama/lokasi SQL Server instance | `localhost` atau `DESKTOP-ABC\SQLEXPRESS` |
| `Initial Catalog` | Nama database | `LaundrlyDb` |
| `Integrated Security` | Gunakan Windows Authentication | `True` (recommended) |
| `User ID` | Username SQL Server (jika tidak menggunakan Windows Auth) | `sa` |
| `Password` | Password SQL Server | `YourPassword` |

**Connection String Examples:**

```xml
<!-- Windows Authentication (Recommended) -->
Data Source=localhost;Initial Catalog=LaundrlyDb;Integrated Security=True;TrustServerCertificate=True

<!-- SQL Server Authentication -->
Data Source=DESKTOP-ABC\SQLEXPRESS;Initial Catalog=LaundrlyDb;User ID=sa;Password=YourPassword;TrustServerCertificate=True

<!-- Remote Server -->
Data Source=192.168.1.100,1433;Initial Catalog=LaundrlyDb;User ID=sa;Password=YourPassword;TrustServerCertificate=True
```

### 3. Database Setup dengan Script

1. Buka **SQL Server Management Studio (SSMS)**
2. Buat koneksi ke SQL Server Anda
3. Buka file `DbLaundrly.sql` (File → Open → Query File)
4. Jalankan script (tekan F5 atau Execute)

```sql
-- Script akan:
--  Membuat database 'LaundrlyDb' jika belum ada
--  Membuat semua tabel dan relasi antar tabel (relationships)
--  Memasukkan data seed / sampel (Customers, Employees, Jobs, Services, dll)
```

---

## Cara Menjalankan

### 1. Build Solution

```
Visual Studio:
1. Menu → Build → Build Solution
   atau tekan: Ctrl + Shift + B
```

### 2. Run Application

```
Visual Studio:
1. Tekan F5 atau Click "Start Debugging"
   atau Menu → Debug → Start Debugging

Shortcut: F5
```

### 3. Login ke Aplikasi

Gunakan akun sample berikut (dari seed data):

**Cashier Account (Transaction Staff):**
- Email: `adefrain0@diigo.com`
- Password: `fkuXmGlww`

**Laundress Account (Management Staff):**
- Email: `pde1@ehow.com`
- Password: `PPtnCadt`

---

## Struktur Project

```
Laundrly/
│
├── Laundrly.sln                    # Solution file
├── DbLaundrly.sql                  # Database initialization script
│
├── Laundrly/                       # Folder Project Utama
│   ├── App.config                  # Konfigurasi aplikasi & connection string
│   ├── Program.cs                  # Entry point aplikasi
│   ├── Class.cs                    # Helper class untuk user session state
│   ├── Laundrly.csproj             # Project file
│   │
│   ├── Properties/
│   │   ├── AssemblyInfo.cs         # Assembly metadata
│   │   ├── Resources.resx          # Resource files
│   │   ├── Resources.Designer.cs   # Auto-generated
│   │   ├── Settings.settings       # Application settings
│   │   └── Settings.Designer.cs    # Auto-generated
│   │
│   ├── DataClasses.dbml            # LINQ to SQL mapping
│   ├── DataClasses.designer.cs     # Auto-generated LINQ classes
│   ├── DataClasses.dbml.layout     # DBML layout
│   │
│   ├── Form1.cs                    # Login Form UI & Logic
│   ├── Form2.cs                    # Main Form Dashboard MDI UI & Logic
│   ├── Form3.cs                    # Manage Employee UI & Logic
│   ├── Form4.cs                    # Manage Service UI & Logic
│   ├── Form5.cs                    # Manage Package UI & Logic
│   ├── Form6.cs                    # Add Customer UI & Logic
│   ├── Form7.cs                    # Transaction Deposit UI & Logic
│   ├── Form8.cs                    # Transaction Prepaid Package UI & Logic
│   ├── Form9.cs                    # View Transaction UI & Logic
│   ├── Form*.Designer.cs / resx    # File visual designer & resources form
│   │
│   ├── bin/
│   │   └── Debug/                  # Output build executable
│   │       └── Laundrly.exe
│   │
│   └── obj/
│       └── Debug/                  # Build artifacts intermediate
│
├── wireframe/                      # Dokumentasi UI & Database Diagram
└── README.md                       # Dokumentasi project ini
```

### Penjelasan Form Utama

| Form | Fungsi |
|------|--------|
| **Form1** | Form Login: validasi login email & password |
| **Form2** | Dashboard Utama MDI: navigasi menu berdasar role |
| **Form3** | CRUD Karyawan (Manage Employee) |
| **Form4** | CRUD Jenis Layanan Laundry (Manage Service) |
| **Form5** | CRUD Paket Promo Prepaid (Manage Package) |
| **Form6** | Tambah Customer Baru (Add Customer) |
| **Form7** | Transaksi Deposit Laundry Pakaian |
| **Form8** | Transaksi Pembelian Paket Prabayar (Prepaid Package) |
| **Form9** | View & Update Status Pengerjaan (View Transaction) |

---

## Dokumentasi Database

### Database Schema Overview

```
Laundrly Database
│
├── Job
│   ├── Id (PK)
│   └── Name (Cashier/Laundress)
│
├── Employee
│   ├── Id (PK)
│   ├── Password
│   ├── Name
│   ├── Email
│   ├── Address
│   ├── PhoneNumber
│   ├── DateofBirth
│   ├── IdJob (FK → Job)
│   └── Salary
│
├── Customer
│   ├── Id (PK)
│   ├── Name
│   ├── PhoneNumber
│   └── Address
│
├── Category
│   ├── Id (PK)
│   └── Name
│
├── Unit
│   ├── Id (PK)
│   └── Name
│
├── Service
│   ├── Id (PK)
│   ├── Name
│   ├── IdCategory (FK → Category)
│   ├── IdUnit (FK → Unit)
│   ├── PriceUnit
│   └── EstimationDuration
│
├── Package
│   ├── Id (PK)
│   ├── IdService (FK → Service)
│   ├── TotalUnit
│   └── Price
│
├── PrepaidPackage
│   ├── Id (PK)
│   ├── IdCustomer (FK → Customer)
│   ├── IdPackage (FK → Package)
│   ├── Price
│   ├── StartDateTime
│   └── CompletedDateTime
│
├── HeaderDeposit
│   ├── Id (PK)
│   ├── IdCustomer (FK → Customer)
│   ├── IdEmployee (FK → Employee)
│   ├── TransactionDateTime
│   └── CompleteEstimationDateTime
│
└── DetailDeposit
    ├── Id (PK)
    ├── IdDeposit (FK → HeaderDeposit)
    ├── IdService (FK → Service)
    ├── IdPrepaidPackage (FK → PrepaidPackage, Nullable)
    ├── PriceUnit
    ├── TotalUnit
    └── CompletedDateTime
```

### Entity Relationships

- **One-to-Many Relationships:**
  - `Job` → `Employee` (1:N)
  - `Customer` → `HeaderDeposit` (1:N)
  - `Customer` → `PrepaidPackage` (1:N)
  - `Employee` → `HeaderDeposit` (1:N)
  - `Category` → `Service` (1:N)
  - `Unit` → `Service` (1:N)
  - `Service` → `Package` (1:N)
  - `Service` → `DetailDeposit` (1:N)
  - `Package` → `PrepaidPackage` (1:N)
  - `HeaderDeposit` → `DetailDeposit` (1:N)
  - `PrepaidPackage` → `DetailDeposit` (1:N, opsional)

---

## Workflow Aplikasi

### Login Flow
```
┌─────────────┐
│ Start App   │
└──────┬──────┘
       │
       ▼
┌──────────────────┐      ┌─────────────┐
│ Show Login Form  │──→───│ Valid User? │
└──────┬───────────┘      └──────┬──────┘
       │                         │
       │ Yes                     │ No
       ▼                         ▼
  ┌─────────────────┐    ┌────────────────┐
  │ Check Role      │    │ Show Error Msg │
  └────────┬────────┘    └──────┬─────────┘
           │                    │
      ┌────┴─────┬──────┐       │
      │           │      │      │
   Cashier    Laundress Others  Back to
      │           │      │      Login
      ▼           ▼      ▼      ▼
  Transaction Manage   Error
  Dashboard   Dashboard
```

### Transaction Deposit Flow
```
Start Deposit
       │
       ▼
Select / Add Customer
       │
       ▼
Add Services (Select Service, Total Unit)
       │
       ▼
Check Prepaid Package Balance
       │
   ┌───┴────────────────┐
   ▼                    ▼
Active Package      No Package
(Use Prepaid quota) (Standard Payment)
   │                    │
   ▼                    ▼
Reduce Package       Calculate Price
Quota Remaining      (PriceUnit * TotalUnit)
   │                    │
   └─────┬──────────────┘
         │
         ▼
Calculate Complete Estimation Date
(Longest Service Duration)
         │
         ▼
Submit Transaction (Header & Detail Deposit)
         │
         ▼
Success & Print Invoice
```

---

## Kontak

<div align="center">

### Let's Connect!

**Abby Dahlan Havizh**

[![Email](https://img.shields.io/badge/Email-D14836?style=for-the-badge&logo=gmail&logoColor=white)](mailto:abby11dahlan@gmail.com)
[![Instagram](https://img.shields.io/badge/Instagram-E4405F?style=for-the-badge&logo=instagram&logoColor=white)](https://www.instagram.com/abayy_____________/)
[![GitHub](https://img.shields.io/badge/GitHub-100000?style=for-the-badge&logo=github&logoColor=white)](https://github.com/abayDahln)

---

### Support This Project

<table>
<tr>
<td align="center">
  Star this repo
</td>
<td align="center">
  Share with others
</td>
<td align="center">
  Report issues
</td>
<td align="center">
  Suggest features
</td>
</tr>
</table>

---

<img src="https://img.icons8.com/fluency/48/000000/code.png"/> **Made with ❤ by Abby Dahlan Havizh** <img src="https://img.icons8.com/fluency/48/000000/code.png"/>

*Building digital solutions for laundry management excellence*

**If this project helps you, please give it a star!**

</div>
