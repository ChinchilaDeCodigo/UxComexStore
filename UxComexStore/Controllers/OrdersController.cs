using Microsoft.AspNetCore.Mvc;
using System.Globalization;
using UxComexStore.Interfaces;
using UxComexStore.Models;

namespace UxComexStore.Controllers
{
    public class OrdersController : Controller
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IClientRepository _clientRepository;
        private readonly IProductRepository _productRepository;
        private readonly ILogger<ClientsController> _logger;

        public OrdersController(IOrderRepository orderRepository, IClientRepository clientRepository, IProductRepository productRepository, ILogger<ClientsController> logger)
        {
            _orderRepository = orderRepository;
            _clientRepository = clientRepository;
            _productRepository = productRepository;
            _logger = logger;
        }


        // GET: Orders
        public IActionResult Index(string search, OrderStatus? orderStatus)
        {

            ViewData["CurrentFilter"] = search;
            ViewBag.StatusList = Enum.GetValues(typeof(OrderStatus)).Cast<OrderStatus>().ToList();
            ViewBag.SelectedStatus = orderStatus;

            try
            {
                var orders = _orderRepository.GetAll();


                if (!string.IsNullOrEmpty(search))
                {
                    search = search.ToLower();
                    orders = orders.Where(o => o.Client.Name.ToLower().Contains(search)).ToList();
                }

                if (orderStatus.HasValue) 
                {
                    orders = orders.Where(o => o.Status == orderStatus.Value).ToList();
                }

                return View(orders);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving orders");
                ViewBag.ErrorMessage = "An error occurred while retrieving the order list. Try again.\nError: " + ex.Message;
                return View("Error");
            }
        }

        // GET: Orders/Details/5
        public IActionResult Details(int id)
        {
            try { 
                var order = _orderRepository.GetById(id);
                if (order == null) return NotFound();
                return PartialView("_OrderItemsDetails", order);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving order details");
                ViewBag.ErrorMessage = "An error occurred while retrieving the order details. Try again.\nError: " + ex.Message;
                return View("Error");
            }
        }

        // GET: Orders/Create
        public IActionResult Create()
        { 
            ViewBag.Clients = _clientRepository.GetAll();
            ViewBag.Products = _productRepository.GetAll();
            return View();
        }


        // POST: Orders/Create
        [HttpPost]
        public IActionResult Create(Order order)
        {

            try
            {
                if (order.ClientId == 0)
                {
                    ViewBag.ErrorMessage = "A client must be selected";
                    ViewBag.Clients = _clientRepository.GetAll();
                    ViewBag.Products = _productRepository.GetAll();
                    return View(order);
                }

                if (order.Items == null || order.Items.Count == 0)
                {
                    ViewBag.ErrorMessage = "Order must have at least one item.";
                    ViewBag.Clients = _clientRepository.GetAll();
                    ViewBag.Products = _productRepository.GetAll();
                    return View(order);
                }

                foreach (var item in order.Items)
                {
                    var product = _productRepository.GetById(item.ProductId);
                    if (product == null)
                    {
                        ViewBag.Clients = _clientRepository.GetAll();
                        ViewBag.Products = _productRepository.GetAll();
                        ViewBag.ErrorMessage = "Select a product";
                        return View(order);
                    }
                    item.Product = product;

                    if (item.Quantity > product.Stock)
                    {
                        ViewBag.Clients = _clientRepository.GetAll();
                        ViewBag.Products = _productRepository.GetAll();
                        ViewBag.ErrorMessage = $"Insufficient stock for product {product.Name}. Available stock: {product.Stock}.";
                        return View(order);
                    }
                }

                order.Status = OrderStatus.New;

                _orderRepository.Add(order);

                TempData["SuccessMessage"] = "Order created successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating order");
                ViewBag.ErrorMessage = "An error occurred while creating the order. Check the data and try again.\nError: " + ex.Message;
                return View(order);
            }
        }


        [HttpPost]
        public IActionResult UpdateStatus(int id, OrderStatus status) 
        { 
            _orderRepository.UpdateStatus(id, status);
            return RedirectToAction(nameof(Index));
        }
    }
}
