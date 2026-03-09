namespace VetLibrary.Models
{
    // This class is used to store simple lookup data
    // For example, it can represent a species or category in a dropdown list
    public class Lookup
    {
        // Unique identifier for the lookup item
        public int ID { get; set; }

        // Display text for showing in UI elements like ComboBox or ListBox
        public string DisplayText { get; set; }
    }
}
