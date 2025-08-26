using CRUDMongo.Context;
using CRUDMongo.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Routing.Controllers;
using MongoDB.Driver;

namespace CRUDMongo.Controllers
{
    [Route("odata/[controller]")]
    
    public class OrdersController : ODataController
    {
        private readonly MongoDbContext _context;

        public OrdersController(MongoDbContext context)
        {
            _context = context;
        }

        [EnableQuery]
        [HttpGet("GetOrders")]
        public IActionResult Get()
        {
            var results = _context.Orders.Aggregate()
                .Lookup<Order, Customer, OrderJoinResult>(   // for join 
                    _context.Customers,
                    o => o.CustomerId,
                    c => c.Id,
                    j => j.CustomerData
                )
                .Unwind<OrderJoinResult, OrderJoinResult>(x => x.CustomerData) //distinct data 
                .Project(x => new OrderWithCustomerVm // select only required
                {
                    Id = x.Id,
                    Product = x.Product,
                    Amount = x.Amount,
                    CustomerName = x.CustomerData.Name
                })
                .ToList();

            return Ok(results);
        }

        [HttpPost]
        public IActionResult Post([FromBody] Order order)
        {
            _context.Orders.InsertOne(order);
            return Created(order);
        }

        [HttpPut("{id}")]
        public IActionResult Put(string id, [FromBody] Order order)
        {
            _context.Orders.ReplaceOne(o => o.Id == id, order);
            return Updated(order);
        }
    }
}
