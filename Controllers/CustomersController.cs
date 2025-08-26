using Microsoft.AspNetCore.Mvc;
using CRUDMongo.Context;
using CRUDMongo.Models;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Routing.Controllers;
using MongoDB.Driver;

namespace CRUDMongo.Controllers
{
    [Route("odata/[controller]")]
   
    public class CustomersController : ODataController
    {
        private readonly MongoDbContext _context;

        public CustomersController(MongoDbContext context)
        {
            _context = context;
        }

        [EnableQuery]
        [HttpGet("GetAll")]
        public IActionResult Get()
        {
            return Ok(_context.Customers.AsQueryable());
        }

        [HttpPost("AddCustomer")]
        public IActionResult Post([FromBody] Customer customer)
        {
            _context.Customers.InsertOne(customer);
            return Created(customer);
        }

        [HttpPut("{id}")]
        public IActionResult Put(string id, [FromBody] Customer customer)
        {
            _context.Customers.ReplaceOne(c => c.Id == id, customer);
            return Updated(customer);
        }
    }

}
