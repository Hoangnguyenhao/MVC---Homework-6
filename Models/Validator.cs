using System.Text.RegularExpressions;

namespace StudentApp.Validation
{
    public static class Validator
    {
        public static bool IsEmpty(string input) => string.IsNullOrWhiteSpace(input);
        public static bool IsEmail(string input) => Regex.IsMatch(input ?? "", @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        public static bool IsPhone(string input) => Regex.IsMatch(input ?? "", @"^[0-9]{9,11}$");
    }
}
