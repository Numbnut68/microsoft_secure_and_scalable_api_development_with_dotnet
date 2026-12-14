using TechHive.UserManagementApi.Models;

namespace TechHive.UserManagementApi.Validation
{
    public static class UserValidator
    {
        public static string? Validate(User user)
        {
            if (string.IsNullOrWhiteSpace(user.FirstName))
                return "First name cannot be empty.";

            if (string.IsNullOrWhiteSpace(user.LastName))
                return "Last name cannot be empty.";

            if (string.IsNullOrWhiteSpace(user.Department))
                return "Department cannot be empty.";

            return null;
        }
    }
}