
using Npgsql;
namespace MyFirstCrud.Data;

public class AppDbContext
{
    private readonly string _connectionString;
    public AppDbContext(IConfiguration configuration)
    {
        _connectionString = configuration
         .GetConnectionString("DefaultConnection")!;

    }
    public NpgsqlConnection CreatConntection()
    {
        return new NpgsqlConnection (_connectionString);
    }
    
}