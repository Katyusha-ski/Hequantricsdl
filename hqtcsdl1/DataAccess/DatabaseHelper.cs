using System.Data;
using System.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace hqtcsdl1.DataAccess;

/// <summary>
/// Core database helper class for executing SQL commands
/// Handles connection management and parameterized queries
/// </summary>
public class DatabaseHelper
{
    private readonly string _connectionString;

    public DatabaseHelper(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection") 
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
    }

    /// <summary>
    /// Test database connection
    /// </summary>
    /// <returns>True if connection successful, false otherwise</returns>
    public bool TestConnection()
    {
        try
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                return true;
            }
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// Execute a stored procedure and return a DataTable
    /// </summary>
    public DataTable ExecuteStoredProcedure(string procedureName, params SqlParameter[] parameters)
    {
        DataTable dt = new DataTable();
        try
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                using (SqlCommand command = new SqlCommand(procedureName, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandTimeout = 30;

                    if (parameters.Length > 0)
                    {
                        command.Parameters.AddRange(parameters);
                    }

                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        adapter.Fill(dt);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            throw new Exception($"Error executing stored procedure '{procedureName}': {ex.Message}", ex);
        }
        return dt;
    }

    /// <summary>
    /// Execute a stored procedure with output parameters
    /// </summary>
    public void ExecuteStoredProcedureWithOutput(string procedureName, List<SqlParameter> parameters)
    {
        try
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                using (SqlCommand command = new SqlCommand(procedureName, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandTimeout = 30;

                    command.Parameters.AddRange(parameters.ToArray());

                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }
        catch (Exception ex)
        {
            throw new Exception($"Error executing stored procedure '{procedureName}': {ex.Message}", ex);
        }
    }

    /// <summary>
    /// Execute a SQL query and return a DataTable
    /// </summary>
    public DataTable ExecuteQuery(string query, params SqlParameter[] parameters)
    {
        DataTable dt = new DataTable();
        try
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.CommandTimeout = 30;

                    if (parameters.Length > 0)
                    {
                        command.Parameters.AddRange(parameters);
                    }

                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        adapter.Fill(dt);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            throw new Exception($"Error executing query: {ex.Message}", ex);
        }
        return dt;
    }

    /// <summary>
    /// Execute a non-query SQL command (INSERT, UPDATE, DELETE)
    /// </summary>
    public int ExecuteNonQuery(string query, params SqlParameter[] parameters)
    {
        try
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.CommandTimeout = 30;

                    if (parameters.Length > 0)
                    {
                        command.Parameters.AddRange(parameters);
                    }

                    connection.Open();
                    return command.ExecuteNonQuery();
                }
            }
        }
        catch (Exception ex)
        {
            throw new Exception($"Error executing non-query: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// Execute a scalar query and return first column of first row
    /// </summary>
    public object? ExecuteScalar(string query, params SqlParameter[] parameters)
    {
        try
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.CommandTimeout = 30;

                    if (parameters.Length > 0)
                    {
                        command.Parameters.AddRange(parameters);
                    }

                    connection.Open();
                    return command.ExecuteScalar();
                }
            }
        }
        catch (Exception ex)
        {
            throw new Exception($"Error executing scalar query: {ex.Message}", ex);
        }
    }
}
