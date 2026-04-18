using System.Net;
using System.Net.Http.Json;
using ApiVersioningDemo.Models;
using Microsoft.AspNetCore.Mvc.Testing;

namespace ApiVersioningDemo.Tests;

/// <summary>
/// Integration tests using WebApplicationFactory.
/// Tests cover URL-segment versioning for v1 and v2 endpoints.
/// </summary>
public class ProductsApiTests(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client = factory.CreateClient();

    // ---------------------------------------------------------------
    // v1 endpoint tests
    // ---------------------------------------------------------------

    [Fact]
    public async Task V1_GetAll_Returns200_WithProducts()
    {
        var response = await _client.GetAsync("/api/v1/products");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var products = await response.Content.ReadFromJsonAsync<List<ProductV1>>();
        Assert.NotNull(products);
        Assert.NotEmpty(products);
    }

    [Fact]
    public async Task V1_GetById_ExistingId_Returns200()
    {
        var response = await _client.GetAsync("/api/v1/products/1");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var product = await response.Content.ReadFromJsonAsync<ProductV1>();
        Assert.NotNull(product);
        Assert.Equal(1, product.Id);
        Assert.Equal("Widget Pro", product.Name);
    }

    [Fact]
    public async Task V1_GetById_NonExistingId_Returns404()
    {
        var response = await _client.GetAsync("/api/v1/products/9999");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task V1_GetAll_ResponseContainsApiSupportedVersionsHeader()
    {
        var response = await _client.GetAsync("/api/v1/products");
        // Asp.Versioning emits api-supported-versions header when ReportApiVersions=true
        Assert.True(response.Headers.Contains("api-supported-versions"));
    }

    // ---------------------------------------------------------------
    // v2 endpoint tests
    // ---------------------------------------------------------------

    [Fact]
    public async Task V2_GetAll_Returns200_WithExtendedProducts()
    {
        var response = await _client.GetAsync("/api/v2/products");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var products = await response.Content.ReadFromJsonAsync<List<ProductV2>>();
        Assert.NotNull(products);
        Assert.NotEmpty(products);
        // v2 products have Category populated
        Assert.All(products, p => Assert.False(string.IsNullOrEmpty(p.Category)));
    }

    [Fact]
    public async Task V2_GetAll_FilterByCategory_ReturnsMatchingProducts()
    {
        var response = await _client.GetAsync("/api/v2/products?category=Tools");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var products = await response.Content.ReadFromJsonAsync<List<ProductV2>>();
        Assert.NotNull(products);
        Assert.NotEmpty(products);
        Assert.All(products, p => Assert.Equal("Tools", p.Category));
    }

    [Fact]
    public async Task V2_GetById_ExistingId_Returns200_WithCategoryAndStock()
    {
        var response = await _client.GetAsync("/api/v2/products/2");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var product = await response.Content.ReadFromJsonAsync<ProductV2>();
        Assert.NotNull(product);
        Assert.Equal(2, product.Id);
        Assert.Equal("Electronics", product.Category);
        Assert.True(product.Stock > 0);
    }

    [Fact]
    public async Task V2_GetCategories_Returns200_WithDistinctCategories()
    {
        var response = await _client.GetAsync("/api/v2/products/categories");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var categories = await response.Content.ReadFromJsonAsync<List<string>>();
        Assert.NotNull(categories);
        Assert.Contains("Tools", categories);
        Assert.Contains("Electronics", categories);
    }

    [Fact]
    public async Task V2_GetById_NonExistingId_Returns404()
    {
        var response = await _client.GetAsync("/api/v2/products/9999");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    // ---------------------------------------------------------------
    // Query-string versioning tests
    // ---------------------------------------------------------------

    [Fact]
    public async Task QueryStringVersion_V1_Returns200()
    {
        var response = await _client.GetAsync("/api/v1/products?api-version=1.0");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task QueryStringVersion_V2_Returns200()
    {
        var response = await _client.GetAsync("/api/v2/products?api-version=2.0");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    // ---------------------------------------------------------------
    // Header-based versioning test
    // ---------------------------------------------------------------

    [Fact]
    public async Task HeaderVersion_V1_Returns200()
    {
        var request = new HttpRequestMessage(HttpMethod.Get, "/api/v1/products");
        request.Headers.Add("X-Api-Version", "1.0");
        var response = await _client.SendAsync(request);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}
