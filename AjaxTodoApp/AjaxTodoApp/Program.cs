var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

// Тестовый пользователь
var users = new List<User>
{
    new("student", "student123")
};

var tasks = new List<TodoItem>
{
    new(1, "student", "Сделать бэкенд на ASP.NET Core", true),
    new(2, "student", "Настроить асинхронные запросы fetch", false),
    new(3, "student", "Сдать лабораторную работу", false)
};
int nextId = 4;

app.MapPost("/api/register", (AuthInput input) =>
{
    if (string.IsNullOrWhiteSpace(input.Login) || string.IsNullOrWhiteSpace(input.Password))
        return Results.BadRequest("Заполните логин и пароль");

    if (input.Password.Length < 8)
        return Results.BadRequest("Пароль должен содержать минимум 8 символов");

    if (users.Any(u => u.Login.Equals(input.Login.Trim(), StringComparison.OrdinalIgnoreCase)))
        return Results.BadRequest("Пользователь с таким логином уже существует");

    var newUser = new User(input.Login.Trim(), input.Password);
    users.Add(newUser);
    return Results.Ok(new { login = newUser.Login });
});

app.MapPost("/api/login", (AuthInput input) =>
{
    var user = users.FirstOrDefault(u =>
        u.Login.Equals(input.Login?.Trim(), StringComparison.OrdinalIgnoreCase) &&
        u.Password == input.Password);

    if (user is null)
        return Results.Unauthorized();

    return Results.Ok(new { login = user.Login });
});

app.MapGet("/api/tasks", (string user) =>
{
    var userTasks = tasks.Where(t => t.Owner == user).ToList();
    return Results.Ok(userTasks);
});

app.MapPost("/api/tasks", (TodoInput input) =>
{
    if (string.IsNullOrWhiteSpace(input.Title) || string.IsNullOrWhiteSpace(input.Owner))
        return Results.BadRequest("Текст задачи не может быть пустым");

    var newTask = new TodoItem(nextId++, input.Owner, input.Title.Trim(), false);
    tasks.Add(newTask);
    return Results.Created($"/api/tasks/{newTask.Id}", newTask);
});

app.MapPatch("/api/tasks/{id:int}/toggle", (int id) =>
{
    var index = tasks.FindIndex(t => t.Id == id);
    if (index == -1) return Results.NotFound();

    var current = tasks[index];
    tasks[index] = current with { IsDone = !current.IsDone };
    return Results.Ok(tasks[index]);
});

app.MapDelete("/api/tasks/{id:int}", (int id) =>
{
    var task = tasks.FirstOrDefault(t => t.Id == id);
    if (task is null) return Results.NotFound();

    tasks.Remove(task);
    return Results.NoContent();
});

app.Run();

record User(string Login, string Password);
record AuthInput(string Login, string Password);
record TodoItem(int Id, string Owner, string Title, bool IsDone);
record TodoInput(string Owner, string Title);
