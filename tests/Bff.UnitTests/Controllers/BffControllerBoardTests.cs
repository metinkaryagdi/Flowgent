using System.Net;
using System.Text;
using Flowgent.Bff.Api.Controllers;
using Flowgent.Bff.Api.Models;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using NSubstitute;

namespace Bff.UnitTests.Controllers;

public sealed class BffControllerBoardTests
{
    private static readonly Guid ProjectId = Guid.NewGuid();
    private readonly FakeDownstream _downstream = new();

    [Fact]
    public async Task GetBoard_combines_project_items_and_workflow_into_one_response()
    {
        _downstream.Respond($"/api/v1/projects/{ProjectId}", HttpStatusCode.OK,
            $$"""{"id":"{{ProjectId}}","name":"Flowgent","key":"FLW"}""");
        _downstream.Respond($"/api/v1/issues/project/{ProjectId}", HttpStatusCode.OK,
            $$"""[{"issueId":"{{Guid.NewGuid()}}","projectId":"{{ProjectId}}","title":"Board item","status":"InProgress"}]""");
        _downstream.Respond("/api/v1/issues/workflow", HttpStatusCode.OK,
            """{"statuses":["Open","InProgress","Done"],"allowedTransitions":{"Open":["InProgress"]}}""");

        var result = await CreateController().GetBoard(ProjectId, CancellationToken.None);

        var board = result.Result.Should().BeOfType<OkObjectResult>().Which.Value.Should().BeOfType<BoardResponse>().Subject;
        board.Project!.Name.Should().Be("Flowgent");
        board.Items.Should().ContainSingle().Which.Title.Should().Be("Board item");
        board.Config.Columns.Select(c => (c.Key, c.Title)).Should().Equal(
            ("Open", "Open"), ("InProgress", "In Progress"), ("Done", "Done"));
        board.Config.AllowedTransitions["Open"].Should().Equal("InProgress");
    }

    [Fact]
    public async Task GetBoard_passes_a_downstream_error_through_and_stops_calling_other_services()
    {
        _downstream.Respond($"/api/v1/projects/{ProjectId}", HttpStatusCode.NotFound, "project not found");

        var result = await CreateController().GetBoard(ProjectId, CancellationToken.None);

        var error = result.Result.Should().BeOfType<ObjectResult>().Subject;
        error.StatusCode.Should().Be(404);
        error.Value.Should().Be("project not found");
        _downstream.RequestedPaths.Should().Equal($"/api/v1/projects/{ProjectId}");
    }

    [Fact]
    public async Task GetBoard_forwards_the_callers_authorization_header()
    {
        _downstream.Respond($"/api/v1/projects/{ProjectId}", HttpStatusCode.OK, "{}");
        _downstream.Respond($"/api/v1/issues/project/{ProjectId}", HttpStatusCode.OK, "[]");
        _downstream.Respond("/api/v1/issues/workflow", HttpStatusCode.OK, "{}");

        await CreateController(authorization: "Bearer caller-token").GetBoard(ProjectId, CancellationToken.None);

        _downstream.AuthorizationHeaders.Should().HaveCount(3).And.OnlyContain(h => h == "Bearer caller-token");
    }

    private BffController CreateController(string? authorization = null)
    {
        var factory = Substitute.For<IHttpClientFactory>();
        factory.CreateClient(Arg.Any<string>())
            .Returns(_ => new HttpClient(_downstream, disposeHandler: false) { BaseAddress = new Uri("http://downstream") });

        var httpContext = new DefaultHttpContext();
        if (authorization is not null)
            httpContext.Request.Headers.Authorization = authorization;

        return new BffController(factory, Options.Create(new ServiceEndpoints()))
        {
            ControllerContext = new ControllerContext { HttpContext = httpContext }
        };
    }

    private sealed class FakeDownstream : HttpMessageHandler
    {
        private readonly Dictionary<string, (HttpStatusCode Status, string Body)> _responses = new();

        public List<string> RequestedPaths { get; } = new();
        public List<string?> AuthorizationHeaders { get; } = new();

        public void Respond(string path, HttpStatusCode status, string body) => _responses[path] = (status, body);

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var path = request.RequestUri!.AbsolutePath;
            RequestedPaths.Add(path);
            AuthorizationHeaders.Add(request.Headers.TryGetValues("Authorization", out var values) ? values.Single() : null);

            var (status, body) = _responses.TryGetValue(path, out var response)
                ? response
                : (HttpStatusCode.InternalServerError, $"unexpected call to {path}");

            return Task.FromResult(new HttpResponseMessage(status)
            {
                Content = new StringContent(body, Encoding.UTF8, "application/json")
            });
        }
    }
}
