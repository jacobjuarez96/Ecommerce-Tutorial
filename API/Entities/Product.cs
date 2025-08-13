using System;

namespace API.Entities;

public class Product
{
    public int Id { get; set; }

    public required string Name { get; set; }

    public required string Description { get; set; }

    public long Price { get; set; }

    public required string PictureUrl { get; set; }

    public required string Type { get; set; }

    public required string Brand { get; set; }

    public int QuantityInStock { get; set; }

}

/*

E N T I T Y    F R A M E W O R K
Entity Framework
We use it to help query the database, using c#endregion

we make an object(Entities)
Product   ->       C# <=>SQL        Data Base(Tables)

Object relational mapper -> translater
this is what entity framework

we can technically write our queries in c#, but it's written
in precarious strings


How does it work in EF??
_____________
EF gives us a CLASS called DbContext
this class provides a session with the database and manages the connection
between our database and our code.

in DbContext, we create DbSet which relates to tables in 
the ACTUAL database.

when we write queries, we are writing to the dbsets. written in c#endregion

ex. context.Products.ToList()

context is DbContext, Products, our set/"table", tolist gives us
a list of products

using(car context = AppDbContext()) #we create an instance of dbcontext, this connection
#is managed by EF. the way we use it is with DI. The framework will create a new instance
of DB context on our behalf, and when request is out of scope, EF automatically closes it 
on our behalf
{
    List<product> products = context.Products.ToList();
    #LINQ queries ^^
    foreach (var product in products)
    {
        Console.WriteLine($"{product.Id}: {prodct.Name} - ${product.Price}");
        #^ automatic mapping to c# objects
    }
}
*/
