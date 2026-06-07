using capi.Application.Services;
using capi.Domain.Entities;
using capi.Infrastructure;
using capi.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddScoped<TodoService>();
builder.Services.AddScoped<UserService>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Todo API",
        Version = "v1"
    });
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    dbContext.Database.Migrate();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapGet("/todos", async (TodoService service, CancellationToken ct) =>
    Results.Ok(await service.GetAllAsync(ct)))
    .WithName("GetTodos");

app.MapGet("/todos/{id:int}", async (int id, TodoService service, CancellationToken ct) =>
    await service.GetByIdAsync(id, ct) is TodoItem todo
        ? Results.Ok(todo)
        : Results.NotFound())
    .WithName("GetTodoById");

app.MapPost("/todos", async (TodoRequest request, TodoService service, CancellationToken ct) =>
{
    var created = await service.CreateAsync(new TodoItem
    {
        Title = request.Title,
        Description = request.Description,
        IsCompleted = request.IsCompleted
    }, ct);

    return Results.Created($"/todos/{created.Id}", created);
})
    .WithName("CreateTodo");

app.MapPut("/todos/{id:int}", async (int id, TodoRequest request, TodoService service, CancellationToken ct) =>
{
    var existing = await service.GetByIdAsync(id, ct);
    if (existing is null)
    {
        return Results.NotFound();
    }

    existing.Title = request.Title;
    existing.Description = request.Description;
    existing.IsCompleted = request.IsCompleted;

    await service.UpdateAsync(existing, ct);
    return Results.NoContent();
})
    .WithName("UpdateTodo");

app.MapDelete("/todos/{id:int}", async (int id, TodoService service, CancellationToken ct) =>
{
    var existing = await service.GetByIdAsync(id, ct);
    if (existing is null)
    {
        return Results.NotFound();
    }

    await service.DeleteAsync(existing, ct);
    return Results.NoContent();
})
    .WithName("DeleteTodo");

app.MapGet("/users", async (UserService service, CancellationToken ct) =>
    Results.Ok(await service.GetAllUserAsunc(ct)))
    .WithName("GetUsers");

app.MapGet("/users/{id:int}", async (int id, UserService service, CancellationToken ct) =>
    await service.GetUserByIdAsync(id, ct) is User user
        ? Results.Ok(user)
        : Results.NotFound())
    .WithName("GetUserById");

app.MapPost("/users", async (UserRequest request, UserService service, CancellationToken ct) =>
{
    var created = await service.AddUserAsync(new User
    {
        Username = request.Username,
        Email = request.Email,
        PasswordHash = request.PasswordHash
    }, ct);

    return Results.Created($"/users/{created.Id}", created);
})
    .WithName("CreateUser");

app.MapPut("/users/{id:int}", async (int id, UserRequest request, UserService service, CancellationToken ct) =>
{
    var existing = await service.GetUserByIdAsync(id, ct);
    if (existing is null)
    {
        return Results.NotFound();
    }

    existing.Username = request.Username;
    existing.Email = request.Email;
    existing.PasswordHash = request.PasswordHash;

    await service.UpdateUserAsync(existing, ct);
    return Results.NoContent();
})
    .WithName("UpdateUser");

app.MapDelete("/users/{id:int}", async (int id, UserService service, CancellationToken ct) =>
{
    var existing = await service.GetUserByIdAsync(id, ct);
    if (existing is null)
    {
        return Results.NotFound();
    }

    await service.DeleteUserAsync(existing, ct);
    return Results.NoContent();
})
    .WithName("DeleteUser");

app.Run();

public sealed record TodoRequest(string Title, string? Description, bool IsCompleted);
public sealed record UserRequest(string Username, string Email, string PasswordHash);
