using Asp.net_Core_2024_07D.Data;
using Asp.net_Core_2024_07D.Models; 
using Microsoft.AspNetCore.Mvc;



namespace Asp.net_Core_2024_07D.Controllers
{


    public class VoucherController : Controller

    {
        
        [HttpGet]
        public IActionResult Create( )
        {
            
            return View();
        }



        private readonly ApplicationDbContext _context;

        public VoucherController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public IActionResult Create(Voucher model)
        {
            Console.WriteLine("POST METHOD HIT");

            if (!ModelState.IsValid)
            {
                Console.WriteLine("ModelState Invalid");
                return View(model);
            }

            model.Status = "Paid";

            _context.Voucher.Add(model);
            int result = _context.SaveChanges();

            Console.WriteLine("Rows affected: " + result);

            ViewBag.Message = "Saved Successfully!";
            ViewBag.ShowPreview = true;
            ViewBag.PreviewData = model;

            return View(model);
        }





    }
}
