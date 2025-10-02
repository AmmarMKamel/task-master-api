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
                else
                {
                    key = "IdentityError";
                }

                if (errorDictionary.ContainsKey(key))
                {
                    var existingMessages = errorDictionary[key];
                    var newMessages = new string[existingMessages.Length + 1];
                    existingMessages.CopyTo(newMessages, 0);
                    newMessages[existingMessages.Length] = error.Description;
                    errorDictionary[key] = newMessages;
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
