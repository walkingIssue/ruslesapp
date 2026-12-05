using Microsoft.JSInterop;

using rustles_platform.Client.Features.Chat.DTOs;

namespace rustles_platform.Client.Features.Chat.Services.Geolocation
{
    public class Geolocation : IGeolocation
    {
        readonly IJSRuntime _runtime;
        readonly ILogger<Geolocation> _logger;
        private const string ClientGeoLocationApiMethod = "RustlesGeo.assertGeolocationCompliance";
        public Geolocation(IJSRuntime runtime, ILogger<Geolocation> logger)
        {
            _runtime = runtime;
            _logger = logger;
        }
        public async ValueTask<UserConsent?> AssertUserGeolocationConsent(TimeSpan deviceWaitInterval, TimeSpan cachedAge, bool highAccurazy)
        {
            try
            {
                return await _runtime.InvokeAsync<UserConsent?>(ClientGeoLocationApiMethod, [deviceWaitInterval.TotalSeconds, cachedAge.TotalSeconds, highAccurazy]);
            }
            catch (Exception ex)
            {
                _logger.LogError("Compliance Timed out {0}", ex);
                return null;
            }
        }
    }
}
