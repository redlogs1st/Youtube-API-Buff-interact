using System.Net.Http;
using static YoutubeAPI_CommentLike.Models.UserDatatype;

namespace YoutubeAPI_CommentLike.API
{
    public class SMMFollowsApiClient
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;

        public SMMFollowsApiClient(string apiKey = "4afd833f098165cbd29eafe496f7c2d1", string url = "https://smmfollows.com/api/v2/")
        {
            _httpClient = new()
            {
                BaseAddress = new Uri(url)
            };
            _apiKey = apiKey ?? throw new ArgumentNullException(nameof(apiKey), "API key cannot be null.");

        }

        public async Task<bool> IsApiKeyValid()
        {
            try
            {
                string requestUrl = $"{_httpClient.BaseAddress}?key={_apiKey}&action=balance";
                HttpResponseMessage response = await _httpClient.PostAsync(requestUrl, null);

                return response.IsSuccessStatusCode;
            }
            catch (HttpRequestException)
            {
                return false;
            }
        }
        public async Task<string?> GetServiceListAsync()
        {
            try
            {
                if (string.IsNullOrEmpty(_apiKey))
                {
                    throw new InvalidOperationException("API key is not set.");
                }

                string requestUrl = $"{_httpClient.BaseAddress}?key={_apiKey}&action=services";
                HttpResponseMessage response = await _httpClient.PostAsync(requestUrl, null);
                if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    return null;
                }

                response.EnsureSuccessStatusCode();

                string content = await response.Content.ReadAsStringAsync();
                return content;
            }
            catch (HttpRequestException)
            {

                return null;
            }
        }

        public async Task<string?> GetBalanceAsync()
        {
            try
            {
                if (string.IsNullOrEmpty(_apiKey))
                {
                    throw new InvalidOperationException("API key is not set.");
                }

                string requestUrl = $"{_httpClient.BaseAddress}?key={_apiKey}&action=balance";
                HttpResponseMessage response = await _httpClient.PostAsync(requestUrl, null);
                if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    return null;
                }

                response.EnsureSuccessStatusCode();
                string content = await response.Content.ReadAsStringAsync();
                return content;
            }
            catch (HttpRequestException)
            {
                return null;
            }
        }

       

        public async Task<string?> PostActionAsync(ApiCommentsLikeRequest api, ActionUser action)
        {
            try
            {
                if (string.IsNullOrEmpty(_apiKey))
                {
                    return null;
                }

                // Create request URL based on action type  
                string requestUrl = string.Empty;
                switch (action)
                {
                    case ActionUser.Addcomment:
                        requestUrl = api.RU_CustomComment();
                        break;
                    case ActionUser.Addlike:
                        requestUrl = api.RU_CommentLikes();
                        break;
                    case ActionUser.CheckOrderStatus:
                        requestUrl = api.RU_CheckOrderStatus();
                        break;
                    default:
                        break;
                }

                HttpResponseMessage response = await _httpClient.PostAsync(requestUrl, null);
                if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    return null;
                }

                response.EnsureSuccessStatusCode();

                string content = await response.Content.ReadAsStringAsync();
                return content;
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}