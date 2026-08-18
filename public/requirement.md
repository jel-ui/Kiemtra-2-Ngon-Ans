# Yêu cầu triển khai

## 1. Phạm vi và nền tảng có sẵn

Source đã có:

- `ApiResponse` và `ResponseBuilder` làm response mẫu.
- JWT extension để cấu hình authentication.
- Global exception middleware.
- PostgreSQL và Entity Framework Core 8.

Phạm vi cần triển khai:

- Thiết kế các Entity và cấu hình quan hệ bằng Entity Framework Core.
- Tạo migration và áp dụng được migration vào PostgreSQL.
- Sử dụng Dependency Injection cho các business service.

## 2. Quy ước chung

- Tất cả khóa chính sử dụng `Guid` và không thay đổi sau khi tạo.

## 3. Thiết kế Database

### 3.1. User

Mỗi bản ghi đại diện cho một tài khoản trong hệ thống.

| Trường      | Kiểu dữ liệu                   | Bắt buộc |
| ----------- | ------------------------------ | -------- |
| `Id`        | `Guid`                         | Có       |
| `FirstName` | `string(100)`                  | Có       |
| `LastName`  | `string(100)`                  | Có       |
| `Email`     | `string` / PostgreSQL `citext` | Có       |
| `Role`      | `string(20)`                   | Có       |
| `IsDeleted` | `bool`                         | Có       |

Quy tắc nghiệp vụ:

- Một email chỉ thuộc tối đa một user có `IsDeleted = false`.
- User đã bị soft delete không được đăng nhập hoặc tạo dữ liệu nghiệp vụ mới.

### 3.2. Category

Mỗi bản ghi đại diện cho một danh mục. Category có thể có category cha.

| Trường     | Kiểu dữ liệu  | Bắt buộc |
| ---------- | ------------- | -------- |
| `Id`       | `Guid`        | Có       |
| `Name`     | `string(200)` | Có       |
| `ParentId` | `Guid?`       | Không    |

Quan hệ và quy tắc:

- `Category.ParentId` có quan hệ self-reference nhiều-một.
- Không cho phép `ParentId = Id`.

### 3.3. Product

Mỗi bản ghi đại diện cho một sản phẩm do seller sở hữu.

| Trường        | Kiểu dữ liệu    | Bắt buộc |
| ------------- | --------------- | -------- |
| `Id`          | `Guid`          | Có       |
| `UserId`      | `Guid`          | Có       |
| `Name`        | `string(200)`   | Có       |
| `Description` | `string?`       | Không    |
| `Price`       | `decimal(18,2)` | Có       |

Quan hệ và quy tắc:

- Một User có thể sở hữu nhiều Product.
- Chỉ User có `Role = seller` và `IsDeleted = false` mới được tạo Product.

### 3.4. ProductCategory

Bảng liên kết quan hệ nhiều-nhiều giữa Product và Category.

| Trường       | Kiểu dữ liệu | Bắt buộc |
| ------------ | ------------ | -------- |
| `Id`         | `Guid`       | Có       |
| `ProductId`  | `Guid`       | Có       |
| `CategoryId` | `Guid`       | Có       |

### 3.5. Order

Mỗi bản ghi đại diện cho một đơn hàng của user.

| Trường         | Kiểu dữ liệu    | Bắt buộc |
| -------------- | --------------- | -------- |
| `Id`           | `Guid`          | Có       |
| `UserId`       | `Guid`          | Có       |
| `Name`         | `string(200)`   | Có       |
| `Status`       | `string(20)`    | Có       |
| `TotalPrice`   | `decimal(18,2)` | Có       |
| `CreatedAtUtc` | `DateTime`      | Có       |

Quan hệ và quy tắc:

- Một User có thể có nhiều Order.
- `TotalPrice` phải được tính bằng tổng `UnitPrice * Quantity` của các OrderDetail.
- Order đã `cancelled` hoặc `completed` không được sửa OrderDetail.

### 3.6. OrderDetail

Mỗi bản ghi đại diện cho một sản phẩm trong Order.

| Trường        | Kiểu dữ liệu    | Bắt buộc |
| ------------- | --------------- | -------- |
| `Id`          | `Guid`          | Có       |
| `OrderId`     | `Guid`          | Có       |
| `ProductId`   | `Guid`          | Có       |
| `ProductName` | `string(200)`   | Có       |
| `UnitPrice`   | `decimal(18,2)` | Có       |
| `Quantity`    | `int`           | Có       |

