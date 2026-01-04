using Microsoft.AspNetCore.Mvc;
using TestMVC.Services;

namespace TestMVC.Controllers
{
    public class FirstController : Controller
    {
        private readonly ILogger<FirstController> _logger;
        private readonly ProductService _productService;
        public FirstController(ILogger<FirstController> logger, ProductService productService)
        {
            _logger = logger;
            _productService = productService;
        }
        public string Index()
        {
            //This.httpContext
            //this.request
            //this.response
            //this.routeData

            //this.user
            //this.modelState
            //this.ViewData
            //this.viewbag
            _logger.LogInformation("Index action of FirstController was called.");
            return "This is the FirstController Index action response.";
        }
     
         public IActionResult Google()
        {
            var url = "https://google.com";
            _logger.LogInformation("Privacy action of FirstController was called. Redirecting to: {Url}", url);
            return Redirect(url);
        }
        public IActionResult HelloView(string username)
        {
            if(string.IsNullOrEmpty(username))
             username = "Guest";
            return View();
        }
        public IActionResult Bird()
        {
            string file = Path.Combine(Directory.GetCurrentDirectory(),"Files","bird.png");
            var bytes = System.IO.File.ReadAllBytes(file);
           return File(bytes, "image/png");
        }
        public IActionResult IphonePrice()
        {
            var price = new { Model = "iPhone 15 Pro", Price = 999.99, Currency = "USD" };
            return Json(price);
        }
        public void Nothing()
        {
            _logger.LogInformation("Nothing action of FirstController was called.");
            Response.Headers.Append("X-Custom-Header", "This is a custom header added in Nothing action.");
        }
        [TempData]
        public string StatusMessage { get; set; }
        public IActionResult ViewProduct(int? id)
        {
            var product = _productService.Where(p => p.Id == id).FirstOrDefault();
            if (product == null)
            {
               // TempData["StatusMessage"] = "Khong tim thay san pham!";
                StatusMessage = "Product not found!";
                return Redirect(Url.Action("Index", "Home") ?? "/");
            }
            //return View(product);
          //  this.ViewData["product"] = product;
            //return View("ViewProduct2");
            ViewBag.Product = product;
            return View("ViewProduct3");
        }
        public object Anything() => DateTime.Now;
    //    Ki?u tr? v?                 | Ph??ng th?c
    //------------------------------------------------
    //ContentResult               | Content()
    //EmptyResult                 | new EmptyResult()
    //FileResult                  | File()
    //ForbidResult                | Forbid()
    //JsonResult                  | Json()
    //LocalRedirectResult         | LocalRedirect()
    //RedirectResult              | Redirect()
    //RedirectToActionResult      | RedirectToAction()
    //RedirectToPageResult        | RedirectToRoute()
    //RedirectToRouteResult       | RedirectToPage()
    //PartialViewResult           | PartialView()
    //ViewComponentResult         | ViewComponent()
    //StatusCodeResult            | StatusCode()
    //ViewResult                  | View()
        public IActionResult Readme()
        {
            var content = @"Xin ch�o b?n ??n v?i h�nh ??ng Readme c?a FirstController!";
            return Content(content, "text/plain");
        }
    }
}