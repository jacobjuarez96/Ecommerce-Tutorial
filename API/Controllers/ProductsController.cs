using API.Data;
using API.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API.Controllers
{
    /*This is how dotnet knows where to send the http request
    coming in to the correct controller; the routing system
    the path[controller] is temp for the class name w/out "controller"
    so the address is
    https://localhost:5001/api/products
    []<- called attributes
    [ApiController]<- tbd
    */
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController(StoreContext context) : ControllerBase
    {
        /*
            Old school DI
            private readonly StoreContext context; our field

            public ProductsController(StoreContext context)
            {
                this.context = context
            }

            when a NEW INSTANCE of our ProductsController is created which happens 
            when it receives a HTTP request, it instantiates a new instance of the 
            StoreContext.
            if we didn't define StoreContext as a service, this wouldn't work
            which is the power of DI
        */

        /*
            Inside our api controllers, we create api endpoints
            (a specific URL + HTTP method)
            Http request use http methods...GET,POST,PUT,DELETE
            resources
        */
        [HttpGet]
        public async Task<ActionResult<List<Product>>> GetProducts()
        {


            /*
            We return an HTTP response from these HTTP endpoints.
            we do this by returning an action result type.
            we can specify what kind of thing we're going to return
            in this result
            */

            /*Now we inject our storeContext*/
            return await context.Products.ToListAsync();
            /*.ToList() is making a call to our DB as is .Find()
                we have a very small, local db on our machine
                our code is super small, so synchronous is not
                going to make a huge difference. but for scalability
                we need asynchronous

                a web server has a limited amount of threads
                if a request comes in and encounters synchronous code
                then that thread is blocked until that request has 
                completed and it's returned the response to the client.

                if our server has 10 threads, and 20 customers making 
                request to our API server, things are going to get slowed 
                down and the requests are going to get blocked or QUEUED

                async Task<>
                our request gets delegated to a Task
                that goes off and queries the DB. once the db responds,
                this is passed back to the original thread to return to 
                the client. while this task is going on that original 
                thread can go about servicing other request

            */

        }

        [HttpGet("{id}")]
        // api/products/2   <- we pass the id to the method
        public async Task<ActionResult<Product>> GetProduct(int id)
        {
            var product = await context.Products.FindAsync(id);
            //Find() -> if found, is attached to the
            // context and returned. If no entity is found, then null is returned.
            if (product == null) return NotFound();

            return product;
        }
        
    }
}
