using HSServer.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Data.SqlClient;

namespace HSServer.Services
{
    public interface IUserService
    {
        Task<int> Authorize(string username, string password);
        Task<Dictionary<string, string>> GetUserProps(int userId);
        Task<bool> UpdateUserWorkboardBackground(UpdateUserWorkboardBackgroundRequest body);
        Task<List<string>> GetUsersUsername(int userId);
        Task CreateGroup(string name, int adminUserId, string usernames);
    }
    public class UserService : IUserService
    {
        public async Task<int> Authorize(string username, string password)
        {
            string query = "SELECT ID FROM dbo.HS_User WHERE Username = @Username AND Password = @Password";

            await using SqlConnection conn = new SqlConnection(DBContext.GetConnectionString());
            await conn.OpenAsync();

            await using SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Username", username);
            cmd.Parameters.AddWithValue("@Password", password);

            object result = await cmd.ExecuteScalarAsync();

            int userId = result != null ? Convert.ToInt32(result) : 0;

            return userId;
        }

        public async Task<Dictionary<string, string>> GetUserProps(int userId)
        {
            string query = "SELECT TOP 1 Username, Gen, BackgroundColor FROM VIEW_UserProps WHERE User_ID = @ID";

            await using SqlConnection conn = new SqlConnection(DBContext.GetConnectionString());
            await conn.OpenAsync();

            await using SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@ID", userId);

            await using SqlDataReader reader = await cmd.ExecuteReaderAsync();

            if (!await reader.ReadAsync()) return null;

            var dict = new Dictionary<string, string>
            {
                ["Username"] = reader.IsDBNull(0) ? "" : reader.GetString(0),
                ["Gen"] = reader.IsDBNull(1) ? "" : reader.GetString(1),
                ["BackgroundColor"] = reader.IsDBNull(2) ? "" : reader.GetString(2)
            };

            return dict;
        }

        public async Task<bool> UpdateUserWorkboardBackground(UpdateUserWorkboardBackgroundRequest body)
        {
            string query = "UPDATE dbo.HS_Workboard SET BackgroundColor = @Color WHERE User_ID = @ID";
            await using SqlConnection conn = new SqlConnection(DBContext.GetConnectionString());
            await conn.OpenAsync();

            await using SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@ID", body.UserId);
            cmd.Parameters.AddWithValue("@Color", body.BackgroundColor);

            int rowsAffected = await cmd.ExecuteNonQueryAsync();

            if (rowsAffected > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public async Task<List<string>> GetUsersUsername(int userId)
        {
            string query = "SELECT Username FROM VIEW_UserProps WHERE User_ID <> @ID";

            await using SqlConnection conn = new SqlConnection(DBContext.GetConnectionString());
            await conn.OpenAsync();

            await using SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@ID", userId);


            await using SqlDataReader reader = await cmd.ExecuteReaderAsync();

            var list = new List<string>();
            while (await reader.ReadAsync())
            {
                list.Add(reader.GetString(reader.GetOrdinal("Username")));
            }

            return list;
        }
        public async Task CreateGroup(string name, int adminUserId, string usernames)
        {
            string query = "EXEC dbo.HS_CreateGroup @Name, @AdminUserId, @Usernames";

            await using SqlConnection conn = new SqlConnection(DBContext.GetConnectionString());
            await conn.OpenAsync();

            await using SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Name", name);
            cmd.Parameters.AddWithValue("@AdminUserId", adminUserId);
            cmd.Parameters.AddWithValue("@Usernames", usernames);

            await cmd.ExecuteNonQueryAsync();
        }
        
    }
}
