# Rót Trà

**Sinh viên:** Nguyễn Quỳnh Trang Thy  
**MSSV:** 2311558779

Website bán trà sữa bằng ASP.NET MVC 5, .NET Framework 4.8, Entity Framework 6, LINQ, ADO.NET và SQL Server. Hệ thống lưu đơn và hóa đơn vào SQL Server, với thanh toán mô phỏng.

## Chạy trên máy

1. Mở SSMS và kết nối SQL Server mặc định tại **localhost** bằng **Windows Authentication**.
2. Chạy toàn bộ `Database/2311558779.sql`. Script tạo database `2311558779` và dữ liệu mẫu gồm 9 món, 6 topping.
3. Mở `RotTra.sln` trong Visual Studio có workload ASP.NET and web development và bộ phát triển .NET Framework 4.8. Khôi phục NuGet nếu được hỏi. Chọn IIS Express và nhấn Ctrl+F5 để vào http://localhost:5316/.
4. Chọn một món, topping và số ly. Từ giỏ hàng chọn **Thanh toán**, đăng nhập hoặc tạo tài khoản thử, rồi xác nhận đơn mô phỏng. Hóa đơn có thể mở lại qua **Đơn của tôi**.

Khi chấm, chạy script một lần rồi mở solution và bấm Ctrl+F5 với cấu hình đi kèm.

## Công nghệ trong source

| Công nghệ | Nơi sử dụng |
| --- | --- |
| ASP.NET MVC 5, .NET Framework 4.8 | `RotTra/RotTra.csproj`, `RotTra/App_Start/RouteConfig.cs`, các controller và view Razor |
| Entity Framework 6 | `RotTra/Models/Store.cs` ánh xạ bảng. `OrdersController.Checkout` lưu đơn và chi tiết đơn qua EF |
| LINQ | `HomeController.Menu` lọc theo nhóm và tên trên `store.Drinks`. `HomeController.Detail` tìm món theo mã |
| ADO.NET | `OrdersController.History` dùng `SqlConnection`, `SqlCommand` có tham số và `ExecuteScalar` để cộng tổng tiền |
| SQL Server | `Database/2311558779.sql` tạo bảng, khóa, ràng buộc và dữ liệu mẫu. `RotTra/Web.config` kết nối localhost bằng Windows Authentication |

## Nguồn ảnh chụp thật

Ảnh dùng theo [Pexels License](https://www.pexels.com/license/). Logo hình có sẵn trong dự án. Hai phông Lora và Be Vietnam Pro dùng SIL Open Font License, lưu trong `RotTra/Content`.

- [Bột matcha và chổi tre, Cup of Couple](https://www.pexels.com/photo/matcha-powder-and-a-bamboo-whisk-8474082/) · `matcha-nguyen-lieu.jpg`

- [Pexels 4071422](https://www.pexels.com/photo/4071422/)
- [Pexels 5946979](https://www.pexels.com/photo/5946979/)
- [Pexels 34511977](https://www.pexels.com/photo/34511977/)
- [Pexels 36517077](https://www.pexels.com/photo/36517077/)
- [Pexels 8349591](https://www.pexels.com/photo/8349591/)
- [Pexels 11160122](https://www.pexels.com/photo/11160122/)
- [Pexels 38845246](https://www.pexels.com/photo/38845246/)
- [Pexels 10562799](https://www.pexels.com/photo/10562799/)
- [Pexels 8444423](https://www.pexels.com/photo/8444423/)
- [Pexels 9584965](https://www.pexels.com/photo/9584965/)
- [Pexels 8004561](https://www.pexels.com/photo/8004561/)
