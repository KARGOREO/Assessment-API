using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace RiceInspectionApp.Models
{
    public class InspectionsModel
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        [BsonElement("name")]
        public string Name { get; set; } = string.Empty;

        [BsonElement("createDate")]
        public DateTime CreateDate { get; set; }

        [BsonElement("updateDate")]
        public DateTime UpdateDate { get; set; }

        [BsonElement("imageLink")]
        public string ImageLink { get; set; } = string.Empty;

        [BsonElement("inspectionID")]
        public string InspectionID { get; set; } = string.Empty;

        [BsonElement("standardID")]
        public string StandardID { get; set; } = string.Empty;

        [BsonElement("note")]
        public string Note { get; set; } = string.Empty;

        [BsonElement("standardName")]
        public string StandardName { get; set; } = string.Empty;

        [BsonElement("samplingDate")]
        public string SamplingDate { get; set; } = string.Empty;

        [BsonElement("samplingPoint")]
        public List<string> SamplingPoint { get; set; } = new();

        [BsonElement("price")]
        public decimal Price { get; set; }

        [BsonElement("standardData")]
        public List<StandardDataItem> StandardData { get; set; } = new();
    }

}
