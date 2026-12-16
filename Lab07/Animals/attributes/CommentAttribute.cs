namespace Animals.attributes;

[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public class CommentAttribute : Attribute
{
    public string Comment { get; set; }

    public CommentAttribute(string comment)
    {
        Comment = comment;
    }
}
