using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.EntityFrameworkCore.Infrastructure;
using TodoApi.Models;

namespace TodoApi.Tests;

public sealed class TodoApiTests : IDisposable
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;

    public TodoApiTests()
    {
        // Each test gets its own empty in-memory database.
        var database = Guid.NewGuid().ToString();
        _factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
            builder.ConfigureServices(services =>
            {
                services.RemoveAll<DbContextOptions<TodoContext>>();
                services.RemoveAll<IDbContextOptionsConfiguration<TodoContext>>();
                services.AddDbContext<TodoContext>(options => options.UseInMemoryDatabase(database));
            }));
        _client = _factory.CreateClient(new() { BaseAddress = new Uri("https://localhost") });
    }

    public void Dispose() => _factory.Dispose();

    private sealed record Item(long Id, string Name, bool IsComplete);

    private async Task<List<Item>> All() => (await _client.GetFromJsonAsync<List<Item>>("/api/todo"))!;

    private async Task<Item> Add(string name)
    {
        var response = await _client.PostAsJsonAsync("/api/todo", new { name, isComplete = false });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<Item>())!;
    }

    // Behaviour the old app already had.

    [Fact]
    public async Task Starts_with_one_sample_item()
    {
        Assert.Equal("Item1", Assert.Single(await All()).Name);
    }

    [Fact]
    public async Task An_item_can_be_added_read_changed_and_deleted()
    {
        var item = await Add("Write tests");
        var url = $"/api/todo/{item.Id}";

        Assert.Equal(item, await _client.GetFromJsonAsync<Item>(url));

        var put = await _client.PutAsJsonAsync(url, item with { IsComplete = true });
        Assert.Equal(HttpStatusCode.NoContent, put.StatusCode);
        Assert.True((await _client.GetFromJsonAsync<Item>(url))!.IsComplete);

        Assert.Equal(HttpStatusCode.OK, (await _client.DeleteAsync(url)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await _client.GetAsync(url)).StatusCode);
    }

    [Fact]
    public async Task Changing_an_item_under_another_id_is_refused()
    {
        var item = await Add("One");

        var put = await _client.PutAsJsonAsync($"/api/todo/{item.Id + 100}", item);

        Assert.Equal(HttpStatusCode.BadRequest, put.StatusCode);
    }

    [Fact]
    public async Task The_web_page_is_served()
    {
        Assert.Contains("To-do List", await _client.GetStringAsync("/"));
    }

    // Bugs in the old app.

    [Fact]
    public async Task Deleting_every_item_leaves_the_list_empty()
    {
        foreach (var item in await All())
        {
            await _client.DeleteAsync($"/api/todo/{item.Id}");
        }

        Assert.Empty(await All());
    }

    [Fact]
    public async Task Changing_an_item_that_does_not_exist_is_not_found()
    {
        var put = await _client.PutAsJsonAsync("/api/todo/999", new { id = 999, name = "Ghost", isComplete = false });

        Assert.Equal(HttpStatusCode.NotFound, put.StatusCode);
    }

    [Fact]
    public async Task The_server_chooses_the_id_of_a_new_item()
    {
        var existing = Assert.Single(await All());

        var response = await _client.PostAsJsonAsync("/api/todo", new { id = existing.Id, name = "Copy", isComplete = false });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotEqual(existing.Id, (await response.Content.ReadFromJsonAsync<Item>())!.Id);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task An_item_needs_a_name(string name)
    {
        var response = await _client.PostAsJsonAsync("/api/todo", new { name, isComplete = false });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task The_web_page_loads_no_third_party_scripts()
    {
        var page = await _client.GetStringAsync("/");

        Assert.DoesNotContain("jquery", page, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("src=\"http", page, StringComparison.OrdinalIgnoreCase);
    }
}
