namespace PARABANK.TEST.locators
{
    public class RegisterLocators
    {
        public string FirstNameField => "#customer\\.firstName";
        public string LastNameField => "#customer\\.lastName";
        public string AddressField => "#customer\\.address\\.street";
        public string CityField => "#customer\\.address\\.city";
        public string StateField => "#customer\\.address\\.state";
        public string ZipCodeField => "#customer\\.address\\.zipCode";
        public string PhoneField => "#customer\\.phoneNumber";
        public string SSNField => "#customer\\.ssn";
        public string UsernameField => "#customer\\.username";
        public string PasswordField => "#customer\\.password";
        public string ConfirmPasswordField => "#repeatedPassword";
        public string RegisterButton => "input[value='Register']";
        public string ErrorMessage => "span.error";
    }
}