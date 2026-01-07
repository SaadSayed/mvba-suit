using System;
using System.Net.Http;
using System.Text;
using JetBrains.Annotations;

using MvbaCore;

namespace SuitSystem.Core.Messaging
{
    public interface IWebServiceClient
    {
        Tuple<string, Notification> Post(string url, string data, string contentType);
        Tuple<string, Notification> Post(string url, string contentType);
        Tuple<string, Notification> PostDataContract(string url, string data, string contentType);
    }

    [UsedImplicitly]
    public class WebServiceClient : IWebServiceClient
    {
        private static readonly HttpClientHandler Handler = new HttpClientHandler
        {
            UseDefaultCredentials = true // Equivalent to CredentialCache.DefaultCredentials
        };

        private static readonly HttpClient Client = new HttpClient(Handler);

        private static Tuple<string, Notification> GetResponse(HttpResponseMessage response)
        {
            try
            {
                var responseContentTask = response.Content.ReadAsStringAsync();
                responseContentTask.Wait();
                var responseContent = responseContentTask.Result;
                return new Tuple<string, Notification>(responseContent, Notification.Empty);
            }
            catch (Exception ex)
            {
                var notification = Notification.ErrorFor("Failed to read response: " + ex.Message);
                notification.Add(Notification.InfoFor(ex.StackTrace));
                return new Tuple<string, Notification>(null, notification);
            }
        }

        private static Tuple<string, Notification> HandleException(Exception exception)
        {
            var notification = Notification.ErrorFor("Remote threw Exception: " + exception.Message);
            notification.Add(Notification.InfoFor(exception.StackTrace));
            return new Tuple<string, Notification>(null, notification);
        }

        public Tuple<string, Notification> Post(string url, string content, string contentType)
        {
            try
            {
                var contentObj = new StringContent(content, Encoding.ASCII, contentType);
                var responseTask = Client.PostAsync(url, contentObj);
                responseTask.Wait();
                var response = responseTask.Result;
                return GetResponse(response);
            }
            catch (Exception ex)
            {
                return HandleException(ex);
            }
        }

        public Tuple<string, Notification> Post(string url, string contentType)
        {
            try
            {
                var contentObj = new StringContent(string.Empty, Encoding.ASCII, contentType);
                var responseTask = Client.PostAsync(url, contentObj);
                responseTask.Wait();
                var response = responseTask.Result;
                return GetResponse(response);
            }
            catch (Exception ex)
            {
                return HandleException(ex);
            }
        }

        public Tuple<string, Notification> PostDataContract(string url, string content, string contentType)
        {
            return Post(url, content, contentType);
        }
    }

}