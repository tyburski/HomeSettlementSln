using HSServer.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;

namespace HSServer.Services
{
    public interface IMonthReportService
    {
        Task<Dictionary<string, string>> GetReports(int userId);
        Task<List<UserMonthReportColumn>> GetUserMonthReportColumns(int userId, int year, int month);
        Task<decimal> GetUserMonthReportBudget(int userId, int year, int month);
        Task<decimal> UpdateUserMonthReportBudget(int userId, int year, int month, decimal newBudget);
        Task CreateColumn(int userId, string name, int year, int month);
        Task CreateMonthReport(int userId, int copyPrivateColumns);
    }
    public class MonthReportService : IMonthReportService
    {
        public async Task<Dictionary<string, string>> GetReports(int userId)
        {
            string query = "SELECT Year, Months FROM dbo.VIEW_UserMonthReports WHERE User_ID = @ID";

            await using SqlConnection conn = new SqlConnection(DBContext.GetConnectionString());
            await conn.OpenAsync();

            await using SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@ID", userId);

            await using SqlDataReader reader = await cmd.ExecuteReaderAsync();

            var dict = new Dictionary<string, string>();

            while (reader.Read())
            {
                var year = reader.IsDBNull(0) ? null : reader.GetInt32(0).ToString();
                var months = reader.IsDBNull(1) ? "" : reader.GetString(1);

                if (!string.IsNullOrEmpty(year))
                {
                    dict[year] = months;
                }
            }
            return dict;
        }

        public async Task<List<UserMonthReportColumn>> GetUserMonthReportColumns(int userId, int year, int month)
        {
            var columns = new List<UserMonthReportColumn>();

            string query = "SELECT * FROM dbo.FN_GetUserMonthReportColumns(@UserID,@Year,@Month) ORDER BY GroupColumn DESC, Column_ID, DisplayOrder";

            await using SqlConnection conn = new SqlConnection(DBContext.GetConnectionString());
            await conn.OpenAsync();

            await using SqlCommand cmd = new SqlCommand(query, conn);

            cmd.Parameters.AddWithValue("@UserID", userId);
            cmd.Parameters.AddWithValue("@Year", year);
            cmd.Parameters.AddWithValue("@Month", month);


            await using SqlDataReader reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                columns.Add(new UserMonthReportColumn
                {
                    Column_ID = reader.GetInt32(reader.GetOrdinal("Column_ID")),
                    NAME = reader.GetString(reader.GetOrdinal("NAME")),
                    GroupColumn = reader.GetInt32(reader.GetOrdinal("GroupColumn")),
                    CanEdit = reader.GetInt32(reader.GetOrdinal("CanEdit")),
                    DisplayOrder = reader.GetInt32(reader.GetOrdinal("DisplayOrder"))
                });
            }

            return columns;
        }

        public async Task<decimal> GetUserMonthReportBudget(int userId, int year, int month)
        {
            var columns = new List<UserMonthReportColumn>();

            string query = "SELECT TOP 1 * FROM dbo.FN_GetUserMonthReportBudget(@UserID,@Year,@Month)";

            await using SqlConnection conn = new SqlConnection(DBContext.GetConnectionString());
            await conn.OpenAsync();

            await using SqlCommand cmd = new SqlCommand(query, conn);

            cmd.Parameters.AddWithValue("@UserID", userId);
            cmd.Parameters.AddWithValue("@Year", year);
            cmd.Parameters.AddWithValue("@Month", month);


            var result = await cmd.ExecuteScalarAsync();

            decimal convertedResult = Convert.ToDecimal(result);
            return convertedResult;
        }

        public async Task<decimal> UpdateUserMonthReportBudget(int userId, int year, int month, decimal newBudget)
        {
            string query = "EXEC dbo.HS_UpdateUserMonthReportBudget @UserID,@Month, @Year, @NewBudget";
            await using SqlConnection conn = new SqlConnection(DBContext.GetConnectionString());
            await conn.OpenAsync();

            await using SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@UserID", userId);
            cmd.Parameters.AddWithValue("@Month", month);
            cmd.Parameters.AddWithValue("@Year", year);
            cmd.Parameters.AddWithValue("@NewBudget", newBudget);

            int rowsAffected = await cmd.ExecuteNonQueryAsync();

            if (rowsAffected > 0)
            {
                return newBudget;
            }
            else
            {
                return -1;
            }
        }
        public async Task CreateColumn(int userId, string name, int year, int month)
        {
            string query = "EXEC dbo.HS_AddColumnForUser @UserId, @MonthReportYear, @MonthReportMonth, @ColumnName";

            await using SqlConnection conn = new SqlConnection(DBContext.GetConnectionString());
            await conn.OpenAsync();

            await using SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@UserId", userId);
            cmd.Parameters.AddWithValue("@MonthReportYear", year);
            cmd.Parameters.AddWithValue("@MonthReportMonth", month);
            cmd.Parameters.AddWithValue("@ColumnName", name);

            await cmd.ExecuteNonQueryAsync();
        }
        public async Task CreateMonthReport(int userId, int copyPrivateColumns)
        {
            string query = "EXEC dbo.HS_CopyOrCreateUserMonthReport @UserId, @CopyPrivateColumns";

            await using SqlConnection conn = new SqlConnection(DBContext.GetConnectionString());
            await conn.OpenAsync();

            await using SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@UserId", userId);
            cmd.Parameters.AddWithValue("@CopyPrivateColumns", copyPrivateColumns);

            await cmd.ExecuteNonQueryAsync();
        }
    }
}
