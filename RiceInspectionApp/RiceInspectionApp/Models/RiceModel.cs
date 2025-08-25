using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace RiceInspectionApp.Models
{
    public class RiceModel
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        public string Name { get; set; } = string.Empty;
        public DateTime CreateDate { get; set; }
        public string InspectionID { get; set; } = string.Empty;
        public string StandardID { get; set; } = string.Empty;
        public string Note { get; set; } = string.Empty;
        public string StandardName { get; set; } = string.Empty;
        public DateTime SamplingDate { get; set; }
        public List<string> SamplingPoint { get; set; } = new();
        public decimal Price { get; set; }
    }
}
