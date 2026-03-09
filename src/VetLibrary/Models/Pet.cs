using System;

namespace VetLibrary.Models
{
    // This class represents a Pet entity in the application
    // It is used to store and transfer pet information between UI and database
    public class Pet
    {
        // Unique identifier for each pet
        public int ID { get; set; }

        // A tag or code for the pet 
        public string Tag { get; set; }

        // The name of the pet
        public string Name { get; set; }

        // Date of Birth of the pet (nullable in case DOB is unknown)
        public DateTime? DOB { get; set; }

        // Foreign key for the species of the pet (links to Lookup or Species table)
        public int SpeciesID { get; set; }

        // Species name for display purposes (e.g., Dog, Cat)
        public string Species { get; set; }

        // Breed of the pet
        public string Breed { get; set; }

        // RowVersion for concurrency handling in the database
        public Byte[] RowVersion { get; set; }

        // Number of owners the pet has
        public int Owners { get; set; }
    }
}
