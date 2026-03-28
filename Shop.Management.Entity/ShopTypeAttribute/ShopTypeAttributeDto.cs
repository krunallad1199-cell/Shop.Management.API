

namespace Shop.Management.Entity.ShopTypeAttribute
{
    public class ShopTypeAttributeDto
    {
        public int id { get; set; }
        public int? shopTypeId { get; set; }
        public int? attributeId { get; set; }
        public string? attributeName { get; set; }
        public string? dataType { get; set; }
        public bool? isRequired { get; set; }
        public bool? isActive { get; set; }
        public string? createdBy { get; set; }
        public DateTime? createdDate { get; set; }
        public string? updateBy { get; set; }
        public DateTime? updateDate { get; set; }
    }
}
