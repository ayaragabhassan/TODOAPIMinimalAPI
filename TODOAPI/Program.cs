using Microsoft.EntityFrameworkCore;
using TODOAPI;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<TodoDb>(opt=>opt.UseInMemoryDatabase("TodoList"));

var app = builder.Build();

app.MapGet("/todoitems", async (TodoDb db) =>
{
    return await db.TODOs.ToListAsync();
});         

app.MapGet("/todoitems/{id}", async (int id, TodoDb db) =>
{
    return await db.TODOs.FindAsync(id)
        is ToDoItem todo
            ? Results.Ok(todo)
            : Results.NotFound();
});

app.MapPost("/todoitems", async (ToDoItem todo, TodoDb db) =>
{
    db.TODOs.Add(todo);
    await db.SaveChangesAsync();
    return Results.Created($"/todoitems/{todo.Id}", todo);
});
app.MapPut("/todoitems/{id}", async (int id, ToDoItem inputTodo, TodoDb db) =>
{
    var todo = await db.TODOs.FindAsync(id);
    if (todo is null) return Results.NotFound();
    todo.Name = inputTodo.Name;
    todo.IsComplete = inputTodo.IsComplete;
    await db.SaveChangesAsync();
    return Results.NoContent();
});

app.MapDelete("/todoitems/{id}", async (int id, TodoDb db) =>
{
    if (await db.TODOs.FindAsync(id) is ToDoItem todo)
    {
        db.TODOs.Remove(todo);
        await db.SaveChangesAsync();
        return Results.Ok(todo);
    }
    return Results.NotFound();
});


app.Run();