Quan hệ và quy tắc:

- Một Order có nhiều OrderDetail.
- `ProductName` và `UnitPrice` là snapshot lịch sử, không thay đổi khi Product được cập nhật.

## 4. Dependency Injection

- Mỗi business service phải có interface riêng, ví dụ `IProductService`, `ICategoryService` và `IOrderService`.
- Business service được đăng ký với lifetime `Scoped`.
- Controller hoặc service khác nhận dependency qua constructor; không tự khởi tạo service bằng `new`.

## 6. Entity Framework Core và Migration

- Khai báo đầy đủ `DbSet<User>`, `DbSet<Category>`, `DbSet<Product>`, `DbSet<ProductCategory>`, `DbSet<Order>` và `DbSet<OrderDetail>` trong `AppDbContext`.

## 7. Sơ đồ ERD

```mermaid
erDiagram
    USER {
        Guid Id PK
        string FirstName "max 100"
        string LastName "max 100"
        citext Email
        string Role "max 20"
        bool IsDeleted
    }

    CATEGORY {
        Guid Id PK
        string Name "max 200"
        Guid ParentId FK "nullable"
    }

    PRODUCT {
        Guid Id PK
        Guid UserId FK
        string Name "max 200"
        string Description "nullable"
        decimal Price "18,2"
    }

    PRODUCT_CATEGORY {
        Guid Id PK
        Guid ProductId FK
        Guid CategoryId FK
    }

    ORDER {
        Guid Id PK
        Guid UserId FK
        string Name "max 200"
        string Status "max 20"
        decimal TotalPrice "18,2"
        DateTime CreatedAtUtc
    }

    ORDER_DETAIL {
        Guid Id PK
        Guid OrderId FK
        Guid ProductId FK
        string ProductName "max 200"
        decimal UnitPrice "18,2"
        int Quantity
    }

    USER ||--o{ PRODUCT : owns
    USER ||--o{ ORDER : places
    CATEGORY o|--o{ CATEGORY : parent_of
    PRODUCT ||--o{ PRODUCT_CATEGORY : categorized_by
    CATEGORY ||--o{ PRODUCT_CATEGORY : contains
    ORDER ||--o{ ORDER_DETAIL : contains
    PRODUCT ||--o{ ORDER_DETAIL : referenced_by
```

Ký hiệu quan hệ:

- `||`: đúng một.
- `o|`: không hoặc một.
- `o{`: không hoặc nhiều.

## 8. API

### 8.1. Quy ước chung

- Base path: `/api/v1`.
- Request và response sử dụng `application/json`.
- Endpoint yêu cầu đăng nhập phải có header `Authorization: Bearer <access_token>`.
- `UserId` được lấy từ JWT, không nhận từ request body.
- Tất cả response sử dụng cấu trúc `ApiResponse`:

```json
{
  "isSuccess": true,
  "message": "Mô tả kết quả",
  "data": {},
  "errors": null,
  "traceId": "request-trace-id",
  "timestampUtc": "2026-08-18T10:00:00Z"
}
```

Error response dùng chung:

```json
{
  "isSuccess": false,
  "message": "Mô tả lỗi",
  "data": null,
  "errors": {
    "fieldName": ["Nội dung lỗi"]
  },
  "traceId": "request-trace-id",
  "timestampUtc": "2026-08-18T10:00:00Z"
}
```

### 8.2. Đăng ký tài khoản

Tạo tài khoản mới với role `user` hoặc `seller`.

| Thuộc tính    | Giá trị                 |
| ------------- | ----------------------- |
| Method        | `POST`                  |
| Route         | `/api/v1/auth/register` |
| Authorization | Không yêu cầu           |

Header:

```http
Content-Type: application/json
```

Request body:

```json
{
  "firstName": "An",
  "lastName": "Nguyen",
  "email": "an@example.com",
  "password": "Password@123",
  "role": "user"
}
```

Quy tắc:

- `role` chỉ nhận `user` hoặc `seller`.
- Email không phân biệt chữ hoa/thường và không được trùng với user đang hoạt động.
- Mật khẩu phải được băm trước khi lưu và không được trả về response.

Success response — `201 Created`:

```json
{
  "isSuccess": true,
  "message": "Đăng ký tài khoản thành công",
  "data": {
    "id": "11111111-1111-1111-1111-111111111111",
    "firstName": "An",
    "lastName": "Nguyen",
    "email": "an@example.com",
    "role": "user"
  },
  "errors": null,
  "traceId": "request-trace-id",
  "timestampUtc": "2026-08-18T10:00:00Z"
}
```

