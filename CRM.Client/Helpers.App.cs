using System.Security.Cryptography.X509Certificates;

namespace CRM.Client;

public static partial class Helpers
{
    public static Dictionary<string, List<string>> AppIcons {
        get {
            Dictionary<string, List<string>> icons = new Dictionary<string, List<string>> {
                { "fa:fa-solid fa-home", new List<string> { "IconName1", "IconName2" }},
            };

            return icons;
        }
    }

    public static bool AllowAnonymousAccessApp(string pagename)
    {
        bool output = false;

        // Do any checks for custom page names in your app that should allow anonymous access.
        switch (StringLower(pagename)) {
            case "this":
            case "orthis":
                output = true;
                break;
        }

        return output;
    }

    private static Dictionary<string, string> AppHeaders {
        get {
            Dictionary<string, string> output = new Dictionary<string, string>();

            // Add any app-specific headers to send with the GetOrPost method.

            return output;
        }
    }

    public static List<string> AppHideLoginButton {
        get {
            List<string> output = new List<string>();

            // Add any page names where you want to hide the Login button on the top menu bar
            // when a user is not logged in. This is called from the ShowLoginButton property
            // in the NavigationMenu.razor page.

            return output;
        }
    }

    public static string ApplicationDomain {
        get {
            // Use this to return your custom domain name if needed for use in the ValidateRedirect method.
            return "";
        }
    }

    public static bool AppMethod()
    {
        return true;
    }

    // {{ModuleItemStart:Tags}}
    public static List<DataObjects.Tag> AvailableTagListApp(string? Module, List<Guid> ExcludeTags)
    {
        var output = new List<DataObjects.Tag>();

        if (!String.IsNullOrWhiteSpace(Module)) {
            switch (Module) {
                //case DataObjects.TagModule.AppTagType:
                //    output = Model.Tags.Where(x => !ExcludeTags.Contains(x.TagId) && x.UseInAppTagType == true)
                //        .OrderBy(x => x.Name)
                //        .ToList();
                //    break;

                default:
                    break;
            }
        }

        return output;
    }
    // {{ModuleItemEnd:Tags}}

    /// <summary>
    /// Called from the MainLayout DialogClose method
    /// </summary>
    public static void DialogClosedApp()
    {

    }

    /// <summary>
    /// Called from the Helpers.ForceModelUpdates method to force any app-specific model updates.
    /// </summary>
    private static void ForceModelUpdatesApp()
    {

    }

    private static List<string> GetDeletedRecordTypesApp()
    {
        var output = new List<string>();

        // Add any app-specific deleted record types here.

        return output;
    }

    /// <summary>
    /// Gets the deleted records for a specific app type.
    /// </summary>
    /// <param name="deletedRecords">The DeletedRecords object.</param>
    /// <param name="type">The item type.</param>
    /// <returns>A nullable list of DeletedRecordItem objects.</returns>
    public static List<DataObjects.DeletedRecordItem>? GetDeletedRecordsForAppType(DataObjects.DeletedRecords deletedRecords, string type)
    {
        List<DataObjects.DeletedRecordItem>? output = null;

        switch (StringLower(type)) {
            //case "this":
            //    output = deletedRecords.That;
            //    break;

            default:
                break;
        }

        return output;
    }

    /// <summary>
    /// Gets the language tag for deleted records based on the app type.
    /// </summary>
    /// <param name="type">The item type.</param>
    /// <returns>The language tag for the item type.</returns>
    public static string GetDeletedRecordsLanguageTagForAppType(string type)
    {
        string output = String.Empty;

        switch (StringLower(type)) {
            //case "this":
            //    output = "That";
            //    break;

            default:
                break;
        }

        return output;
    }

    /// <summary>
    /// Method is called from the MainLayout page in the LocationChanged method.
    /// </summary>
    public static void LocationChangedApp()
    {

    }

    /// <summary>
    /// Method is called from the MainLayout page to do any app-specific initialization.
    /// </summary>
    /// <returns></returns>
    public static async Task MainLayoutOnInitializedAsyncApp()
    {
        await Task.Delay(0); // Simulate a delay since this method has to be async. This can be removed once you implement your await logic.
    }

    public static List<DataObjects.MenuItem> MenuItemsApp {
        get {
            // Add any app-specific top-level menu items here.
            var output = new List<DataObjects.MenuItem>();

            // Sample
            //if (Model.User.Admin) {
            //    output.Add(new DataObjects.MenuItem {
            //        Title = "My Custom Menu Item",
            //        Icon = "Home",
            //        PageNames = new List<string> { "myitems", "editmyitem" },
            //        SortOrder = 1000,
            //        url = Helpers.BuildUrl("MyItems"),
            //        AppAdminOnly = false,
            //    });
            //}

            return output;
        }
    }

    public static List<DataObjects.MenuItem> MenuItemsAdminApp {
        get {
            // Add any app-specific admin menu items here.
            var output = new List<DataObjects.MenuItem>();

            return output;
        }
    }

    public static async Task ProcessSignalRUpdateApp(DataObjects.SignalRUpdate update)
    {
        // Process any SignalR updates specific to your app here. See the main ProcessSignalRUpdate method for an example in the MainLayout.razor page.

        if (update != null && (update.TenantId == null || update.TenantId == Model.TenantId)) {
            var itemId = update.ItemId;
            string message = update.Message.ToLower();
            var userId = update.UserId;

            switch (update.UpdateType) {
                default:
                    // Since this is called only from the default method in the main handler here,
                    // we can assume that the update type is not recognized by this app.
                    await Helpers.ConsoleLog("Unknown SignalR Update Type Received");
                    break;
            }
        }
    }

    public static async Task ProcessSignalRUpdateAppUndelete(DataObjects.SignalRUpdate update)
    {
        await Task.Delay(0); // Simulate a delay since this method has to be async. This can be removed once you implement your await logic.

        switch (Helpers.StringLower(update.Message)) {
            case "this":
                // Add code to reload your app-specific data based on the undelete type.
                break;
        }
    }

    private async static Task ReloadModelApp(DataObjects.BlazorDataModelLoader? blazorDataModelLoader)
    {
        // Called from the main ReloadModel method in Helpers to load app-specific data.
    }

    private static void UpdateModelDeletedRecordCountsForAppItems(DataObjects.DeletedRecords deletedRecords)
    {
        // Model.DeletedRecordCounts.MyValue = deletedRecords.MyValue.Count();
    }
}