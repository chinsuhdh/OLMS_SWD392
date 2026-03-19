using OLMS_Entities.Models;

public partial class Comment
{
    public int CommentId { get; set; }
    public int? LessonId { get; set; }
    public int? UserId { get; set; }
    public int? ParentCommentId { get; set; }
    public string Content { get; set; } = null!;
    public DateTime? CreatedAt { get; set; }

    public virtual Lesson? Lesson { get; set; }
    public virtual User? User { get; set; }
    public virtual Comment? ParentComment { get; set; }
    public virtual ICollection<Comment> InverseParentComment { get; set; } = new List<Comment>();


}