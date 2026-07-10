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

## Capstone Inventory Backlog

Project hiện tại là nền tảng Product API. Backlog dưới đây là kế hoạch mở rộng thành Inventory Management System.

### Done

| ID  | Module        | Item                        | Priority |
| --- | ------------- | --------------------------- | -------- |
| D01 | Auth          | Register/Login              | High     |
| D02 | Auth          | JWT access token            | High     |
| D03 | Auth          | Refresh token               | High     |
| D04 | Auth          | Logout revoke refresh token | Medium   |
| D05 | Authorization | Role Admin/Staff/User       | High     |
| D06 | Product       | CRUD Product                | High     |
| D07 | Category      | CRUD Category               | High     |
| D08 | Testing       | Postman collection          | Medium   |
| D09 | Docs          | README setup/run            | Low      |

### Next Backlog

| ID  | Module      | Item                                  | Priority | Note                                   |
| --- | ----------- | ------------------------------------- | -------- | -------------------------------------- |
| B01 | Warehouse   | CRUD Warehouse                        | High     | Quản lý kho hàng                    |
| B02 | Inventory   | InventoryStock entity                 | High     | Lưu tồn kho theo Product + Warehouse |
| B03 | Inventory   | GET stock by product                  | High     | Xem tồn kho của 1 sản phẩm         |
| B04 | Inventory   | GET stock by warehouse                | High     | Xem tồn kho trong 1 kho               |
| B05 | Stock In    | Create stock-in receipt               | High     | Phiếu nhập kho                       |
| B06 | Stock In    | Increase stock quantity               | High     | Cộng tồn kho sau khi nhập           |
| B07 | Stock Out   | Create stock-out receipt              | High     | Phiếu xuất kho                       |
| B08 | Stock Out   | Validate available stock              | High     | Không cho xuất quá tồn             |
| B09 | Stock Out   | Decrease stock quantity               | High     | Trừ tồn kho sau khi xuất            |
| B10 | Transaction | Stock transaction history             | Medium   | Lịch sử nhập/xuất/điều chỉnh    |
| B11 | Report      | Low stock report                      | Medium   | Danh sách sản phẩm sắp hết hàng  |
| B12 | Report      | Stock movement report                 | Medium   | Báo cáo nhập/xuất theo ngày       |
| B13 | Security    | Hash refresh token in database        | Medium   | Không lưu refresh token raw          |
| B14 | Security    | Track IP/User-Agent for refresh token | Low      | Theo dõi thiết bị đăng nhập      |
| B15 | Testing     | Postman tests for Inventory flows     | Medium   | Test nhập/xuất/tồn kho              |

### Suggested Entities

| Entity               | Purpose                                  |
| -------------------- | ---------------------------------------- |
| `Warehouse`        | Thông tin kho                           |
| `InventoryStock`   | Số lượng tồn theo sản phẩm và kho |
| `StockIn`          | Phiếu nhập kho                         |
| `StockInItem`      | Chi tiết sản phẩm trong phiếu nhập  |
| `StockOut`         | Phiếu xuất kho                         |
| `StockOutItem`     | Chi tiết sản phẩm trong phiếu xuất  |
| `StockTransaction` | Lịch sử biến động tồn kho          |

Video flow token 

![1783661972078](image/README/1783661972078.mp4)
