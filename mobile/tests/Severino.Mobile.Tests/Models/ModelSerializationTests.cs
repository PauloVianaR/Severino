using System.Text.Json;
using Severino.Mobile.Models;

namespace Severino.Mobile.Tests.Models;

public class ModelSerializationTests
{
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web);

    [Fact]
    public void AuthResponse_serializes_with_api_property_names()
    {
        var response = new AuthResponse("token", "refresh", 3600, "client", 10, "User");

        var json = JsonSerializer.Serialize(response, Options);

        Assert.Contains("\"accessToken\":\"token\"", json);
        Assert.Contains("\"refreshToken\":\"refresh\"", json);
        Assert.Contains("\"expiresIn\":3600", json);
    }

    [Fact]
    public void RegisterProviderRequest_serializes_nested_address()
    {
        var request = new RegisterProviderRequest("Name", "name@email.com", "secret", "11999999999", "doc", "desc", 12.5m,
            new AddressRequest("Street", "10", null, "Centro", "São Paulo", "SP", "01000-000", -23.5m, -46.6m));

        var json = JsonSerializer.Serialize(request, Options);

        Assert.Contains("\"serviceRadiusKm\":12.5", json);
        Assert.Contains("\"primaryDocument\":\"doc\"", json);
        Assert.Contains("\"zipCode\":\"01000-000\"", json);
    }

    [Fact]
    public void PagedResult_roundtrips_items_and_metadata()
    {
        var value = new PagedResult<CategoryResponse>(
            [new CategoryResponse(1, "Limpeza", "limpeza", null, "broom", true, 1)],
            25,
            2,
            10);

        var json = JsonSerializer.Serialize(value, Options);
        var deserialized = JsonSerializer.Deserialize<PagedResult<CategoryResponse>>(json, Options);

        Assert.NotNull(deserialized);
        Assert.Equal(25, deserialized.TotalCount);
        Assert.Single(deserialized.Items);
        Assert.Equal("Limpeza", deserialized.Items[0].Name);
    }
}