using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using VetLibrary.Models;

namespace VetLibrary.Data
{
    // This interface defines all the methods for CRUD operations on Pet entities
    // It helps keep our code organized and makes the repository easy to test
    public interface IPetRepository
    {
        // Get all pets from the database
        Task<IEnumerable<Pet>> GetPets();

        // Get a single pet by its unique ID
        Task<Pet> GetPet(int ID);

        // Get pets based on various filters provided by the user
        // Allows filtering by species, name characters, date range, and owner count
        Task<IEnumerable<Pet>> GetAllPetByX(int Speciesid, string characters, DateTime? minDate, DateTime? MaxDate, string ownersCount);

        // Add a new pet to the database
        Task<int> AddPet(Pet petToAdd);

        // Update an existing pet in the database
        Task<int> UpdatePet(Pet petToUpdate);

        // Delete a pet from the database
        Task<int> DeletePet(Pet petToDelete);
    }
}
