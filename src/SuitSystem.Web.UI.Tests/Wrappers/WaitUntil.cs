using MvbaCore.ApplicationConfiguration;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.InversionOfControl;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
	public static class WaitUntil
	{
		private static string _baseUrl;
		public static string BaseUrl => _baseUrl ?? (_baseUrl = IoCUtility.GetInstance<IApplicationConfigurationSettingProvider>().GetSetting(ApplicationConfigurationKeys.WebServerBaseUrl));

		public static void EnterprisePropertyAccountIsEditable(string jurisdictionKey, string accountNumber)
        {
            // var partialUrl = $"/{nameof(AccountsController).Replace("Controller","")}/{nameof(AccountsController.GetEnterprisePropertyAccountDetails)}/{EnterprisePropertyAccount.CreateEnterprisePropertyAccountId(jurisdictionKey, accountNumber)}";
            //
            // var fullUrl = BaseUrl + partialUrl; // Use this for logging
            // GetWithVerificationAndRetry(fullUrl, $"\"{accountNumber}\"")
            //     .GetAwaiter()
            //     .GetResult();
        }

        // /// <summary>
        // /// Calls a GET endpoint and retries for up to 30 seconds until the JSON response 
        // /// contains a specified verification string. Asserts failure using NUnit.
        // /// </summary>
        // /// <param name="fullUrl">The full URL of the GET endpoint.</param>
        // /// <param name="verificationString">The string to look for in the JSON response.</param>
        // private static async Task GetWithVerificationAndRetry(string fullUrl, string verificationString)
        // {
        //     // The maximum time (in milliseconds) to keep trying before giving up.
        //     const int MaxWaitTimeMs = 30000; // 30 seconds
        //
        //     // The delay between retry attempts.
        //     const int RetryDelayMs = 1000; // 1 second
        //
        //     var startTime = DateTime.UtcNow;
        //
        //     using (var client = new HttpClient())
        //     {
        //         while ((DateTime.UtcNow - startTime).TotalMilliseconds < MaxWaitTimeMs)
        //         {
        //             try
        //             {
        //                 // 1. Make the GET request
        //                 // Using .GetAsync() is the standard way to make a GET request.
        //                 var response = await client.GetAsync(fullUrl);
        //
        //                 // Throw an exception for 4xx (Client Error) or 5xx (Server Error) status codes.
        //                 response.EnsureSuccessStatusCode();
        //
        //                 // 2. Read the response content as a string (it should be the JSON string)
        //                 var jsonResponse = await response.Content.ReadAsStringAsync();
        //
        //                 // 3. Verify the string presence
        //                 if (jsonResponse.Contains(verificationString))
        //                 {
        //                     // Success! Found the string, so we return and the test passes.
        //                     return;
        //                 }
        //             }
        //             catch (HttpRequestException ex)
        //             {
        //                 // Catch request errors (like connection refusal, DNS failure, or 4xx/5xx status codes
        //                 // caught by EnsureSuccessStatusCode).
        //                 Console.WriteLine($"Request to {fullUrl} failed: {ex.Message}. Retrying...");
        //             }
        //             catch (Exception ex)
        //             {
        //                 // Catch other potential errors, like reading the content.
        //                 Console.WriteLine($"An unexpected error occurred: {ex.Message}. Retrying...");
        //             }
        //
        //             // 4. Wait before the next retry to prevent flooding the server.
        //             await Task.Delay(RetryDelayMs);
        //         }
        //     }
        //
        //     // If the loop completes without finding the string after 30 seconds, fail the test.
        //     // This is the required NUnit assertion call.
        //     Assert.Fail($"Verification string '{verificationString}' not found in response from {fullUrl} within 30 seconds.");
        // }
    }
}