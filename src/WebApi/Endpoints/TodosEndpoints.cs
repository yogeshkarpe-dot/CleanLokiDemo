using Application.Abstractions;
using Domain.Entities;
using Microsoft.AspNetCore.Http.HttpResults;
using Serilog;

namespace WebApi.Endpoints;

public static class TodosEndpoints
{
    public static IEndpointRouteBuilder MapTodos(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/todos").WithTags("Todos");

        group.MapGet("/", async (ITodoRepository repo, HttpContext ctx) =>
        {
            throw new NotImplementedException();
            Log.Information("Fetching all todos");
            return Results.Ok(await repo.GetAllAsync(ctx.RequestAborted));
        });

        group.MapGet("/{id:guid}", async (Guid id, ITodoRepository repo, HttpContext ctx) =>
        {
            var todo = await repo.GetAsync(id, ctx.RequestAborted);
            return todo is null ? Results.NotFound() : Results.Ok(todo);
        });

        group.MapPost("/", async (TodoItem input, ITodoRepository repo, HttpContext ctx) =>
        {
            if (string.IsNullOrWhiteSpace(input.Title))
                return Results.BadRequest("Title is required.");

            var created = await repo.AddAsync(new TodoItem { Title = input.Title }, ctx.RequestAborted);
            Log.Information("Created todo {TodoId} with title {Title}", created.Id, created.Title);
            return Results.Created($"/api/todos/{created.Id}", created);
        });

        group.MapPost("/{id:guid}/toggle", async (Guid id, ITodoRepository repo, HttpContext ctx) =>
        {
            var ok = await repo.ToggleAsync(id, ctx.RequestAborted);
            Log.Information("Toggled todo {TodoId} -> {Result}", id, ok);
            return ok ? Results.NoContent() : Results.NotFound();
        });

        group.MapDelete("/{id:guid}", async (Guid id, ITodoRepository repo, HttpContext ctx) =>
        {
            var ok = await repo.DeleteAsync(id, ctx.RequestAborted);
            Log.Warning("Deleted todo {TodoId}? {Result}", id, ok);
            return ok ? Results.NoContent() : Results.NotFound();
        });

        return group;
    }
}