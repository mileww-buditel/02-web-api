namespace Exercise.Tests;

using Controllers;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;
using System.Net;
using System.Text;
using System.Xml.Linq;
using Xunit;
using Xunit.Sdk;

public sealed class GradingTests(
    ExerciseWebApplicationFactory factory) : IClassFixture<ExerciseWebApplicationFactory>
{
    private readonly HttpClient client = factory.CreateClient();

    [Fact(DisplayName = "[2 points] All endpoints return correct status codes")]
    public async Task GamesController_ShouldReturn_CorrectStatusCodes()
    {
        await AssertStatusCode(
            () => this.client.GetAsync(new Uri("/api/games", UriKind.Relative)),
            HttpStatusCode.OK,
            "GET /api/games");

        await AssertStatusCode(
            () => this.client.GetAsync(new Uri("/api/games/1", UriKind.Relative)),
            HttpStatusCode.OK,
            "GET /api/games/1");

        await AssertStatusCode(
            () => this.client.GetAsync(new Uri("/api/games/99999", UriKind.Relative)),
            HttpStatusCode.NotFound,
            "GET /api/games/99999");

        using var postPayload = new StringContent(
            """{"title":"Test Game","genre":"Action","price":9.99,"releaseYear":2020}""",
            Encoding.UTF8,
            "application/json");

        var postResponse = await AssertStatusCode(
            () => this.client.PostAsync(new Uri("/api/games", UriKind.Relative), postPayload),
            HttpStatusCode.Created,
            "POST /api/games");

        var gameIdString = postResponse
            .Headers
            .Location!
            .ToString()
            .Split('/')
            .Last();

        var createdGameId = int.Parse(
            gameIdString,
            CultureInfo.InvariantCulture);

        using var putPayload = new StringContent(
            """{"title":"Updated Game","genre":"RPG","price":19.99,"releaseYear":2024}""",
            Encoding.UTF8,
            "application/json");

        await AssertStatusCode(
            () => this.client.PutAsync(new Uri($"/api/games/{createdGameId}", UriKind.Relative), putPayload),
            HttpStatusCode.NoContent,
            $"PUT /api/games/{createdGameId}");

        await AssertStatusCode(
            () => this.client.PutAsync(new Uri("/api/games/99999", UriKind.Relative), putPayload),
            HttpStatusCode.NotFound,
            "PUT /api/games/99999");

        await AssertStatusCode(
            () => this.client.PatchAsync(new Uri($"/api/games/{createdGameId}/not-available", UriKind.Relative), null),
            HttpStatusCode.NoContent,
            $"PATCH /api/games/{createdGameId}/not-available");

        await AssertStatusCode(
            () => this.client.PatchAsync(new Uri($"/api/games/99999/not-available", UriKind.Relative), null),
            HttpStatusCode.NotFound,
            $"PATCH /api/games/99999/not-available");

        await AssertStatusCode(
            () => this.client.PatchAsync(new Uri($"/api/games/{createdGameId}/available", UriKind.Relative), null),
            HttpStatusCode.NoContent,
            $"PATCH /api/games/{createdGameId}/available");

        await AssertStatusCode(
            () => this.client.PatchAsync(new Uri($"/api/games/99999/available", UriKind.Relative), null),
            HttpStatusCode.NotFound,
            $"PATCH /api/games/99999/available");

        await AssertStatusCode(
            () => this.client.DeleteAsync(new Uri($"/api/games/{createdGameId}", UriKind.Relative)),
            HttpStatusCode.NoContent,
            $"DELETE /api/games/{createdGameId}");

        await AssertStatusCode(
            () => this.client.DeleteAsync(new Uri($"/api/games/99999", UriKind.Relative)),
            HttpStatusCode.NotFound,
            $"DELETE /api/games/99999");
    }

    [Fact(DisplayName = "[2 points] POST returns a Location header")]
    public async Task GamesController_Post_ShouldReturn_LocationHeader()
    {
        using var payload = new StringContent(
            """{"title":"Location Test","genre":"Puzzle","price":4.99,"releaseYear":2021}""",
            Encoding.UTF8,
            "application/json");

        var response = await this.client.PostAsync(
            new Uri("/api/games", UriKind.Relative),
            payload,
            TestContext.Current.CancellationToken);

        Verify(
            response
                .Headers
                .Location is not null &&
            response
                .Headers
                .Location
                .ToString()
                .ToUpper(CultureInfo.InvariantCulture)
                .Contains("/API/GAMES", StringComparison.InvariantCulture),
            "POST /api/games must return a Location header pointing at the new resource — " +
            "use CreatedAtAction(nameof(GetById), new { id = ... }, result).");
    }

    [Fact(DisplayName = "[2 points] GetAll, GetById and Create actions use ActionResult<T>, not IActionResult")]
    public void GamesController_Actions_ShouldUse_ActionResultT_NotIActionResult()
    {
        var offending = typeof(GamesController)
            .GetMethods()
            .Where(static method =>
                method.IsPublic &&
                !method.IsSpecialName &&
                method.DeclaringType == typeof(GamesController) &&
                (method.Name is
                    "GetAll" or
                    "GetById" or
                    "Create") &&
                ContainsType(
                    method.ReturnType,
                    typeof(IActionResult)))
            .Select(static method => method.Name)
            .ToList();

        Verify(
            offending.Count == 0,
            string.Join(
                " ",
                offending.Select(static name =>
                    $"GamesController.{name} must return ActionResult<T>, not IActionResult — " +
                    "see the lecture slides on return types.")));
    }

    [Fact(DisplayName = "[2 points] Actions have /// <summary> XML doc comments")]
    public void GamesController_Actions_ShouldHave_XmlDocComments()
    {
        var xmlPath = Path.Combine(
            AppContext.BaseDirectory,
            "Exercise.xml");

        Verify(
            File.Exists(xmlPath),
            "Exercise.xml not found — make sure <GenerateDocumentationFile>true</GenerateDocumentationFile> " +
            "is set in Exercise.csproj.");

        var document = XDocument.Load(xmlPath);

        var memberKeys = document
            .Descendants("member")
            .ToDictionary(
                static m => m.Attribute("name")?.Value ?? string.Empty,
                static m => m);

        var actionNames = new[]
        {
            "GetAll", "GetById", "Create", "Update", "SetGameAsAvailable", "SetGameAsNotAvailable", "Delete"
        };

        var missing = actionNames
            .Where(name =>
                !memberKeys
                    .Where(kvp => kvp.Key.Contains(
                        $"GamesController.{name}",
                        StringComparison.InvariantCulture))
                    .Any(static kvp =>
                    {
                        var summary = kvp.Value.Element("summary");

                        return summary is not null &&
                               !string.IsNullOrWhiteSpace(summary.Value);
                    }))
            .ToList();

        Verify(
            missing.Count == 0,
            string.Join(
                " ",
                missing.Select(name =>
                    $"GamesController.{name} is missing a /// <summary> XML doc comment.")));
    }

    [Fact(DisplayName = "[2 points] Actions have correct HTTP method attributes")]
    public void GamesController_Actions_ShouldHave_CorrectHttpMethodAttributes()
    {
        var errors = new List<string>();

        void Check(
            string methodName,
            Type httpAttributeType,
            bool requiresIdInRoute = true)
        {
            var method = typeof(GamesController)
                .GetMethods()
                .FirstOrDefault(m =>
                    m.Name == methodName &&
                    m.DeclaringType == typeof(GamesController));

            if (method is null)
            {
                errors.Add($"GamesController.{methodName} method not found.");
                return;
            }

            var attribute = method
                .GetCustomAttributes(httpAttributeType, false)
                .FirstOrDefault();

            if (attribute is null)
            {
                errors.Add(
                    $"GamesController.{methodName} must be decorated with [{httpAttributeType.Name}] " +
                    "or similar.");

                return;
            }

            if (requiresIdInRoute)
            {
                var isMissingIdRouteTemplate = httpAttributeType
                    .GetProperty("Template")
                    ?.GetValue(attribute)
                    is not string template || !template.Contains(
                        "{id",
                        StringComparison.InvariantCulture);

                if (isMissingIdRouteTemplate)
                {
                    errors.Add(
                        $"GamesController.{methodName} must be decorated with " +
                        $"[{httpAttributeType.Name}(\"{{id:int}}\")] or similar.");
                }
            }
        }

        Check("GetAll", typeof(HttpGetAttribute), false);
        Check("GetById", typeof(HttpGetAttribute));
        Check("Create", typeof(HttpPostAttribute), false);
        Check("Update", typeof(HttpPutAttribute));
        Check("SetGameAsAvailable", typeof(HttpPatchAttribute));
        Check("SetGameAsNotAvailable", typeof(HttpPatchAttribute));
        Check("Delete", typeof(HttpDeleteAttribute));

        Verify(
            errors.Count == 0,
            string.Join(Environment.NewLine, errors));
    }

    private static void Verify(
        bool condition,
        string message)
    {
        if (!condition)
        {
            throw new XunitException(message);
        }
    }

    private static async Task<HttpResponseMessage> AssertStatusCode(
        Func<Task<HttpResponseMessage>> call,
        HttpStatusCode expected,
        string route)
    {
        var response = await call();

        Verify(
            response.StatusCode == expected,
            $"{route} — expected {(int)expected} {expected}, " +
            $"got {(int)response.StatusCode} {response.StatusCode}.");

        return response;
    }

    private static bool ContainsType(
        Type returnType,
        Type target)
    {
        if (returnType == target)
        {
            return true;
        }

        if (!returnType.IsGenericType)
        {
            return false;
        }

        return returnType
            .GetGenericArguments()
            .Any(arg => ContainsType(arg, target));
    }
}