Error response:

| Status            | Trường hợp                                                           |
| ----------------- | -------------------------------------------------------------------- |
| `400 Bad Request` | Body không hợp lệ, role không hợp lệ hoặc mật khẩu không đạt yêu cầu |
| `409 Conflict`    | Email đã được sử dụng                                                |

### 8.3. Đăng nhập

Xác thực tài khoản và trả về JWT access token.

| Thuộc tính    | Giá trị              |
| ------------- | -------------------- |
| Method        | `POST`               |
| Route         | `/api/v1/auth/login` |
| Authorization | Không yêu cầu        |

Header:

```http
Content-Type: application/json
```

Request body:

```json
{
  "email": "an@example.com",
  "password": "Password@123"
}
```

Success response — `200 OK`:

```json
{
  "isSuccess": true,
  "message": "Đăng nhập thành công",
  "data": {
    "tokenType": "Bearer",
    "accessToken": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
    "expiresInMinutes": 60,
    "user": {
      "id": "11111111-1111-1111-1111-111111111111",
      "firstName": "An",
      "lastName": "Nguyen",
      "email": "an@example.com",
      "role": "user"
    }
  },
  "errors": null,
  "traceId": "request-trace-id",
  "timestampUtc": "2026-08-18T10:00:00Z"
}
```

Error response:

| Status             | Trường hợp                                               |
| ------------------ | -------------------------------------------------------- |
| `400 Bad Request`  | Body không hợp lệ                                        |
| `401 Unauthorized` | Email hoặc mật khẩu không đúng, hoặc tài khoản đã bị xóa |

### 8.4. Seller tạo Product với Category

Tạo Product mới và liên kết Product với một hoặc nhiều Category.

| Thuộc tính    | Giá trị            |
| ------------- | ------------------ |
| Method        | `POST`             |
| Route         | `/api/v1/products` |
| Authorization | Chỉ role `seller`  |

Header:

```http
Authorization: Bearer <access_token>
Content-Type: application/json
```

Request body:

```json
{
  "name": "Khóa học ASP.NET Core",
  "description": "Khóa học xây dựng Web API với ASP.NET Core",
  "price": 499000,
  "categoryIds": [
    "22222222-2222-2222-2222-222222222222",
    "33333333-3333-3333-3333-333333333333"
  ]
}
```

Quy tắc:

- `UserId` của Product được lấy từ claim định danh trong JWT.
- `categoryIds` phải có ít nhất một phần tử và không được chứa ID trùng nhau.
- Tất cả Category phải tồn tại.
- Product và các ProductCategory phải được tạo trong cùng transaction.

Success response — `201 Created`:

```json
{
  "isSuccess": true,
  "message": "Tạo sản phẩm thành công",
  "data": {
    "id": "44444444-4444-4444-4444-444444444444",
    "userId": "55555555-5555-5555-5555-555555555555",
    "name": "Khóa học ASP.NET Core",
    "description": "Khóa học xây dựng Web API với ASP.NET Core",
    "price": 499000,
    "categoryIds": [
      "22222222-2222-2222-2222-222222222222",
      "33333333-3333-3333-3333-333333333333"
    ]
  },
  "errors": null,
  "traceId": "request-trace-id",
  "timestampUtc": "2026-08-18T10:00:00Z"
}
```

Error response:

| Status             | Trường hợp                                                     |
| ------------------ | -------------------------------------------------------------- |
| `400 Bad Request`  | Body không hợp lệ, giá âm hoặc danh sách Category không hợp lệ |
| `401 Unauthorized` | Thiếu token hoặc token không hợp lệ                            |
| `403 Forbidden`    | Tài khoản không có role `seller`                               |
| `404 Not Found`    | Có Category không tồn tại                                      |

### 8.5. Lấy danh sách Product

Lấy danh sách Product theo role của tài khoản đang đăng nhập.

| Thuộc tính    | Giá trị                               |
| ------------- | ------------------------------------- |
| Method        | `GET`                                 |
| Route         | `/api/v1/products?page=1&pageSize=20` |
| Authorization | Role `user` hoặc `seller`             |

Header:

```http
Authorization: Bearer <access_token>
```

Request body: Không có.

Sắp xếp tăng dần theo giá

Query parameters:

