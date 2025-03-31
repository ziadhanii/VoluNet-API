using Core.Entities;

namespace Core.Specifications;

public class PostSpecification : BaseSpecifications<Post>
{
    public PostSpecification()
    {
        Includes.Add(p => p.Author);
        Includes.Add(p => p.Comments);
        Includes.Add(p => p.Likes);
        AddOrderByDescending(p => p.CreatedAt);
    }

    public PostSpecification(int id) : base(p => p.Id == id)
    {
        Includes.Add(p => p.Author);
        Includes.Add(p => p.Comments);
        Includes.Add(p => p.Likes);
    }
}

public class CommentSpecification : BaseSpecifications<Comment>
{
    public CommentSpecification(int postId) : base(c => c.PostId == postId)
    {
        Includes.Add(c => c.Author);
        AddOrderByDescending(c => c.CreatedAt);
    }

    public CommentSpecification(int postId, int commentId) : base(c => c.PostId == postId && c.Id == commentId)
    {
        Includes.Add(p => p.Author);
    }
}

public class LikeSpecification : BaseSpecifications<Like>
{
    public LikeSpecification(int postId) : base(l => l.PostId == postId)
    {
        Includes.Add(l => l.User);
    }

    public LikeSpecification(int postId, string userId) : base(l => l.PostId == postId && l.UserId == userId)
    {
        Includes.Add(l => l.User);
    }
}

public class ReportSpecification : BaseSpecifications<Report>
{
    public ReportSpecification(bool isResolved) : base(r => r.IsResolved == isResolved)
    {
        Includes.Add(l => l.Post);
        Includes.Add(l => l.Reporter);
        AddOrderByDescending(r => r.CreatedAt);
    }

    public ReportSpecification(int id) : base(r => r.Id == id)
    {
        Includes.Add(l => l.Post);
        Includes.Add(l => l.Reporter);
    }
} 