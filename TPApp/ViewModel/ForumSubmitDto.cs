using System.ComponentModel.DataAnnotations;

namespace TPApp.ViewModel
{
    public class CreateForumTopicDto
    {
        [Required(ErrorMessage = "Vui lòng nhập họ tên.")]
        public string FullName { get; set; } = "";

        public string? Email { get; set; }

        public string? Phone { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tiêu đề.")]
        public string Title { get; set; } = "";

        public string? CategoryId { get; set; }

        // 1: Yêu cầu công nghệ thiết bị, 2: Dịch vụ tư vấn
        public int TopicType { get; set; } = 1;

        [Required(ErrorMessage = "Vui lòng nhập nội dung.")]
        public string Content { get; set; } = "";
    }

    public class CreateForumReplyDto
    {
        public long TargetId { get; set; } // The Forum ID

        [Required(ErrorMessage = "Vui lòng nhập họ tên.")]
        public string Name { get; set; } = "";

        public string? Email { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập nội dung.")]
        public string Content { get; set; } = "";
    }
}
