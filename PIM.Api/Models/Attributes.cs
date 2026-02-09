namespace PIM.Api.Models
{
    public class Attributes
    {

        public int AttributeId { get; set; }
        public string Name { get; set; } = "";
        public string DataType { get; set; } = "";
        public bool IsRequired { get; set; }

    }
}
