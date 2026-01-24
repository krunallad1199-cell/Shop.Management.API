namespace Shop.Management.Entity.Attribute
{
    public class AttributeDto
    {
        public int attributeId { get; set; }
        public string? name { get; set; }
        public string? dataType { get; set; }
        public bool? isActive { get; set; }
        public bool isDeleted { get; set; }
        public string? createdBy { get; set; }
        public DateTime createdDate { get; set; }
        public string? updateBy { get; set; }
        public DateTime? updateDate { get; set; }
        public string? deletedBy { get; set; }
        public DateTime? deletedDate { get; set; }
    }
}
