using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace WebQLBH.Filters
{
    public class AdminAuthorizeAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var role = context.HttpContext.Session.GetString("Role");
            var maNV = context.HttpContext.Session.GetInt32("MaNV");

            if (maNV == null || role != "NhanVien")
            {
                // Khách hàng cố gõ URL quản trị -> báo không có quyền
                if (role == "KhachHang")
                {
                    context.Result = new RedirectToActionResult("AccessDenied", "Account", null);
                    return;
                }

                // Chưa đăng nhập -> chuyển sang trang đăng nhập nhân viên
                var req = context.HttpContext.Request;
                var returnUrl = req.Path + req.QueryString;
                context.Result = new RedirectToActionResult("Login", "Account", new { returnUrl });
                return;
            }

            base.OnActionExecuting(context);
        }
    }
}