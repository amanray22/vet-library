using System.Collections.Generic;
using System.Threading.Tasks;
using VetLibrary.Models;

namespace VetLibrary.Data
{
    // This interface defines the contract for working with species data
    // It helps to keep the repository pattern consistent and organized
    public interface ISpeciesRepository
    {
        // Get a list of all species from the database
        // Returns an IEnumerable of Lookup objects for easy binding to dropdowns
        Task<IEnumerable<Lookup>> GetSpecies();
    }
}
