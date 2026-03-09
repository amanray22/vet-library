using System;
using System.Threading.Tasks;
using Windows.UI.Xaml.Controls;

namespace Vet_Details.Utilities
{
    // This is a helper class to centralize common utility methods like messages, confirmations, and error handling
    internal static class Jeeves
    {
        // Connection string for local SQL Server Express instance
        private static string connectionString =
            @"Data Source =.\SQLEXPRESS;Initial Catalog =VetOfficeFP;Integrated Security = true";

        // Public getter to provide access to the connection string
        public static string ConnectionString => connectionString;

        /// <summary>
        /// Show a simple message dialog to the user
        /// </summary>
        /// <param name="title"></param>
        /// <param name="msg"></param>
        /// <returns></returns>
        internal static async Task ShowMessage(string title, string msg)
        {
            ContentDialog dialogue = new ContentDialog()
            {
                Title = title,
                Content = msg,
                PrimaryButtonText = "OK",
                DefaultButton = ContentDialogButton.Primary
            };
            await dialogue.ShowAsync(); //show dialog asynchronously
        }

        /// <summary>
        /// Ask the user to confirm an action  to avoid accidental data loss
        /// </summary>
        /// <param name="title">Dialog title</param>
        /// <param name="msg">Message to show</param>
        /// <returns>ContentDialogResult indicating which button was pressed</returns>
        internal static async Task<ContentDialogResult> ConfirmDialog(string title, string msg)
        {
            ContentDialog dialogue = new ContentDialog()
            {
                Title = title,
                Content = msg,
                PrimaryButtonText = "NO",      // Default is NO to prevent accidental deletion
                SecondaryButtonText = "Yes",   // User must  confirm
                DefaultButton = ContentDialogButton.Primary
            };
            ContentDialogResult result = await dialogue.ShowAsync();
            return result;
        }


        /// <summary>
        /// Handles database-related exceptions and provides friendly messages to the user
        /// </summary>
        /// <param name="ex">Exception to handle</param>
        /// <returns></returns>
        internal static async Task HandleDBException(Exception ex)
        {
            string errMsg = ex.Message ?? ex.GetBaseException().Message;

            int index = errMsg.IndexOf(" at ");
            errMsg = index > 0 ? errMsg.Substring(0, index) : errMsg;

            // Check for common connection/authentication issues
            if (errMsg.Contains("SSPI context") || errMsg.Contains("Integrated authentication"))
            {
                await ShowMessage("Error", "You need to enable Enterprise Authentication in Capabilities.");
            }
            else if (errMsg.Contains("Server"))
            {
                await ShowMessage("Error", "Could not connect to the database server, Are you using the correct connection string?");
            }
            else if (errMsg.Contains("open database"))
            {
                await ShowMessage("Error", "Cannot open the database. Did you create it? If you didn't then create it and if you did then check connection string");
            }
            else
            {
                await ShowMessage("Error", "Could not complete Operation" + errMsg);
            }
        }
    }
}
