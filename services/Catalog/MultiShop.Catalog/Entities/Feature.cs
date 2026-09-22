using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace MultiShop.Catalog.Entities
{
    public class Feature
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public String FeatureId { get; set; }
        public String Title { get; set; }
        public String Icon { get; set; }
    }
}
