using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace RiceInspectionApp.Models
{
    public class StandardModel
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        [BsonElement("name")]
        public string Name { get; set; } = string.Empty;

        [BsonElement("standardId")]
        public string StandardId { get; set; } = string.Empty;

        [BsonElement("createDate")]
        public DateTime CreateDate { get; set; }

        [BsonElement("standardName")]
        public string StandardName { get; set; } = string.Empty;

        [BsonElement("standardData")]
        public List<StandardDataItem> StandardData { get; set; } = new();
    }

    public class StandardDataItem
    {
        [BsonElement("key")]
        public string Key { get; set; } = string.Empty;

        [BsonElement("minLength")]
        public decimal MinLength { get; set; }

        [BsonElement("maxLength")]
        public decimal MaxLength { get; set; }

        [BsonElement("shape")]
        public List<string> Shape { get; set; } = new();

        [BsonElement("name")]
        public string Name { get; set; } = string.Empty;

        [BsonElement("conditionMin")]
        public string ConditionMin { get; set; } = string.Empty;

        [BsonElement("conditionMax")]
        public string ConditionMax { get; set; } = string.Empty;
        [BsonElement("value")]
        public decimal Value { get; set; }
    }
}
