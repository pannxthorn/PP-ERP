using Newtonsoft.Json;
using PP_ERP.DTO.BaseDTO;
using PP_ERP.WEB.Services.Auth;
using System.Net.Http.Headers;
using System.Text;

namespace PP_ERP.WEB.Services.Base
{
    public class RestCommon
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly AuthSession _authSession;

        public RestCommon(IHttpClientFactory httpClientFactory, AuthSession authSession)
        {
            _httpClientFactory = httpClientFactory;
            _authSession = authSession;
        }

        private HttpClient InitHttpClient(PARAM_REST_REQUEST args)
        {
            var client = _httpClientFactory.CreateClient();

            // Use the token passed in the request, otherwise the signed-in user's token
            var accessToken = !string.IsNullOrEmpty(args.ACCESS_TOKEN) ? args.ACCESS_TOKEN : _authSession.AccessToken;

            if (!string.IsNullOrEmpty(accessToken))
            {
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", accessToken);
            }

            // Company/branch chosen in the topbar: documents and running numbers are scoped by it
            if (_authSession.WorkCompanyId is int companyId)
            {
                client.DefaultRequestHeaders.TryAddWithoutValidation(WorkContext.CompanyHeader, companyId.ToString());
            }
            if (_authSession.WorkBranchId is int branchId)
            {
                client.DefaultRequestHeaders.TryAddWithoutValidation(WorkContext.BranchHeader, branchId.ToString());
            }

            foreach (var header in args.HEADER)
            {
                client.DefaultRequestHeaders.TryAddWithoutValidation(header.Key, header.Value);
            }

            return client;
        }

        /// <summary>When the API rejects the token (expired or invalid), sign out and go to the login page.</summary>
        private async Task HandleUnauthorizedAsync(PARAM_REST_REQUEST args, HttpResponseMessage res)
        {
            if (res.StatusCode != System.Net.HttpStatusCode.Unauthorized) return;
            if (args.ROUTE.TrimStart('/').StartsWith("api/auth/login", StringComparison.OrdinalIgnoreCase)) return;

            await _authSession.SignOutAsync();
        }

        private string UrlCombine(string domain, string route)
        {
            return $"{domain.TrimEnd('/')}/{route.TrimStart('/')}";
        }

        public async Task<RESULT_REST_RESPONSE<T>> GetAsync<T>(PARAM_REST_REQUEST args)
        {
            var result = new RESULT_REST_RESPONSE<T>();
            try
            {
                using var client = InitHttpClient(args);
                var url = UrlCombine(args.DOMAIN_URL, args.ROUTE);

                HttpResponseMessage res;

                if (args.BODY == null)
                {
                    res = await client.GetAsync(url);
                }
                else
                {
                    string payload = args.AUTO_SERIALIZE_OBJECT_REQUEST_BODY ? JsonConvert.SerializeObject(args.BODY) : (string)(args.BODY ?? string.Empty);

                    var request = new HttpRequestMessage
                    {
                        Method = HttpMethod.Get,
                        RequestUri = new Uri(url),
                        Content = new StringContent(payload, Encoding.UTF8, "application/json"),
                    };

                    res = await client.SendAsync(request).ConfigureAwait(false);
                }

                await HandleUnauthorizedAsync(args, res);

                result.IS_SUCCESS = res.IsSuccessStatusCode;
                result.STATUS_CODE = res.StatusCode;
                result.RESULT_CONTENT = res.Content;

                if (res.IsSuccessStatusCode)
                {
                    var content = await res.Content.ReadAsStringAsync();
                    result.DATA = JsonConvert.DeserializeObject<T>(content);
                }

                return result;
            }
            catch (Exception)
            {
                result.IS_SUCCESS = false;
                return result;
            }
        }

