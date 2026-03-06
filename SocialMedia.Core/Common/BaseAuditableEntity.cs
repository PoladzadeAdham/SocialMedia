namespace SocialMedia.Core.Common
{
    public class BaseAuditableEntity : BaseEntity
    {
        public DateTime CreatedDate { get; set; }
        public string CreatedBy { get; set; } = string.Empty;
        public DateTime? UpdatedDate { get; set; }
        public string UpdatedBy { get; set;} = string.Empty;
        public DateTime? DeletedDate { get; set; }
        public string? DeletedBy { get; set; } = string.Empty;
        public bool IsDeleted { get; set; } = false;
        public bool IsHardDeleted { get; set; }

    }
}
