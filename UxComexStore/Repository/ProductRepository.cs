using Dapper;
using UxComexStore.Interfaces;
using UxComexStore.Models;

namespace UxComexStore.Repository
{
    public class ProductRepository : IProductRepository
    {
        private readonly DapperContext _context;
        public ProductRepository(DapperContext context) => _context = context;

        public IEnumerable<Product> GetAll()
        {
            using var conn = _context.CreateConnection();
            return conn.Query<Product>("SELECT * FROM Products");
        }

        public Product GetById(int id)
        {
            using var conn = _context.CreateConnection();
            return conn.QueryFirstOrDefault<Product>("SELECT * FROM Products WHERE ID = @id", new { id });
        }

        public void Add(Product product)
        {
            using var conn = _context.CreateConnection();
            conn.Execute("INSERT INTO Products (Name, Description, Price, Stock) VALUES (@Name, @Description, @Price, @Stock)", product);
        }

        public void Update(Product product)
        {
            using var conn = _context.CreateConnection();
            conn.Execute("UPDATE Products SET Name=@Name, Description=@Description, Price=@Price, Stock=@Stock WHERE ID=@id", product);
        }

        public void Delete(int id)
        {
            using var conn = _context.CreateConnection();
            conn.Execute("DELETE FROM Products WHERE ID=@id", new { id });
        }
    }
}
