using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography.X509Certificates;
using WebApplication5.Models;

namespace WebApplication5.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {


            Product product1 = new Product
            {
                Name = "Delicious Pizza",
                Desc= "Veniam debitis quaerat officiis quasi cupiditate quo, quisquam velit, magnam voluptatem repellendus sed eaque",
                Price=15
            };

            Product product2 = new Product
            {
                Name = "Delicious Hamburger",
                Desc = "Veniam debitis quaerat officiis quasi cupiditate quo, quisquam velit, magnam voluptatem repellendus sed eaque",
                Price = 25
            };

            Product product3 = new Product
            {
                Name = "Delicious Salad",
                Desc = "Veniam debitis quaerat officiis quasi cupiditate quo, quisquam velit, magnam voluptatem repellendus sed eaque",
                Price = 7
            };

            List<Product> products = new List<Product> { product1, product2, product3 };
            

            return View(products);
        }
        public IActionResult About()
        {
            return View();
        }
    }
    
}
