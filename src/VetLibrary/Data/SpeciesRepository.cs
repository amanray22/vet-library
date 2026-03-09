using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;
using VetLibrary.Models;

namespace VetLibrary.Data
{
    // This class implements ISpeciesRepository and handles fetching species data from the database
    public class SpeciesRepository : ISpeciesRepository
    {
        private string _connectionString; // Connection string for the database

        // Constructor accepts connection string from outside
        public SpeciesRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        /// <summary>
        /// Get a list of all species for use in dropdowns or lookups
        /// </summary>
        /// <returns>List of Lookup objects</returns> 
        public async Task<IEnumerable<Lookup>> GetSpecies()
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                try
                {
                    await connection.OpenAsync(); // Open the connection asynchronously

                    // Execute the stored procedure to get species list
                    var species = await connection.QueryAsync<Lookup>("usp_SpeciesList", commandType: CommandType.StoredProcedure);
                    return species; // Return the list to the calling code
                }
                catch (Exception)
                {
                    throw; // Propagate exception for higher-level handling
                }
            }
        }
    }
}
