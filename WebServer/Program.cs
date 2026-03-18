using System.Data;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "Привет от ПМИ-231, меня зовут IvanZolo2004, я лайкер тик токер стример и в будущем актер");

app.MapGet("/about", () => "Меня зовут Иван Золочевский, это моя первая страничка");

app.MapGet("/time", () => $"Время на сервере: {DateTime.Now}");

app.MapGet("/Hello/{name}", (string name) => $"Привет {name}!");
app.MapGet("/sum/{a}/{b}", (int a, int b) => $"Сумма {a} и {b} равна {a+b}");
app.Run();
