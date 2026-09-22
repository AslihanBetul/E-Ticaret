using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace MultiShop.Catalog.Entities
{
    public class About
    {


        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public String AboutId { get; set; }
        public String Description { get; set; }
        public String Address { get; set; }
        public String Email { get; set; }
        public String Phone { get; set; }
    }
}
