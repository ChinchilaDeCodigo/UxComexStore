using Microsoft.AspNetCore.Mvc;
using UxComexStore.Interfaces;
using UxComexStore.Models;

namespace UxComexStore.Controllers
{
    public class ProductsController : Controller
    {
        private readonly IProductRepository _productRepository;

        public ProductsController(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public IActionResult Index(string search)
        {
            ViewData["CurrentFilter"] = search;

            try { 
                var products = _productRepository.GetAll();

                if (!string.IsNullOrEmpty(search))
                {
                    search = search.ToLower();
                    products = products.Where(p => p.Name.ToLower().Contains(search)).ToList();
                }

                return View(products);
            }
            catch(Exception ex)
            {
                ViewBag.ErrorMessage = "An error occurred while retrieving the product list. Try again.\nError: " + ex.Message;
                return View("Error");
            }
        }

        public IActionResult Details(int id)
        {
            var product = _productRepository.GetById(id);
            if (product == null) return NotFound();
            return View(product);
        }

        public IActionResult Create() => View();


        // Create function
        [HttpPost]
        public IActionResult Create(Product product)
        {
            if (!ModelState.IsValid) return View(product);

            _productRepository.Add(product);
            return RedirectToAction(nameof(Index));
        }


        // Edit functions
        public IActionResult Edit(int id)
        {
            var product = _productRepository.GetById(id);
            if (product == null) return NotFound();
            return View(product);
        }

        [HttpPost]
        public IActionResult Edit(Product product)
        {
            if (!ModelState.IsValid) return View(product);

            _productRepository.Update(product);
            return RedirectToAction(nameof(Index));
        }


        // Delete functions
        public IActionResult Delete(int id)
        {
            var product = _productRepository.GetById(id);
            if (product == null) return NotFound();
            return View(product);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult ConfirmDelete(int id)
        {
            _productRepository.Delete(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
