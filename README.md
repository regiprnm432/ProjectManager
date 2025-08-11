# ProjectManager.Api

REST API **Manajemen Proyek Multi-User** dibangun dengan **ASP.NET Core 8**, **EF Core**, **SQLite**, dan **JWT**. Mendukung:

- Register & Login (JWT)
- User membuat project sendiri
- Owner mengundang member ke project
- Akses data dibatasi hanya untuk owner/member
- Task Kanban (todo / in-progress / done) + assignee (harus member project)

## Tech Stack

- **Runtime**: .NET 8 (ASP.NET Core Web API)
- **ORM**: EF Core
- **DB**: SQLite (file `project_manager.db`)
- **Auth**: JWT Bearer
- **Docs**: Swagger (OpenAPI)

## Struktur Proyek

```
ProjectManager.Api/
├─ Program.cs
├─ appsettings.Development.json
├─ Data/
│  └─ AppDbContext.cs
├─ Models/
│  ├─ Entities/
│  │  ├─ User.cs
│  │  ├─ Project.cs
│  │  ├─ ProjectMember.cs
│  │  ├─ TaskItem.cs
│  │  └─ Enums/
│  │     └─ TaskStatus.cs
│  └─ Dtos/
│     ├─ AuthDtos.cs
│     ├─ ProjectDtos.cs
│     └─ TaskDtos.cs
├─ Auth/
│  ├─ JwtTokenService.cs
│  └─ CurrentUser.cs
└─ Controllers/
   ├─ AuthController.cs
   ├─ UsersController.cs
   ├─ ProjectsController.cs
   └─ TasksController.cs
```

---

## Prasyarat

- **.NET 8 SDK**
- (Opsional) **dotnet-ef** tool untuk migrasi:
  ```bash
  dotnet tool install --global dotnet-ef
  ```

---

## Konfigurasi

### `appsettings.Development.json`

Pastikan file ini ada di root project. Ganti **Key** dengan secret yang kuat (≥ 64 chars).

```json
{
  "ConnectionStrings": {
    "Default": "Data Source=project_manager.db"
  },
  "Jwt": {
    "Issuer": "ProjectManager",
    "Audience": "ProjectManagerClient",
    "Key": "3a6b9f6fefc94b19b4c1e9b6b0a7f5d24cbd96387c6e4012b8f648fabc2d9159b4c2e77af32145e1c95b8f6a3c719e4a"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Information"
    }
  },
  "AllowedHosts": "*"
}
```

> Generate key sendiri (opsional):
>
> ```bash
> openssl rand -hex 64
> ```

---

## Setup & Menjalankan

```bash
# 1) Restore dependency
dotnet restore

# 2) (Pertama kali) Buat DB dari migrasi
# Jika folder Migrations sudah ada:
dotnet ef database update
# Jika belum ada migrasi:
# dotnet ef migrations add Init && dotnet ef database update

# 3) Jalankan API
dotnet run
```

Buka Swagger:

- HTTPS: `https://localhost:5001/swagger`
- HTTP : `http://localhost:5000/swagger`

---

## Cara Auth di Swagger

1. `POST /api/auth/register` atau `POST /api/auth/login`  
   Contoh body login:

   ```json
   {
     "email": "user@example.com",
     "password": "yourpassword"
   }
   ```

   Simpan nilai `token` dari respons.

2. Klik tombol **Authorize** (ikon gembok) di kanan atas Swagger.

3. Masukkan:

   ```
   Bearer <JWT-TOKEN-KAMU>
   ```

4. Klik **Authorize** → **Close**.  
   Semua endpoint bertanda kunci akan otomatis memakai header `Authorization: Bearer ...`.

---

## Endpoint Utama (ringkas)

- **Auth**
  - `POST /api/auth/register`
  - `POST /api/auth/login`
- **Users**
  - `GET /api/users/me`
  - `PUT /api/users/me` (ubah nama)
- **Projects** _(proteksi: owner/member)_
  - `POST /api/projects` (owner otomatis jadi member)
  - `GET /api/projects` (list project milik/diikuti)
  - `GET /api/projects/{projectId}`
  - `PUT /api/projects/{projectId}` _(owner only)_
  - `DELETE /api/projects/{projectId}` _(owner only)_
  - **Members**
    - `POST /api/projects/{projectId}/members` _(owner only)_
    - `GET /api/projects/{projectId}/members`
    - `DELETE /api/projects/{projectId}/members/{userId}` _(owner only)_
- **Tasks** _(proteksi: owner/member)_
  - `GET /api/projects/{projectId}/tasks`
  - `POST /api/projects/{projectId}/tasks`
  - `GET /api/projects/{projectId}/tasks/{taskId}`
  - `PUT /api/projects/{projectId}/tasks/{taskId}`
  - `DELETE /api/projects/{projectId}/tasks/{taskId}`

---
