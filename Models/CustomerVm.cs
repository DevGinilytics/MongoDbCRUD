

using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.ComponentModel.DataAnnotations;

namespace CRUDMongo.Models
{
    public class Customer
    {
        [BsonId] // Tells MongoDB this is the primary key
        [BsonRepresentation(BsonType.ObjectId)]
        [Key] // Helps OData treat it as a key
        public string? Id { get; set; }

        public string? Name { get; set; }
        public string? Email { get; set; }
    }

    public class Order
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        [Key]
        public string? Id { get; set; }

        [BsonRepresentation(BsonType.ObjectId)]  
        public string? CustomerId { get; set; }

        public string? Product { get; set; }
        public decimal Amount { get; set; }
    }

}
