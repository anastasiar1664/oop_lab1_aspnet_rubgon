using System.Data;
using System.Reflection.Emit;
using System.Security.Cryptography.X509Certificates;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.Use(async (context, next) =>
{
    var method = context.Request.Method;
    var path = context.Request.Path;
    System.Console.WriteLine($"{method} {path}");
    await next(context);
});
app.MapGet("/", () => Results.Ok(new
{
    Message = "Хай",
    Version = "1.0",
    Time = DateTime.Now.ToString("HH:mm:ss")
}));

app.MapGet("/me", () => Results.Ok(new
{
    Name = "Иван Золочевский",
    Group = "pmi-231",
    Course = 3,
    Skills = new[] { "тик токер", "лайкер", "актер", "стример", "певец" }
}));
app.MapGet("/calc/{a}/{b}", (double a, double b) => Results.Ok(new
{
    A = a,
    B = b,
    Sum = a + b,
    Dif = Math.Abs(a - b),
    Mul = a * b,
    Div = b != 0 ? a / b : 0
}));
app.MapFallback(() => Results.NotFound(new
{
    Error = "маршрут не найден",
    Code = 404
}));
// app.Use(async (context, next) =>
// {
//     System.Console.WriteLine($"[LOG] {context.Request.Method} {context.Request.Path}");
//     await next(context);
//     System.Console.WriteLine($"[LOG] Ответ отправлен: {context.Response.StatusCode}");
// });
// app.Use(async (context, next) =>
// {
//     context.Response.Headers.Append("Header", "Asp.Net");
//     await next(context);
// });

// app.MapGet("/", () => "Привет от ПМИ-231, меня зовут IvanZolo2004, я лайкер тик токер стример и в будущем актер");

// app.MapGet("/about", () => "Меня зовут Иван Золочевский, это моя первая страничка");

// app.MapGet("/time", () => $"Время на сервере: {DateTime.Now}");

// app.MapGet("/Hello/{name}", (string name) => $"Привет {name}!");
// app.MapGet("/sum/{a}/{b}", (int a, int b) => $"Сумма {a} и {b} равна {a + b}");
// app.MapGet("/student", () => new
// {
//     Name = "Иван Золочевский",
//     Group = "ПМИ-231",
//     Year = 3,
//     IsActive = true
// });
// app.MapGet("/subject", () => new[]
// {
//     "OOP", "УМФ", "ЗУиПП"
// });
// app.MapGet("/product/{id}", (int id) => new Product(Id: id, Name: $"Товар #{id}", Price: id * 9.9m, InStock: id % 2 == 0));
app.Run();
// record Product(int Id, string Name, decimal Price, bool InStock);
