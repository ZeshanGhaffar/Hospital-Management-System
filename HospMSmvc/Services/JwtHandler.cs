using System.Net.Http.Headers;

namespace HospMSmvc.Services;

public class JwtHandler : DelegatingHandler
{
    private readonly IHttpContextAccessor _contextAccessor;
    public JwtHandler(IHttpContextAccessor contextAccessor)
    {
        _contextAccessor = contextAccessor;
    }
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var token = _contextAccessor.HttpContext.Session.GetString("JWToken");
        if (!string.IsNullOrEmpty(token))
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }
        return await base.SendAsync(request, cancellationToken);
    }
}
