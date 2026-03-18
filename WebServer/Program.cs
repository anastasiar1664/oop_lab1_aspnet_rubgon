var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "Привет от ПМИ-231, меня зовут IvanZolo2004, я лайкер тик токер стример и в юудущем актер");

app.Run();
