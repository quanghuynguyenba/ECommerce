using System.Data.Common;
using Core.DTO;
using Core.Entities;
using Core.RepositoryContracts;
using Dapper;
using Infrastructure.DbContext;

namespace Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly DapperDbContext _context;

    public UserRepository(DapperDbContext context)
    {
        _context = context;
    }

    public async Task<ApplicationUser?> AddUser(ApplicationUser user)
    {
        //Generate a new unique ID for the user
        user.UserId = Guid.NewGuid();

        //Query
        string query =
            "insert into public.\"Users\"(\"UserId\", \"Email\", \"PersonName\", \"Gender\", \"Password\") values (@UserId, @Email, @PersonName, @Gender, @Password)";

        int rowCountAffected = await _context.DbConnection.ExecuteAsync(query, user);

        if (rowCountAffected > 0)
        {
            return user;
        }
        else
        {
            return null;
        }
    }

    public async Task<ApplicationUser?> GetUserByEmailAndPassword(string? email, string? password)
    {
        // SQL query to select a user by email and password
        string query = "select * from public.\"Users\" where \"Email\" = @Email and \"Password\" = @Password";

        var parameters = new { Email = email, Password = password }; 

        ApplicationUser? user = await _context.DbConnection.QueryFirstOrDefaultAsync<ApplicationUser>(query, parameters);
        
        return user;
    }
}