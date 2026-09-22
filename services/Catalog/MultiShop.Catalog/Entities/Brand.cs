using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace MultiShop.Catalog.Entities
{
    public class Brand
    {

        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public String BrandId { get; set; }
        public String BrandName { get; set; }
        public String ImageUrl { get; set; }
    }
}
