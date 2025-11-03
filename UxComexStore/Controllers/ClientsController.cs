using Microsoft.AspNetCore.Mvc;
using UxComexStore.Interfaces;
using UxComexStore.Models;

namespace UxComexStore.Controllers
{
    public class ClientsController : Controller
    {
        private readonly IClientRepository _clientRepository;
        private readonly ILogger<ClientsController> _logger;

        public ClientsController(IClientRepository clientRepository, ILogger<ClientsController> logger)
        {
            _clientRepository = clientRepository;
            _logger = logger;
        }

        // GET: Clients
        public IActionResult Index(string search)
        {

            ViewData["CurrentFilter"] = search;

            try { 
                var clients = _clientRepository.GetAll();

                if (!string.IsNullOrEmpty(search))
                {
                    search = search.ToLower();
                    clients = clients.Where(c => c.Name.ToLower().Contains(search) || c.Email.ToLower().Contains(search)).ToList();
                }          

                return View(clients);
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, "Error retrieving clients");
                ViewBag.ErrorMessage = "An error occurred while retrieving the client list. Try again.\nError: " + ex.Message;
                return View("Error");
            }
        }

        // GET: Clients/Create
        public IActionResult Create() => View();


        // POST: Clients/Create
        [HttpPost]
        public IActionResult Create(Client client)
        {
            if(!ModelState.IsValid) return View(client);

            try { 
                _clientRepository.Add(client);
                TempData["SuccessMessage"] = "Client created successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, "Error creating client");
                ViewBag.ErrorMessage = "An error occurred while creating the client. Check the data and try again.\nError: " + ex.Message;
                return View(client);
            }
        }


        // GET: Clients/Edit/5
        public IActionResult Edit(int id) 
        {
            var client = _clientRepository.GetById(id);
            if (client == null) return NotFound();
            return View(client);
        }

        // POST: Clients/Edit/5
        [HttpPost]
        public IActionResult Edit(int id, Client client) 
        {
            if (id != client.Id) return BadRequest();

            if (!ModelState.IsValid) return View(client);

            try { 
                _clientRepository.Update(client);
                TempData["SuccessMessage"] = "Client updated successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, "Error updating client");
                ViewBag.ErrorMessage = "An error occurred while updating the client. Try again.\nError: " + ex.Message;
                return View(client);
            }
        }


        // GET: Clients/Delete/5
        public IActionResult Delete(int id) {

            try { 
                var client = _clientRepository.GetById(id);
                if (client == null) return NotFound();

                return View(client);
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, "Error retrieving client for deletion");
                ViewBag.ErrorMessage = "An error occurred while retrieving the client. Try again.";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: Clients/Delete/5
        [HttpPost, ActionName("Delete")]
        public IActionResult ConfirmDelete(int id)
        {
            try
            {
                _clientRepository.Delete(id);
                TempData["SuccessMessage"] = "Client deleted successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting client");
                ViewBag.ErrorMessage = "An error occurred while deleting the client. Try again.\nError: " + ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }
    }
}
