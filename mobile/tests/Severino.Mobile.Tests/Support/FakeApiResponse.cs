using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using Refit;

namespace Severino.Mobile.Tests.Support;

internal sealed class FakeIApiResponse<T> : IApiResponse<T>
{
    public FakeIApiResponse(T? content, bool isSuccessStatusCode = true, ApiException? error = null)
    {
        Content = content;
        IsSuccessStatusCode = isSuccessStatusCode;
        Error = error;
    }

    public T? Content { get; }

    public ApiException? Error { get; }

    public bool IsSuccessStatusCode { get; }

    public bool IsSuccessful => IsSuccessStatusCode;

    public HttpResponseHeaders Headers => Response?.Headers ?? new HttpResponseMessage().Headers;

    public HttpContentHeaders? ContentHeaders => null;

    public HttpStatusCode StatusCode => IsSuccessStatusCode ? HttpStatusCode.OK : HttpStatusCode.BadRequest;

    public HttpResponseMessage? Response => new HttpResponseMessage(StatusCode) { Content = new StringContent("") };

    public HttpRequestMessage? RequestMessage => null;

    public Version Version => Response?.Version ?? new Version(1, 1);

    public string? ReasonPhrase => null;

    public void Dispose() { }
}
