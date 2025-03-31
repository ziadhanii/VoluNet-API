// using Core.DTOs;
// using Core.Helpers;
// using Core.Specifications;
//
// namespace Core.Interfaces;
//
// public interface IPostService
// {
//     Task<Pagination<PostToReturnDto>> GetPostsAsync(string currentUserId, PostSpecParams specParams);
//     Task<PostToReturnDto> GetPostByIdAsync(int id, string currentUserId);
//     Task<PostToReturnDto> CreatePostAsync(CreatePostDto createPostDto, string currentUserId);
//     Task<PostToReturnDto> UpdatePostAsync(int id, UpdatePostDto updatePostDto, string currentUserId);
//     Task<bool> DeletePostAsync(int id, string currentUserId);
//     
//     Task<CommentToReturnDto> CreateCommentAsync(int postId, CreateCommentDto createCommentDto, string currentUserId);
//     Task<CommentToReturnDto> UpdateCommentAsync(int commentId, UpdateCommentDto updateCommentDto, string currentUserId);
//     Task<bool> DeleteCommentAsync(int commentId, string currentUserId);
//     
//     Task<bool> LikePostAsync(int postId, string currentUserId);
//     Task<bool> UnlikePostAsync(int postId, string currentUserId);
//     
//     Task<ReportToReturnDto> CreateReportAsync(int postId, CreateReportDto createReportDto, string currentUserId);
//     Task<IEnumerable<ReportToReturnDto>> GetReportsAsync(bool isResolved = false);
//     Task<ReportToReturnDto> ResolveReportAsync(int reportId, string resolution);
// } 