namespace SauceDemoUiTests.Helpers
{
    /// <summary>Тест деректері мен күтілетін хабарламалар бір жерде сақталады.</summary>
    public static class TestData
    {
        public const string BaseUrl = "https://www.saucedemo.com/";

        public const string StandardUser = "standard_user";
        public const string LockedUser = "locked_out_user";
        public const string Password = "secret_sauce";
        public const string WrongPassword = "wrong_password";

        public const string ErrWrongCredentials =
            "Epic sadface: Username and password do not match any user in this service";
        public const string ErrUsernameRequired = "Epic sadface: Username is required";
        public const string ErrPasswordRequired = "Epic sadface: Password is required";
        public const string ErrLockedOut = "Epic sadface: Sorry, this user has been locked out.";

        public const string ErrFirstNameRequired = "Error: First Name is required";
        public const string ErrPostalCodeRequired = "Error: Postal Code is required";

        public const string Backpack = "Sauce Labs Backpack";
        public const string BikeLight = "Sauce Labs Bike Light";
        public const decimal BackpackPrice = 29.99m;
        public const decimal BikeLightPrice = 9.99m;
        public const string OrderCompleteHeader = "Thank you for your order!";
    }
}
