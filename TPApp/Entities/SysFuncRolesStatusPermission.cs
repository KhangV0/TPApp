using System.ComponentModel.DataAnnotations.Schema;

namespace TPApp.Entities
{
    [Table("SysFuncRolesStatusPermission")]
    public class SysFuncRolesStatusPermission
    {
        public int FunctionId { get; set; }
        public int RoleId { get; set; }
        public byte StatusId { get; set; }
        public int? AuditNumber { get; set; }
        public string? Domain { get; set; }
        public int? LanguageId { get; set; }
        public int? ParentId { get; set; }
        public int? SiteId { get; set; }
    }
}
