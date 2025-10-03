using Microsoft.AspNetCore.Identity;

namespace TaskMaster.API.Utilities
{
    public class Errors
    {
        public static IDictionary<string, string[]> IdentityErrorsToModelStateDictionary(IEnumerable<IdentityError> errors)
        {
            var errorDictionary = new Dictionary<string, string[]>();

            foreach (var error in errors)
            {
                string key;

                if (error.Code.StartsWith("Password"))
                {
                    key = "Password";
                }
                else if (error.Code.Contains("Email"))
                {
                    key = "Email";
                }
                else
                {
                    key = "IdentityError";
                }

                if (errorDictionary.ContainsKey(key))
                {
                    errorDictionary[key] = errorDictionary[key].Append(error.Description).ToArray();
                }
                else
                {
                    errorDictionary.Add(key, new[] { error.Description });
                }
            }

            return errorDictionary;
        }
    }
}