using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace MultiShop.Catalog.Entities
{
    public class Category
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public String CategoryID { get; set; }
        public String CategoryName { get; set; }
        public String ImageUrl { get; set; }
    }
}
