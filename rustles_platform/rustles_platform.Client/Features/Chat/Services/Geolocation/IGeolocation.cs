using rustles_platform.Client.Features.Chat.DTOs;

namespace rustles_platform.Client.Features.Chat.Services.Geolocation
{
    public interface IGeolocation
    {
        public ValueTask<UserConsent?> AssertUserGeolocationConsent(TimeSpan userWaitInterval, TimeSpan cachedAge, bool highAccurazy);
    }

}
