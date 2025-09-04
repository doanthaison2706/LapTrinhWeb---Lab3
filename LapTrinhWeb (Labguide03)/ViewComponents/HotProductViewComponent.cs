using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using LapTrinhWeb__Labguide03_.Models;


// For more information on enabling MVC for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace LapTrinhWeb__Labguide03_.ViewComponents
{
    public class HotProductViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            var hotProducts = new List<Product>
            {
                new Product { Name = "Nồi cơm điện cao tần Nagakawa NAG0102", Image = "/images/noicom.jpg" },
                new Product { Name = "Nồi cơm điện cao tần Nagakawa NAG0102", Image = "/images/noicom.jpg" },
                new Product { Name = "Nồi cơm điện cao tần Nagakawa NAG0102", Image = "/images/noicom.jpg" }
            };

            return View(hotProducts);
        }
    }

}

