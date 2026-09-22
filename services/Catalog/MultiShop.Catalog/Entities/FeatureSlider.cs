using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace MultiShop.Catalog.Entities
{
    public class FeatureSlider
    {

        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public String FeatureSliderId { get; set; }
        public String Title { get; set; }
        public String Description { get; set; }
        public String ImageUrl { get; set; }
        public bool Status { get; set; }


    }
}
