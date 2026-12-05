using System.Net.Http.Json;
using rustles_platform.Client.Shared.Http;

namespace rustles_platform.Client.Features.Chat.Services.Api
{
    public class RustlesGeoApi : IRustlesGeoApi
    {
        readonly AuthenticatedApi _api;
        readonly ILogger<RustlesGeoApi> _logger;
        private const string apiPath = "api/ConnectMunip";
        private TimeSpan _highLoadSpan = TimeSpan.FromSeconds(30);

        public RustlesGeoApi(AuthenticatedApi api, ILogger<RustlesGeoApi> logger)
        {
            _api = api;
            _logger = logger;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="position"></param>
        /// <returns>OK -> enqued; 
        ///         Unauthorized -> user not signed in, or doesnt exist in db; 
        ///         Highload -> Call retry; 
        ///         Malformed -> null values; 
        ///         Ratelimited -> retry in 5-10 mins;
        ///         InternalError -> something is very fishy, shouldnt happen;
        ///         NetworkError -> no internet?
        ///         </returns>
        public async Task<RustlesGeoResponse> EnqueUserPosition(Position position)
        {
            try
            {
                using var result = await _api.PostAsync(apiPath, position);
                if (result.IsSuccessStatusCode)
                    return new RustlesGeoResponse(APIRESPONSECODE.OK, null);

                if (result.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                    return new RustlesGeoResponse(APIRESPONSECODE.UNAUTHORIZED, null);

                if (result.StatusCode == System.Net.HttpStatusCode.InternalServerError)
                {
                    var loadFail = await result.Content.ReadFromJsonAsync<LoadFail>();
                    return new RustlesGeoResponse(APIRESPONSECODE.HIGHLOAD, loadFail?.recommended);
                }

                if (result.StatusCode == System.Net.HttpStatusCode.UnprocessableEntity)
                    return new RustlesGeoResponse(APIRESPONSECODE.MALFORMED, null);

                return new RustlesGeoResponse(APIRESPONSECODE.RATELIMITED, null);
            }
            catch (NullReferenceException ex)
            {
                _logger.LogError("Request caused API to not respond with body {0}", ex);
                return new RustlesGeoResponse(APIRESPONSECODE.INTERNALERROR, null);
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError("Failed to contact Rustles Servers {0}", ex);
                return new RustlesGeoResponse(APIRESPONSECODE.NETWORKERROR, null);
            }
        }

        public async Task<RustlesGeoResponse> EnqueWithRetry(Position position, Action<Progress> progressCallback)
        {
            var result = await EnqueUserPosition(position);

            if (result.code == APIRESPONSECODE.USERBANNED
                || result.code == APIRESPONSECODE.MALFORMED
                || result.code == APIRESPONSECODE.INTERNALERROR
                || result.code == APIRESPONSECODE.RATELIMITED)
                return result;

            RustlesGeoResponse response;
            if (result.code == APIRESPONSECODE.HIGHLOAD)
            {
                return await HighLoadHandle(position, progressCallback, 0, _highLoadSpan);
            }
            if (result.code == APIRESPONSECODE.RETRY)
            {
                progressCallback(Progress.Retry30);
                await Task.Delay(result.retryInterval ?? _highLoadSpan);
                response = await EnqueUserPosition(position);
                if (response.code != APIRESPONSECODE.OK)
                    return response;
            }
            return new RustlesGeoResponse(APIRESPONSECODE.OK, TimeSpan.FromMinutes(30));
        }

        private async Task<RustlesGeoResponse> HighLoadHandle(Position position, Action<Progress> callback, int stage, TimeSpan span)
        {

            RustlesGeoResponse response;
            callback((Progress)stage);
            await Task.Delay(span);
            response = await EnqueUserPosition(position);
            if (response.code == APIRESPONSECODE.HIGHLOAD && stage < 4)
                response = await HighLoadHandle(position, callback, ++stage, span * stage);
            else if (response.code == APIRESPONSECODE.OK)
                return response;
            return new RustlesGeoResponse(APIRESPONSECODE.RATELIMITED, TimeSpan.FromMinutes(30));
        }
    }
}
