using Microsoft.AspNetCore.Identity.Data;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();
var warehouse = new Warehouse();

app.UseDefaultFiles();
app.UseStaticFiles();

//TODO: USE WAREHOUSE FOR THESE. FIRST ENSURE WAREHOUSE IS DEALT WITH BEFORE ENDPOINTS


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

    warehouse.LoginRequest(username, password);

    return Results.Ok();
});

app.Run();

/*
app.MapPost("/addition", (JsonElement e) =>
{
    string addition = e.GetProperty("additionAmount").GetString();


    return Results.Ok($"PENDING");
});

app.MapPost("/name-change", (JsonElement e) =>
{
    string addition = e.GetProperty("newName").GetString();


    return Results.Ok($"PENDING");
});

app.MapPost("/delete-request", (JsonElement e) =>
{
    string addition = e.GetProperty("itemID").GetString();


    return Results.Ok($"PENDING");
});

app.MapPost("/create-request", (JsonElement e) =>
{
    string itemName = e.GetProperty("name").GetString();
    string itemQuantity = e.GetProperty("quantity").GetString();
    string userID = e.GetProperty("userID").GetString();



    return Results.Ok($"PENDING");
});

app.MapPost("/verify-login", (JsonElement e)=> 
{
    string addition = e.GetProperty("itemID").GetString();


    return Results.Ok($"PENDING");
});
*/