        public async Task<RESULT_REST_RESPONSE<T>> PostAsync<T>(PARAM_REST_REQUEST args)
        {
            var result = new RESULT_REST_RESPONSE<T>();
            try
            {
                using var client = InitHttpClient(args);
                var url = UrlCombine(args.DOMAIN_URL, args.ROUTE);

                string payload = args.AUTO_SERIALIZE_OBJECT_REQUEST_BODY
                    ? JsonConvert.SerializeObject(args.BODY)
                    : (string)(args.BODY ?? string.Empty);

                var content = new StringContent(payload, Encoding.UTF8, "application/json");
                var res = await client.PostAsync(url, content);

                await HandleUnauthorizedAsync(args, res);

                result.IS_SUCCESS = res.IsSuccessStatusCode;
                result.STATUS_CODE = res.StatusCode;
                result.RESULT_CONTENT = res.Content;

                if (res.IsSuccessStatusCode)
                {
                    var resContent = await res.Content.ReadAsStringAsync();
                    result.DATA = JsonConvert.DeserializeObject<T>(resContent);
                }

                return result;
            }
            catch (Exception)
            {
                result.IS_SUCCESS = false;
                return result;
            }
        }

        public async Task<RESULT_REST_RESPONSE<T>> PutAsync<T>(PARAM_REST_REQUEST args)
        {
            var result = new RESULT_REST_RESPONSE<T>();
            try
            {
                using var client = InitHttpClient(args);
                var url = UrlCombine(args.DOMAIN_URL, args.ROUTE);

                string payload = args.AUTO_SERIALIZE_OBJECT_REQUEST_BODY
                    ? JsonConvert.SerializeObject(args.BODY)
                    : (string)(args.BODY ?? string.Empty);

                var content = new StringContent(payload, Encoding.UTF8, "application/json");
                var res = await client.PutAsync(url, content);

                await HandleUnauthorizedAsync(args, res);

                result.IS_SUCCESS = res.IsSuccessStatusCode;
                result.STATUS_CODE = res.StatusCode;
                result.RESULT_CONTENT = res.Content;

                if (res.IsSuccessStatusCode)
                {
                    var resContent = await res.Content.ReadAsStringAsync();
                    result.DATA = JsonConvert.DeserializeObject<T>(resContent);
                }

                return result;
            }
            catch (Exception)
            {
                result.IS_SUCCESS = false;
                return result;
            }
        }

        public async Task<RESULT_REST_RESPONSE<T>> PostMultipartAsync<T>(PARAM_REST_REQUEST args, MultipartFormDataContent formData)
        {
            var result = new RESULT_REST_RESPONSE<T>();
            try
            {
                using var client = InitHttpClient(args);
                var url = UrlCombine(args.DOMAIN_URL, args.ROUTE);
                var res = await client.PostAsync(url, formData);

                await HandleUnauthorizedAsync(args, res);

                result.IS_SUCCESS = res.IsSuccessStatusCode;
                result.STATUS_CODE = res.StatusCode;
                result.RESULT_CONTENT = res.Content;

                if (res.IsSuccessStatusCode)
                {
                    var content = await res.Content.ReadAsStringAsync();
                    result.DATA = JsonConvert.DeserializeObject<T>(content);
                }

                return result;
            }
            catch (Exception)
            {
                result.IS_SUCCESS = false;
                return result;
            }
        }

        public async Task<RESULT_REST_RESPONSE<T>> DeleteAsync<T>(PARAM_REST_REQUEST args)
        {
            var result = new RESULT_REST_RESPONSE<T>();
            try
            {
                using var client = InitHttpClient(args);
                var url = UrlCombine(args.DOMAIN_URL, args.ROUTE);

                var res = await client.DeleteAsync(url);

                await HandleUnauthorizedAsync(args, res);

                result.IS_SUCCESS = res.IsSuccessStatusCode;
                result.STATUS_CODE = res.StatusCode;
                result.RESULT_CONTENT = res.Content;

                if (res.IsSuccessStatusCode)
                {
                    var resContent = await res.Content.ReadAsStringAsync();
                    if (!string.IsNullOrEmpty(resContent))
                    {
                        result.DATA = JsonConvert.DeserializeObject<T>(resContent);
                    }
                }

                return result;
            }
            catch (Exception)
            {
                result.IS_SUCCESS = false;
                return result;
            }
        }
    }
}
