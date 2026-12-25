# Website bán phim – ASP.NET Core MVC

Bài thực hành cá nhân môn Phát triển ứng dụng thương mại điện tử.
Sinh viên: Mai Hải Sơn – MSSV 87243020286 – Lớp 26C3INF50902701

## Mục tiêu
Website bán đĩa phim đặt trước: quản lý phim và thể loại, giỏ hàng, đặt hàng. Tên phim và ảnh bìa là nội dung giả tưởng.

## Công nghệ
- ASP.NET Core MVC (.NET 10), C#, Razor, Bootstrap 5
- Entity Framework Core 10, SQL Server (Somee hoặc cài trên máy)
- ASP.NET Core Identity (đăng ký, đăng nhập)
- Session và Newtonsoft.Json (giỏ hàng), SMTP Gmail (email xác nhận)

## Chức năng
- Thêm, xem, sửa, xóa phim và thể loại; kiểm tra dữ liệu nhập
- Upload ảnh phim, có ảnh mặc định; sửa phim mà không chọn ảnh mới thì giữ ảnh cũ
- Giỏ hàng: bấm **Mua** nhiều lần để tăng số lượng, xóa sản phẩm, tính tổng tiền
- Checkout: kiểm tra thông tin giao hàng, lưu đơn vào CSDL, gửi email

## Cấu trúc thư mục
```
ASP-CORE/
├── README.md
├── SourceCode/87243020286_MaiHaiSon/
│   ├── Controllers/   MoviesController, GenresController, HomeController
│   ├── Models/        Movie, Genre, HoaDon, ChiTietHoaDon, ShippingDetail
│   ├── Views/         giao diện Razor
│   ├── Data/          ApplicationDbContext
│   ├── Migrations/    InitialCreate, Movie, HoaDon, Shipping
│   ├── Validation/    kiểm tra ngày phát hành và thể loại
│   ├── Extension/     Session, gửi email
│   └── wwwroot/       css, js, images
└── Report/            báo cáo Word và ảnh minh chứng
```

## Cấu hình
Cần có [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) và SQL Server.

`appsettings.json` không có trong repository vì chứa mật khẩu. Tạo file này từ file mẫu (PowerShell):

```powershell
cd ASP-CORE/SourceCode/87243020286_MaiHaiSon
Copy-Item appsettings.example.json appsettings.json
```

Mở `appsettings.json` và sửa:
- `DefaultConnection`: connection string của bạn. Với SQL Server trên máy: `Server=localhost;Database=PTUDW_87243020286;Trusted_Connection=True;TrustServerCertificate=True`
- `Email`: địa chỉ Gmail và App Password. Nếu để nguyên giá trị mẫu, đơn hàng vẫn được lưu nhưng không gửi được email.

## Chạy ứng dụng
```powershell
dotnet tool install --global dotnet-ef --version 10.0.*
dotnet restore
dotnet ef database update
dotnet dev-certs https --trust
dotnet run --launch-profile https
```
Mở địa chỉ ở dòng `Now listening on`. CSDL mới chưa có dữ liệu: tạo thể loại ở `/Genres` trước, rồi thêm phim ở `/Movies/Create` (ô **Thể loại** nhập ID, xem ID ở cuối địa chỉ khi bấm **Edit** trong `/Genres`; ngày phát hành phải ở tương lai).

## Giới hạn
- Trang quản lý chưa phân quyền, ai mở web cũng sửa được phim.
- Thông tin giao hàng chưa liên kết khóa ngoại với hóa đơn.
