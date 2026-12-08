


using Microsoft.AspNetCore.Http.HttpResults;
using MyFirstCrud.Data;
using MyFirstCrud.Entities;
using Npgsql;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen();
builder.Services.AddSingleton<AppDbContext>();

var app = builder.Build();
var connection  = builder.Configuration.GetConnectionString("DefaultConnection");
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();

}

app.UseHttpsRedirection();


app.MapGet("/product", () =>
{
    List<Product> products = new List<Product>();

    using (NpgsqlConnection connection1 =
           new NpgsqlConnection(connection))
    {
        connection1.Open();

        NpgsqlCommand command = connection1.CreateCommand();
        command.CommandText = "SELECT * FROM Products";

        NpgsqlDataReader reader = command.ExecuteReader();

        while (reader.Read())
        {
            Product product = new Product();

            product.Id = reader.GetInt32(0);
            product.Name = reader.GetString(1);
            product.Price = reader.GetDecimal(2);

            products.Add(product);
        }
    }

    return products;



// MapGet — endpoint барои гирифтани маълумот месозад.
// List<Product> — рӯйхати маҳсулотро нигоҳ медорад.
// new List<Product>() — рӯйхати холӣ месозад.
// using — Connection-ро баъди анҷоми кор автоматӣ мебандад.
// NpgsqlConnection — пайвастшавӣ ба PostgreSQL месозад.
// Open() — ба Database пайваст мешавад.
// CreateCommand() — SQL Command месозад.
// CommandText — SQL query-ро муайян мекунад.
// SELECT * — ҳамаи сутунҳои ҷадвалро мегирад.
// ExecuteReader() — SQL-ро иҷро карда, натиҷаро барои хондан медиҳад.
// while — то охири натиҷа давр мезанад.
// Read() — ба сатри навбатии натиҷа мегузарад.
// new Product() — объекти нави Product месозад.
// GetInt32(0) — қимати сутуни якумро мехонад (Id).
// GetString(1) — қимати сутуни дуюмро мехонад (Name).
// GetDecimal(2) — қимати сутуни сеюмро мехонад (Price).
// products.Add(product) — маҳсулотро ба List илова мекунад.
// return products — рӯйхати маҳсулотро ба API бармегардонад.
});


app.MapPost("/product", (Product product) =>
{

    List<Product> products = new List<Product>();
    using(NpgsqlConnection connection2 = new NpgsqlConnection(connection))
    {
        connection2.Open();

        NpgsqlCommand npgsqlCommand = connection2.CreateCommand();

        npgsqlCommand.CommandText= 
         "INSERT INTO Products (Name, Price) VALUES (@name, @price)";

        npgsqlCommand.Parameters.AddWithValue("@name",product.Name);
        npgsqlCommand.Parameters.AddWithValue("@price", product.Price);

        npgsqlCommand.ExecuteNonQuery();
    }
     
    return Results.Ok("Product added successfully") ;



// POST — барои илова кардани маҳсулоти нав истифода мешавад.
// Product product — маълумоти аз API омадаро қабул мекунад.
// using — баъди анҷоми кор Connection-ро автоматӣ мебандад.
// NpgsqlConnection — ба PostgreSQL пайвастшавӣ месозад.
// Open() — Connection-ро мекушояд ва ба Database пайваст мешавад.
// CreateCommand() — SQL Command месозад.
// CommandText — SQL query-ро муайян мекунад.
// INSERT INTO — маълумоти навро ба ҷадвал илова мекунад.
// @name ва @price — параметрҳои SQL мебошанд.
// AddWithValue() — қиматҳои Name ва Price-ро ба параметрҳо медиҳад.
// ExecuteNonQuery() — SQL-и INSERT-ро иҷро мекунад.
// Results.Ok() — ҷавоби муваффақиятро ба API бармегардонад.


});


app.MapPut("/product/{id}",(int id,Product product) =>
{
     using(NpgsqlConnection connection2 = new NpgsqlConnection(connection))
    {
        connection2.Open();

        NpgsqlCommand npgsqlCommand = connection2.CreateCommand();

        npgsqlCommand.CommandText= 
         "UPDATE Products SET Name = @name, Price = @price WHERE Id = @id";

        npgsqlCommand.Parameters.AddWithValue("@id", id);
        npgsqlCommand.Parameters.AddWithValue("@name", product.Name);
        npgsqlCommand.Parameters.AddWithValue("@price", product.Price);

        int rowsAffected = npgsqlCommand.ExecuteNonQuery();

        if(rowsAffected == 0)
        {
            return Results.NotFound("Product not found");
        }
    }
     
    return Results.Ok("Product update successfully") ;



// MapPut — endpoint барои тағйир додани маълумот месозад.
// {id} — ID-и маҳсулотро аз URL мегирад.
// int id — ID-и маҳсулоти интихобшуда.
// Product product — маълумоти нави маҳсулотро қабул мекунад.
// using — Connection-ро баъди анҷоми кор мебандад.
// Open() — ба PostgreSQL пайваст мешавад.
// CreateCommand() — SQL Command месозад.
// CommandText — SQL query барои UPDATE.
// SET — қиматҳои навро таъин мекунад.
// WHERE — муайян мекунад, ки кадом маҳсулот тағйир ёбад.
// AddWithValue() — қиматҳоро ба параметрҳои SQL медиҳад.
// ExecuteNonQuery() — UPDATE-ро иҷро мекунад.
// rowsAffected — шумораи сатрҳои тағйирёфтаро мегирад.
// NotFound() — агар маҳсулот ёфт нашавад, ҷавоби 404 медиҳад.
// Results.Ok() — ҷавоби муваффақиятро бармегардонад.

});



app.MapDelete("/product/{id}", (int id) =>
{
    using(NpgsqlConnection npgsqlConnection = new NpgsqlConnection(connection))
    {
    npgsqlConnection.Open();

    NpgsqlCommand npgsqlCommand = npgsqlConnection.CreateCommand();
     
    npgsqlCommand.CommandText =
    "DELETE FROM Products WHERE Id = @id";
        
    npgsqlCommand.Parameters.AddWithValue("@id", id);

    int rowsAffected = npgsqlCommand.ExecuteNonQuery();

        if(rowsAffected == 0)
        {
            return Results.NotFound("Product not found");
        }

    }

     return Results.Ok("Product deleted successfully");


// MapDelete — endpoint барои нест кардани маҳсулот.
// {id} — ID-и маҳсулотро аз URL мегирад.
// int id — ID-и маҳсулоте, ки нест мекунем.
// using — Connection-ро баъди кор мебандад.
// Open() — ба PostgreSQL пайваст мешавад.
// CreateCommand() — SQL Command месозад.
// CommandText — SQL query барои DELETE.
// WHERE — муайян мекунад, ки кадом маҳсулот нест шавад.
// AddWithValue() — ID-ро ба параметри @id медиҳад.
// ExecuteNonQuery() — фармони DELETE-ро иҷро мекунад.
// rowsAffected — шумораи сатрҳои нестшударо нишон медиҳад.
// NotFound() — агар маҳсулот вуҷуд надошта бошад, 404 медиҳад.
// Results.Ok() — ҷавоби муваффақиятро бармегардонад.   


});


app.Run();


