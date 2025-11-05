using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

var jsonOptions = new JsonSerializerOptions
{
    PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
    WriteIndented = true
};

// 1. POST /public/v4/reviews/{review_id}/reply/
app.MapPost("/public/v4/reviews/{review_id}/reply/", (string review_id, CommentRequest request) =>
{
    var response = new
    {
        reply_id = $"reply_{Guid.NewGuid()}",
        command_id = 12345,
        type = "command",
        author = "Company Admin",
        comment = request.Comment,
        created_in_rd = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffZ"),
        created_in_catalog = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffZ"),
        parsed_at = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffZ"),
        deleted_at = (string?)null,
        is_company_comment = true,
        is_autoreply = false,
        able_to_reply = true,
        able_to_edit = true,
        able_to_delete = true,
        children = new object[0],
        user = new
        {
            id = 1,
            email = "admin@company.com",
            first_name = "John",
            last_name = "Doe",
            full_name = "John Doe"
        },
        editable_until = DateTime.UtcNow.AddHours(24).ToString("yyyy-MM-ddTHH:mm:ss.fffZ")
    };

    return Results.Json(response, jsonOptions, statusCode: 200);
});

// 2. PUT /public/v4/reviews/{review_id}/commands/{command_id}/
app.MapPut("/public/v4/reviews/{review_id}/commands/{command_id}/", (string review_id, string command_id, CommentRequest request) =>
{
    var response = new
    {
        reply_id = $"reply_{Guid.NewGuid()}",
        command_id = int.Parse(command_id),
        type = "command",
        author = "Company Manager",
        comment = request.Comment,
        created_in_rd = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffZ"),
        created_in_catalog = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffZ"),
        parsed_at = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffZ"),
        deleted_at = (string?)null,
        is_company_comment = true,
        is_autoreply = false,
        able_to_reply = true,
        able_to_edit = true,
        able_to_delete = false,
        children = new object[0],
        user = new
        {
            id = 2,
            email = "manager@company.com",
            first_name = "Jane",
            last_name = "Smith",
            full_name = "Jane Smith"
        },
        editable_until = DateTime.UtcNow.AddHours(12).ToString("yyyy-MM-ddTHH:mm:ss.fffZ")
    };

    return Results.Json(response, jsonOptions, statusCode: 200);
});

// 3. PUT /public/v4/reviews/{review_id}/replies/{command_id}/
app.MapPut("/public/v4/reviews/{review_id}/replies/{command_id}/", (string review_id, string command_id, CommentRequest request) =>
{
    var response = new
    {
        reply_id = $"reply_{Guid.NewGuid()}",
        command_id = int.Parse(command_id),
        type = "command",
        author = "Support Agent",
        comment = request.Comment,
        created_in_rd = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffZ"),
        created_in_catalog = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffZ"),
        parsed_at = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffZ"),
        deleted_at = (string?)null,
        is_company_comment = true,
        is_autoreply = true,
        able_to_reply = false,
        able_to_edit = false,
        able_to_delete = false,
        children = new object[0],
        user = new
        {
            id = 3,
            email = "support@company.com",
            first_name = "Mike",
            last_name = "Johnson",
            full_name = "Mike Johnson"
        },
        editable_until = DateTime.UtcNow.AddMinutes(30).ToString("yyyy-MM-ddTHH:mm:ss.fffZ")
    };

    return Results.Json(response, jsonOptions, statusCode: 200);
});

app.Run();

public record CommentRequest(string Comment);
