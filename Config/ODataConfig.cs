using CRUDMongo.Models;
using Microsoft.OData.Edm;
using Microsoft.OData.ModelBuilder;

namespace CRUDMongo.Config
{
    public static class ODataConfig
    {
        public static IEdmModel GetEdmModel()
        {
            var builder = new ODataConventionModelBuilder();
            builder.EntitySet<Customer>("Customers");
            builder.EntitySet<Order>("Orders");
            return builder.GetEdmModel();
        }
    }
}
