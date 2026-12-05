namespace rustles_platform.Client.Features.Chat.Services.Api
{
    public enum APIRESPONSECODE { OK, FAIL, MALFORMED, HIGHLOAD, RETRY, UNAUTHORIZED, RATELIMITED, USERBANNED, INTERNALERROR, NETWORKERROR }
    public record RustlesGeoResponse(APIRESPONSECODE code, TimeSpan? retryInterval);
    public record Position(double latti, double longi);
    public record LoadFail(int extension, TimeSpan? recommended);
    public enum Progress { Retry30, Retry60, Retry120, Failed }
    public interface IRustlesGeoApi
    {
        public Task<RustlesGeoResponse> EnqueUserPosition(Position position);
        public Task<RustlesGeoResponse> EnqueWithRetry(Position position, Action<Progress> action);
    }

}
