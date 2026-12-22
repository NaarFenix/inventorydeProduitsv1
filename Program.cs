using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using simpleinventorycopy.Data;
using simpleinventorycopy.Models;
using System.Net;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
options.UseNpgsql(
    builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();


static string Row (Produit p)=>
    $"<tr><td>{WebUtility.HtmlEncode(p.Name)}</td><td>{WebUtility.HtmlEncode(p.Category)}</td><td>{p.Quantity}</td><td>{p.UnitPrix}</td>"+
    $"<td><button hx-delete='/Produits/{p.ID}' hx-target='closest tr' hx-swap='delete'>DELETE</button></td>" +
    $"</tr>";


app.MapGet("/Produits", async (AppDbContext db)=>
{
    var produits = await db.Produits.ToListAsync();
    return Results.Content(String.Concat(produits.Select(Row)), "text/html");
});



app.MapPost("/Produits", async ([FromForm] Produit produit, AppDbContext db) =>
{
    db.Produits.Add(produit);
    await db.SaveChangesAsync();
    return Results.Content(Row(produit), "text/html");
}).DisableAntiforgery();

app.MapDelete("/Produits/{id}", async (int id, AppDbContext db)=>
{
    var produit = await db.Produits.FindAsync(id);
    
    if (produit is null)
        return Results.NotFound();

    db.Produits.Remove(produit);
    await db.SaveChangesAsync();

    return Results.Ok();
});

app.Run();
