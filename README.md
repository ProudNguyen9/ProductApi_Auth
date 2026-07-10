# ProductApi Advanced

ASP.NET Core Web API cho sản phẩm, danh mục và xác thực JWT.

## Stack

- .NET 9
- ASP.NET Core
- Entity Framework Core
- PostgreSQL
- JWT Bearer Authentication

## Setup

```powershell
dotnet restore
```

Cập nhật connection string trong `appsettings.json`:

```json
"DefaultConnection": "Host=localhost;Port=5432;Database=Product_API_Advance;Username=postgres;Password=123456"
```

Cập nhật JWT key trong `appsettings.json`:

```json
"Jwt": {
  "Key": "your-long-secret-key",
  "Issuer": "ProductApiAdvanced",
  "Audience": "ProductApiAdvancedClient",
  "ExpiresInMinutes": 5
}
```

## Database

```powershell
dotnet ef database update
```

## Run

```powershell
dotnet run
```

Swagger:

```text
https://localhost:{port}/swagger
```

## Auth endpoints

```http
POST /api/auth/register
POST /api/auth/login
GET  /api/auth/me
```

Login body:

```json
{
  "email": "user@gmail.com",
  "password": "123456"
}
```

Protected request header:

```http
Authorization: Bearer <accessToken>
```

## Build

```powershell
dotnet build
```

![1783650164133](image/README/1783650164133.png)


## Security Notes

- Không commit `appsettings.Development.json` nếu chứa JWT Secret hoặc chuỗi kết nối Database.
- JWT Secret chỉ dùng cho môi trường phát triển. Khi triển khai thực tế nên lưu bằng Environment Variables hoặc Secret Manager.
- Password được băm bằng SHA256 trước khi lưu vào Database. (Nếu làm dự án thực tế nên dùng BCrypt hoặc ASP.NET Core Identity PasswordHasher thay vì SHA256.)
- Access Token có thời gian sống ngắn (ví dụ: 15 phút).
- Refresh Token được lưu trong Database và bị thu hồi (revoke) khi tạo Refresh Token mới.
- API yêu cầu xác thực sử dụng `Authorization: Bearer <access_token>`.
- Không lưu thông tin nhạy cảm (password, secret key...) trong JWT Payload.
- Luôn sử dụng HTTPS khi triển khai để tránh bị đánh cắp token.