| Tên          | Kiểu     | Bắt buộc | Mặc định | Quy tắc          |
| ------------ | -------- | -------- | -------- | ---------------- |
| `page`       | `int`    | Không    | `1`      | Lớn hơn `0`      |
| `pageSize`   | `int`    | Không    | `20`     | Từ `1` đến `100` |
| `searchTerm` | `string` | Không    |          |                  |

Quy tắc phân quyền:

- Role `user`: xem tất cả Product.
- Role `seller`: chỉ xem Product có `UserId` bằng ID trong JWT.

Success response — `200 OK`:

```json
{
  "isSuccess": true,
  "message": "Lấy danh sách sản phẩm thành công",
  "data": {
    "items": [
      {
        "id": "44444444-4444-4444-4444-444444444444",
        "userId": "55555555-5555-5555-5555-555555555555",
        "name": "Khóa học ASP.NET Core",
        "description": "Khóa học xây dựng Web API với ASP.NET Core",
        "price": 499000,
        "categoryIds": ["22222222-2222-2222-2222-222222222222"]
      }
    ],
    "page": 1,
    "pageSize": 20,
    "totalItems": 1,
    "totalPages": 1
  },
  "errors": null,
  "traceId": "request-trace-id",
  "timestampUtc": "2026-08-18T10:00:00Z"
}
```

Error response:

| Status             | Trường hợp                          |
| ------------------ | ----------------------------------- |
| `400 Bad Request`  | Query parameter không hợp lệ        |
| `401 Unauthorized` | Thiếu token hoặc token không hợp lệ |
| `403 Forbidden`    | Role không được phép truy cập       |

### 8.6. User tạo Order với danh sách Product

Tạo Order và các OrderDetail từ danh sách Product do khách hàng chọn.

| Thuộc tính    | Giá trị          |
| ------------- | ---------------- |
| Method        | `POST`           |
| Route         | `/api/v1/orders` |
| Authorization | Chỉ role `user`  |

Header:

```http
Authorization: Bearer <access_token>
Content-Type: application/json
```

Request body:

```json
{
  "name": "Đơn hàng tháng 8",
  "items": [
    {
      "productId": "44444444-4444-4444-4444-444444444444",
      "quantity": 2
    },
    {
      "productId": "66666666-6666-6666-6666-666666666666",
      "quantity": 1
    }
  ]
}
```

Quy tắc:

- `UserId` của Order được lấy từ claim định danh trong JWT.
- `items` phải có ít nhất một phần tử.
- `quantity` phải lớn hơn `0` và mỗi Product chỉ xuất hiện một lần.
- Tất cả Product phải tồn tại.
- Client không gửi `ProductName`, `UnitPrice`, `TotalPrice` hoặc `Status`.
- Server lấy tên và giá hiện tại của Product để tạo snapshot cho OrderDetail.
- Server tính `TotalPrice` bằng tổng `UnitPrice * Quantity`.
- Status ban đầu của Order là `pending`.
- Order và toàn bộ OrderDetail phải được tạo trong cùng transaction.

Success response — `201 Created`:

```json
{
  "isSuccess": true,
  "message": "Tạo đơn hàng thành công",
  "data": {
    "id": "77777777-7777-7777-7777-777777777777",
    "userId": "11111111-1111-1111-1111-111111111111",
    "name": "Đơn hàng tháng 8",
    "status": "pending",
    "totalPrice": 1197000,
    "createdAtUtc": "2026-08-18T10:00:00Z",
    "items": [
      {
        "id": "88888888-8888-8888-8888-888888888888",
        "productId": "44444444-4444-4444-4444-444444444444",
        "productName": "Khóa học ASP.NET Core",
        "unitPrice": 499000,
        "quantity": 2
      },
      {
        "id": "99999999-9999-9999-9999-999999999999",
        "productId": "66666666-6666-6666-6666-666666666666",
        "productName": "Khóa học PostgreSQL",
        "unitPrice": 199000,
        "quantity": 1
      }
    ]
  },
  "errors": null,
  "traceId": "request-trace-id",
  "timestampUtc": "2026-08-18T10:00:00Z"
}
```

Error response:

| Status             | Trường hợp                                         |
| ------------------ | -------------------------------------------------- |
| `400 Bad Request`  | Body, quantity hoặc danh sách Product không hợp lệ |
| `401 Unauthorized` | Thiếu token hoặc token không hợp lệ                |
| `403 Forbidden`    | Tài khoản không có role `user`                     |
| `404 Not Found`    | Có Product không tồn tại                           |
