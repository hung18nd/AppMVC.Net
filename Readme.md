## Controller
-- Là một lớp kế thừa từ Controller : Microsoft.AspNetCore.Mvc.Controller
-- Action trong controller là một phương thức public không được static trả về IActionResult hoặc Task<IActionResult>
-- Các dịch vụ injection vào controller thông qua constructor(hàm tạo)
## View
-- Là một file cshtml nằm trong thư mục Views
-- View có thể nhận dữ liệu từ Controller thông qua:
   + Model: truyền trực tiếp đối tượng vào View
   + ViewData: truyền dữ liệu thông qua từ điển ViewData
   + ViewBag: truyền dữ liệu thông qua thuộc tính động của ViewBag
   + TempData: truyền dữ liệu tạm thời giữa các request
   