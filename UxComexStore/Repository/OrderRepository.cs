using Microsoft.AspNetCore.Mvc;
using Dapper;
using System.Threading.Tasks;
using UxComexStore.Interfaces;
using UxComexStore.Models;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace UxComexStore.Repository
{
    public class OrderRepository : IOrderRepository
    {
        private readonly DapperContext _context;
        public OrderRepository(DapperContext context) => _context = context;

        public IEnumerable<Order> GetAll()
        {
            var sqlQuery = @"SELECT o.ID, o.ClientID, o.OrderDate, o.TotalValue, o.Status, c.Id as ClientId, c.Name, c.Email, c.Phone FROM Orders o INNER JOIN Clients c ON c.ID = o.ClientID;";
            using var conn = _context.CreateConnection();

            var orders = conn.Query<Order, Client, Order>(sqlQuery, (order, client) =>
            {
                order.Client = client;
                return order;
            },
            splitOn: "ClientId");

            return orders;
        }

        public Order GetById(int id)
        {
            var sqlOrder = @"SELECT * FROM Orders WHERE ID = @Id;";
            var sqlClient = @"SELECT * FROM Clients WHERE ID = @Id;";
            var sqlResult = @"SELECT i.*, p.Name, p.Price FROM OrderItems i INNER JOIN Products p ON p.ID = i.ProductID WHERE i.OrderID = @OrderID;";

            using var conn = _context.CreateConnection();

            try { 
                // Get the order
                var order = conn.QuerySingleOrDefault<Order>(sqlOrder, new { Id = id });

                if (order == null)
                    return null;

                // Get the client
                var client = conn.QuerySingleOrDefault<Client>(sqlClient, new { Id = order.ClientId });

                order.Client = client;

                // Get the order items with product details
                var itens = conn.Query<OrderItem, Product, OrderItem>(sqlResult, (item, product) =>
                {
                    item.Product = product;
                    return item;
                },
                new { OrderID = id },
                splitOn: "Name"
                );

                // Assign items to the order
                order.Items = itens.ToList();

                return order;
            }
            catch (Exception ex)
            {
                throw new Exception($"An error occurred while retrieving the order with ID {id}.", ex);
            }
        }

        public void Add(Order order)
        {
            var sqlOrder = @"INSERT INTO Orders (ClientID, TotalValue, Status) VALUES (@ClientID, @TotalValue, @Status); SELECT CAST(SCOPE_IDENTITY() AS int);";
            var sqlStock = @"SELECT Stock FROM Products WHERE ID = @ProductID;";
            using var conn = _context.CreateConnection();
            using var transaction = conn.BeginTransaction();


            try
            {
                // Check stock for each item before proceeding
                foreach (var item in order.Items)
                {
                    var stock = conn.QueryFirstOrDefault<int>(sqlStock, new { ProductID = item.ProductId }, transaction);

                    if (item.Quantity > stock)
                    {
                       throw new Exception($"Insufficient stock for product ID {item.ProductId}. Available stock: {stock}.");
                    }
                }

                // Create order and get generated ID
                var orderId = conn.ExecuteScalar<int>(sqlOrder, order, transaction);

                foreach(var item in order.Items)
                { 
                    // Set the OrderId for each item
                    item.OrderId = orderId;

                    // Insert order item with current product price
                    var sql = @"INSERT INTO OrderItems (OrderID, ProductID, Quantity, UnitPrice) VALUES (@OrderID, @ProductID, @Quantity, @UnitPrice);";
                    conn.Execute(sql, item, transaction);

                    // Update product stock
                    var sqlUpdateStock = @"UPDATE Products SET Stock = Stock - @QuantityToRemove WHERE ID = @ProductID;";
                    conn.Execute(sqlUpdateStock, new { QuantityToRemove = item.Quantity, ProductID = item.ProductId }, transaction);
                }

                transaction.Commit();
            }
            catch
            {
                transaction.Rollback(); 
                throw;
            }
        }

        // Update order status and log the change if status is different
        public void UpdateStatus(int id, OrderStatus newStatus)
        {
            var sqlQueryOrder = "UPDATE Orders SET Status = @Status WHERE ID = @Id;";

            var sqlQueryStatus = "INSERT INTO OrderStatusLog (OrderID,PreviousStatus,NewStatus) VALUES (@Id, @PreviousStatus, @NewStatus);";

            // Get current order status
            var currentStatus = GetById(id)?.Status;

            // If status is the same, no update needed
            if (currentStatus == newStatus)
                return;

            using var conn = _context.CreateConnection();
            using var transaction = conn.BeginTransaction();

            try
            {
                // Update order status
                conn.Execute(sqlQueryOrder, new { Id = id, Status = newStatus }, transaction);

                // Log status change
                conn.Execute(sqlQueryStatus, new { Id = id, PreviousStatus = currentStatus, NewStatus = newStatus }, transaction);

                transaction.Commit();
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                throw new Exception($"An error occurred while logging the status change for the order with ID {id}.", ex);
            }
        }

        // Delete order by ID
        public void Delete(int id)
        {
            using var conn = _context.CreateConnection();
            conn.Execute("DELETE FROM Orders WHERE ID=@id", new { id });
        }

        public void Update(Order entity)
        {
            throw new NotImplementedException();
        }
    }
}
