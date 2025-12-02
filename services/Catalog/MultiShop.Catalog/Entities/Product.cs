using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace MultiShop.Catalog.Entities
{
    public class Product
    {

        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ProductID { get; set; }
        public string ProductName { get; set; }
        public decimal ProductPrice { get; set; }
        public string ProductImageUrl { get; set; }
        public string ProductDesc { get; set; }
        public string CategoryID { get; set; }

        [BsonIgnore]  //[BsonIgnore] özniteliği (attribute), MongoDB’ye veri kaydedilirken veya oradan okunurken bu property’nin yoksayılmasını sağlar.
        public Category Category { get; set; }  // her ürünün bir kategorisi olduğunu belirtir.


    }
}
