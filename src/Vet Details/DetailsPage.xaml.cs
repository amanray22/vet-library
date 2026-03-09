using System;
using System.Threading.Tasks;
using Vet_Details.Utilities;
using VetLibrary.Data;
using VetLibrary.Models;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Navigation;

// The Blank Page item template is documented at https://go.microsoft.com/fwlink/?LinkId=234238

namespace Vet_Details
{
    /// <summary>
    /// DetailsPage is used to view,add,or edit a pet's details.
    /// </summary>
    public sealed partial class DetailsPage : Page
    {
        Pet view; // Pet object passed from MainPage
        private readonly PetRepository _petRepository; // DB access for pets
        private readonly SpeciesRepository _speciesRepository; // DB access for species
        bool InsertMode; // Flag to know whether we are adding or updating a pet

        public DetailsPage()
        {
            this.InitializeComponent();
            _petRepository = new PetRepository(Jeeves.ConnectionString);
            _speciesRepository = new SpeciesRepository(Jeeves.ConnectionString);
            FillDropDowns(); // Populate species dropdown
        }

        // Called when page is navigated to, receives the Pet object
        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            view = (Pet)e.Parameter; // Get Pet object passed from MainPage

            if (view.ID == 0) // If ID = 0, this is a new pet
            {
                btnDelete.IsEnabled = false; // Can't delete a pet that doesn't exist yet
                InsertMode = true; // Set insert mode
            }
            else
            {
                InsertMode = false; // Existing pet, set update mode
            }

            this.DataContext = view; // Bind pet object to XAML controls
        }


        // Populate species dropdown from database
        private async void FillDropDowns()
        {
            try
            {
                var species = await _speciesRepository.GetSpecies(); // Fetch species list
                cboSpecies.ItemsSource = species; // Bind to combo box

                this.DataContext = view; // Re-bind pet object (important if data changed)
            }
            catch (Exception ex)
            {
                await Jeeves.HandleDBException(ex); // Handle DB errors
            }
        }


        // Save button clicked – insert or update pet
        private async void btnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (await IsValidAsync()) // Validate input before saving
                {
                    if (InsertMode)
                    {
                        int recordsAffeceted = await _petRepository.AddPet(view); // Add new pet
                        if (recordsAffeceted == 0)
                        {
                            await Jeeves.ShowMessage("Error", "Could not add " + view.Name);
                        }
                    }
                    else
                    {
                        int recordsAffected = await _petRepository.UpdatePet(view); // Update existing pet
                        if (recordsAffected == 0)
                        {
                            await Jeeves.ShowMessage("Error", "Could not update " + view.Name);
                        }
                    }

                    Frame.GoBack(); // Return to MainPage
                }
            }
            catch (Exception ex)
            {
                await Jeeves.HandleDBException(ex); // Handle DB exceptions
            }
        }



        // Validate Pet input fields
        private async Task<bool> IsValidAsync()
        {
            bool valid = true;
            string msg = "Please fix the following errors:\n\n";

            if (string.IsNullOrWhiteSpace(view.Name))
            {
                valid = false;
                msg += "- You must enter Name of Pet\n";
            }

            if (string.IsNullOrWhiteSpace(view.Tag))
            {
                valid = false;
                msg += "- You must enter a Tag for Pet\n";
            }

            if (string.IsNullOrWhiteSpace(view.Breed))
            {
                valid = false;
                msg += "- You must enter Breed\n";
            }

            if (view.SpeciesID == 0)
            {
                valid = false;
                msg += "- You must select a Species\n";
            }

            if (!valid)
            {
                await Jeeves.ShowMessage("Error", msg);
            }

            return valid;
        }


        //Delete button to delete records of pet
        private async void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            string title = "Confirm Delete";
            string msg = "Are You Sure to Delete" + view.Name + "??";

            ContentDialogResult choice = await Jeeves.ConfirmDialog(title, msg); // Ask user to confirm
            if (choice == ContentDialogResult.Secondary) // Secondary = Yes
            {
                try
                {
                    int result = await _petRepository.DeletePet(view); // Delete from DB
                    if (result == 0)
                    {
                        await Jeeves.ShowMessage("Error", "Could not delete " + view.Name);
                    }
                    Frame.GoBack(); // Return to MainPage
                }
                catch (Exception ex)
                {
                    await Jeeves.HandleDBException(ex); // Handle DB errors
                }
            }
        }


        //Cancel button navigate to mainpage
        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            Frame.GoBack(); // Return to mainpage without saving
        }


    }
}
