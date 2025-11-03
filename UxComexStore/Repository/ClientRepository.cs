using Dapper;
using UxComexStore.Interfaces;
using UxComexStore.Models;

namespace UxComexStore.Repository
{
    public class ClientRepository : IClientRepository
    {
        private readonly DapperContext _context;
        public ClientRepository(DapperContext context) => _context = context;

        public IEnumerable<Client> GetAll()
        {
            try { 
                using var conn = _context.CreateConnection();
                var clients = conn.Query<Client>("SELECT * FROM Clients");

                return clients;
            }
            catch (Exception ex)
            {
                // Log the exception or handle it as needed
                throw new Exception("An error occurred while retrieving clients.", ex);
            }
        }

        public Client GetById(int id)
        {
            try { 
                using var conn = _context.CreateConnection();
                var client = conn.QuerySingleOrDefault<Client>("SELECT * FROM Clients WHERE ID = @id", new { id });
                
                if(client != null)
                    return client;

                return null;
            }
            catch (Exception ex)
            {
                // Log the exception or handle it as needed
                throw new Exception($"An error occurred while retrieving the client with ID {id}.", ex);
            }
        }

        public void Add(Client client) 
        {
            try { 
                using var conn = _context.CreateConnection();
                conn.Execute("INSERT INTO Clients (Name, Email, Phone) VALUES (@Name, @Email,@Phone)", client);
            }
            catch (Exception ex)
            {
                // Log the exception or handle it as needed
                throw new Exception("An error occurred while adding a new client.", ex);
            }
        }

        public void Update(Client client) 
        {
            try { 
                using var conn = _context.CreateConnection();
                conn.Execute("UPDATE Clients SET Name=@Name, Email=@Email, Phone=@Phone WHERE ID=@id", client);
            }
            catch (Exception ex)
            {
                // Log the exception or handle it as needed
                throw new Exception($"An error occurred while updating the client with ID {client.Id}.", ex);
            }
        }

        public void Delete(int id)
        {
            try
            {
                using var conn = _context.CreateConnection();
                conn.Execute("DELETE FROM Clients WHERE ID=@id", new { id });
            }
            catch (Exception ex)
            {
                // Log the exception or handle it as needed
                throw new Exception($"An error occurred while deleting the client with ID {id}.", ex);
            }
        }
    }
}
