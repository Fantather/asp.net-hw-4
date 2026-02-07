using asp.net_hw_4.Interfaces;
using asp.net_hw_4.Model;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<IUserRepository, UserRepository>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
var app = builder.Build();



if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapGet("/", (IUserRepository users) =>
{
    var jsonOptions = new System.Text.Json.JsonSerializerOptions
    {
        WriteIndented = true,
        Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };


    var usersJson = System.Text.Json.JsonSerializer.Serialize(users.GetAll(), jsonOptions);


    var html = $@"
    <!DOCTYPE html>
    <html>
    <head>
        <title>Server Instructions</title>
        <style>
            body {{ font-family: Consolas, Monaco, 'Courier New', monospace; padding: 20px; }}
            .method {{ color: #007bff; font-weight: bold; }}
            .url {{ background: #f4f4f4; padding: 2px 5px; border-radius: 3px; }}
            pre {{ background: #f4f4f4; padding: 10px; border: 1px solid #ddd; border-radius: 5px; }}
        </style>
    </head>
    <body>
        <h1>URL and JSON for test server:</h1>

        <ul>
            <li>
                Get all users JSON - <a href='/AllUsers' class='url'>/AllUsers</a>
            </li>
            <li>
                Get user by ID - <span class='url'>/Get/idPlaceholder</span>
            </li>
            <li>
                 Delete user by ID - <span class='url'>/Delete/idPlaceholder</span>
            </li>
            <li>
                Update user by ID and JSON (Use Postman) - <span class='url'>POST /Update/idPlaceholder</span>
                <br>JSON Example:
                <pre>
{{
    ""Name"": ""Tom"",
    ""Age"": 10,
    ""Phone"": ""+1-555-0101""
}}
                </pre>
            </li>
            <li>
                <strong>Swagger UI</strong> - <a href='/swagger'>/swagger</a> (I installed swagger)
            </li>
        </ul>

        <hr>
        
        <h2>Current Users List (Live Data):</h2>
        <pre>{usersJson}</pre>

    </body>
    </html>";

    return Results.Content(html, "text/html");
});


app.MapPost("/Add", (IUserRepository users, User user) => users.Add(user));
app.MapDelete("/Delete/{id:guid}", (IUserRepository users, Guid id) => users.Delete(id));
app.MapPost("/Update/{id:guid}", (IUserRepository users, Guid id, User user) => users.Update(id, user));
app.MapGet("/Get/{id:guid}", (IUserRepository users, Guid id) => users.Get(id));
app.MapGet("/AllUsers", (IUserRepository users) => users.GetAll());

app.Run();
