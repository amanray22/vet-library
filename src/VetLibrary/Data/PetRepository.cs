using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;
using VetLibrary.Models;

namespace VetLibrary.Data
{
    // This class implements IPetRepository and handles all database operations for Pet entities
    public class PetRepository : IPetRepository
    {
        private string _connectionString; //Database Connection string

        // Constructor that receives the connection string from outside
        public PetRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        /// <summary>
        /// Get all pets from the database
        /// </summary>
        /// <returns>List of Pet objects</returns>
        public async Task<IEnumerable<Pet>> GetPets()
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                IEnumerable<Pet> pets;
                try
                {
                    await connection.OpenAsync(); // Open connection asynchronously
                    pets = await connection.QueryAsync<Pet>("usp_SelectAllPets", commandType: CommandType.StoredProcedure);
                    return pets; // Return all pets
                }
                catch (Exception)
                {
                    throw; //Rethrow exception 
                }
            }
        }

        /// <summary>
        /// Get a single pet by ID
        /// </summary>
        /// <param name="ID">Pet ID to retrieve</param>
        /// <returns>Pet object or null if not found</returns>
        public async Task<Pet> GetPet(int ID)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var pets = new Pet();
                try
                {
                    await connection.OpenAsync();
                    //Query the database for the pet by ID
                    pets = await connection.QueryFirstOrDefaultAsync<Pet>("usp_SelectPetByID", new { ID }, commandType: CommandType.StoredProcedure);
                    return pets;
                }
                catch (Exception)
                {
                    throw;
                }
            }
        }

        /// <summary>
        /// Gets pets filtered by various parameters entered by users
        /// </summary>
        /// <param name="speciesID"></param>
        /// <param name="characters"></param>
        /// <param name="minDate"></param>
        /// <param name="maxDate"></param>
        /// <param name="ownersCount"></param>
        /// <returns>Pet objects</returns>
        public async Task<IEnumerable<Pet>> GetAllPetByX(int speciesID, string characters, DateTime? minDate, DateTime? maxDate, string ownersCount)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                IEnumerable<Pet> pets;

                try
                {
                    await connection.OpenAsync();
                    // pass parameters to stored procedure
                    pets = await connection.QueryAsync<Pet>("usp_PetSelectByX",
                        new
                        {
                            SpeciesID = speciesID == 0 ? "" : speciesID.ToString(),
                            Name = characters ?? "",
                            DobMin = minDate.HasValue ? minDate.Value.ToString("yyyy-MM-dd") : "",
                            DobMax = maxDate.HasValue ? maxDate.Value.ToString("yyyy-MM-dd") : "",
                            Owners = ownersCount ?? ""
                        },
                        commandType: CommandType.StoredProcedure);
                    return pets;
                }

                catch (Exception)
                {
                    throw;
                }

            }
        }


        /// <summary>
        /// Add a new pet to the database
        /// </summary>
        /// <param name="petToAdd">Pet object containing the details</param>
        /// <returns>Number of rows affected</returns>
        public async Task<int> AddPet(Pet petToAdd)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                int affectedRows = 0;
                try
                {
                    await connection.OpenAsync();

                    // pass parameters to stored 
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@Tag", petToAdd.Tag);
                    parameters.Add("@Name", petToAdd.Name);
                    parameters.Add("@DOB", petToAdd.DOB);
                    parameters.Add("@SpeciesID", petToAdd.SpeciesID);
                    parameters.Add("@Breed", petToAdd.Breed);
                    parameters.Add("@ID", dbType: DbType.Int32, direction: ParameterDirection.Output);

                    affectedRows = await connection.ExecuteAsync("usp_InsertPet", parameters, commandType: CommandType.StoredProcedure);
                    petToAdd.ID = parameters.Get<int>("@ID");
                }
                catch (Exception)
                {
                    throw;
                }
                return affectedRows;
            }
        }

        /// <summary>
        /// Update an existing pet
        /// </summary>
        /// <param name="petToUpdate">Pet object with updated values</param>
        /// <returns>Number of rows affected</returns>
        public async Task<int> UpdatePet(Pet petToUpdate)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                int affectedRows = 0;
                try
                {
                    await connection.OpenAsync();

                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@ID", petToUpdate.ID);
                    parameters.Add("@Tag", petToUpdate.Tag);
                    parameters.Add("@Name", petToUpdate.Name);
                    parameters.Add("@DOB", petToUpdate.DOB);
                    parameters.Add("@SpeciesID", petToUpdate.SpeciesID);
                    parameters.Add("@Breed", petToUpdate.Breed);
                    parameters.Add("@Rowversion", petToUpdate.RowVersion);

                    affectedRows = await connection.ExecuteAsync("usp_UpdatePet", parameters, commandType: CommandType.StoredProcedure);
                }
                catch (Exception)
                {
                    throw;
                }
                return affectedRows;

            }
        }

        /// <summary>
        /// Delete a pet from the database
        /// </summary>
        /// <param name="petToDelete">Pet object to delete</param>
        /// <returns>Number of rows affected</returns>
        public async Task<int> DeletePet(Pet petToDelete)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                int affectedRows = 0;
                try
                {
                    await connection.OpenAsync();

                    affectedRows = connection.Execute("usp_DeletePet",
                    new { petToDelete.ID },
                    commandType: CommandType.StoredProcedure);
                }
                catch (Exception)
                {
                    throw;
                }
                return affectedRows;
            }
        }
    }
}
