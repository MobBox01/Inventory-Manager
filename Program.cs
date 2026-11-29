
using Microsoft.AspNetCore.Identity.Data;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();
var warehouse = new Warehouse();
app.UseDefaultFiles();
app.UseStaticFiles();

//Scenario 1: + button -> adds 1 
//app.PostMap 
//Scenario 2: - button -> removes 2 
//Scenario 3: Set field -> sets the value 
//Scenario 4: Add total -> adds a specific amount
//Scneario 5: Remove total -> removes a specific amount

//Keep track of if the object even exist for each operation

app.MapPost("/receive-name", (JsonElement e) =>
{
    string username = e.GetProperty("username").GetString();
    string password = e.GetProperty("password").GetString();


    Console.WriteLine($"Username: {username}\nPassword: {password}");
    return Results.Ok($"Username: {username}\nPassword: {password}");
});

app.MapPost("/addition", (JsonElement e) =>
{
    string addition = e.GetProperty("additionAmount").GetString();


    return Results.Ok($"Username: cock and balls");
});

app.MapPost("/name-change", (JsonElement e) =>
{
    string addition = e.GetProperty("newName").GetString();


    return Results.Ok($"Username: cock and balls");
});

app.MapPost("/delete-request", (JsonElement e) =>
{
    string addition = e.GetProperty("itemID").GetString();


    return Results.Ok($"Username: cock and balls");
});

app.MapPost("/create-request", (JsonElement e) =>
{
    string itemName = e.GetProperty("name").GetString();
    string itemQuantity = e.GetProperty("quantity").GetString();
    string userID = e.GetProperty("userID").GetString();



    return Results.Ok($"Username: cock and balls");
});

app.MapPost("/verify-login", (JsonElement e)=> 
{
    string addition = e.GetProperty("itemID").GetString();


    return Results.Ok($"Username: cock and balls");
});
app.Run();
