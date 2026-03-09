using System;
using System.Collections.Generic;
using System.Linq;
using Vet_Details.Utilities;
using VetLibrary.Data;
using VetLibrary.Models;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;

// The Blank Page item template is documented at https://go.microsoft.com/fwlink/?LinkId=402352&clcid=0x409

namespace Vet_Details
{
    /// <summary>
    /// MainPage is the landing page of the app. It displays a list of pets and allows filtering and navigation to details.
    /// </summary>
    public sealed partial class MainPage : Page
    {
        // Repositories to handle database operations for Pets and Species
        private readonly PetRepository _petRepository;
        private readonly SpeciesRepository _speciesRepository;

        public MainPage()
        {
            this.InitializeComponent();
            _petRepository = new PetRepository(Jeeves.ConnectionString); // Set up Pet repository with DB connection
            _speciesRepository = new SpeciesRepository(Jeeves.ConnectionString); // Set up Species repository
            FillDropDowns(); // Populate combo boxes and filters
        }

        // Populates dropdowns and initializes filters
        private async void FillDropDowns()
        {
            progRing.IsActive = true; // Show loading indicator

            try
            {
                // Load species from database
                List<Lookup> species = (await _speciesRepository.GetSpecies()).ToList();

                // Add a default option for "All Species" at the top
                species.Insert(0, new Lookup { ID = 0, DisplayText = "- All Species" });

                cboSpecies.ItemsSource = species; // Bind species list to combo box

                // Clear filter text boxes
                txtNameFilter.Text = "";
                txtOwnerFilter.Text = "";

                // Show pets without applying any filter
                ShowPets(false);
            }
            catch (Exception ex)
            {
                // Handle any database errors gracefully
                await Jeeves.HandleDBException(ex);
            }
            finally
            {
                progRing.IsActive = false; // Hide loading indicator
            }
        }

        // Display pets in the GridView, optionally applying filters
        private async void ShowPets(bool ApplyFilter)
        {
            progRing.IsActive = true; // Show loading indicator

            try
            {
                IEnumerable<Pet> pets;

                if (ApplyFilter)
                {
                    // Handle nullable CalendarDatePicker safely
                    DateTime dobMin = cdpMinDate.Date.HasValue ? cdpMinDate.Date.Value.Date : DateTime.MinValue;
                    DateTime dobMax = cdpMaxDate.Date.HasValue ? cdpMaxDate.Date.Value.Date : DateTime.MaxValue;

                    // Ensure min DOB is not after max DOB
                    if (dobMin > dobMax)
                    {
                        await Jeeves.ShowMessage("Error", "The minimum DOB cannot after the maximum DOB");
                        return;
                    }

                    int? selectedSpecies = (int?)cboSpecies.SelectedValue;

                    // Validate Owner filter input (must be numeric if entered)
                    if (!string.IsNullOrEmpty(txtOwnerFilter.Text) && !int.TryParse(txtOwnerFilter.Text, out _))
                    {
                        await Jeeves.ShowMessage("Error", "Please enter a valid number for Owner Filter");
                        return;
                    }

                    // Fetch pets based on filters
                    pets = await _petRepository.GetAllPetByX(
                                                            selectedSpecies.GetValueOrDefault(),
                                                            txtNameFilter.Text,
                                                            dobMin,
                                                            dobMax,
                                                            txtOwnerFilter.Text);

                    // Show summary of filtered results
                    txtListSummary.Text = $"Total of {pets.Count()} Pets match the filter.";
                }
                else
                {
                    // Fetch all pets if no filter is applied
                    pets = await _petRepository.GetPets();

                    // Set min and max dates for calendar pickers
                    if (pets.Any())
                    {
                        cdpMinDate.Date = pets.Min(p => p.DOB);
                        cdpMaxDate.Date = pets.Max(p => p.DOB);
                    }

                    txtListSummary.Text = $"Total of {pets.Count()} Pets in the database";
                }

                // Bind the pets to the GridView and order them by name
                petList.ItemsSource = pets.OrderBy(e => e.Name);
            }
            catch (Exception ex)
            {
                await Jeeves.HandleDBException(ex); // Handle DB errors
            }
            finally
            {
                progRing.IsActive = false; // Hide loading indicator
            }

        }

        // Filter button clicked
        public void btnFilter_Click(object sender, RoutedEventArgs e)
        {
            ShowPets(true); // Apply filter
        }

        // Clear button clicked
        public void btnClear_Click(object sender, RoutedEventArgs e)
        {
            cboSpecies.SelectedIndex = 0; // Reset species dropdown
            txtNameFilter.Text = string.Empty; // Clear name filter
            txtOwnerFilter.Text = string.Empty; // Clear owner filter

            ShowPets(false); // Show all pets
        }

        // Item clicked in the GridView
        public void petGridView_ItemClick(object sender, ItemClickEventArgs e)
        {
            // Navigate to details page for the clicked pet
            Frame.Navigate(typeof(DetailsPage), (Pet)e.ClickedItem);
        }

        // Add button clicked
        public void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            // Create a new Pet with default DOB
            Pet newPet = new Pet
            {
                DOB = DateTime.Today.AddYears(-16) // Default to 16 years ago
            };
            Frame.Navigate(typeof(DetailsPage), newPet); // Navigate to details page
        }

        // Refresh button clicked
        public void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            FillDropDowns(); // Re-populate dropdowns and refresh pet list
        }

    }
}


