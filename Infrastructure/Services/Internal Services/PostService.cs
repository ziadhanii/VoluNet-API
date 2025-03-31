// using AutoMapper;
// using Core;
// using Core.DTOs;
// using Core.Entities;
// using Core.Interfaces;
// using Core.Specifications;
//
// namespace Infrastructure.Services.Internal_Services;
//
// public class PostService(
//     IUnitOfWork unitOfWork,
//     IMapper mapper,
//     IPictureService pictureService)
//     : IPostService
// {
//     public async Task<IEnumerable<PostToReturnDto>> GetPostsAsync(string currentUserId)
//     {
//         var spec = new PostSpecification();
//         var posts = await unitOfWork.Repository<Post>().GetAllWithSpecAsync(spec);
//         var postsDto = mapper.Map<IEnumerable<PostToReturnDto>>(posts);
//
//         foreach (var post in postsDto)
//         {
//             post.IsLikedByCurrentUser = await IsPostLikedByUser(post.Id, currentUserId);
//             post.IsAuthor = post.AuthorId == currentUserId;
//         }
//
//         return postsDto;
//     }
//
//     public async Task<PostToReturnDto> GetPostByIdAsync(int id, string currentUserId)
//     {
//         var spec = new PostSpecification(id);
//         var post = await unitOfWork.Repository<Post>().GetEntityByIdWithSpecAsync(spec);
//
//         if (post == null)
//             return null;
//
//         var postDto = mapper.Map<PostToReturnDto>(post);
//         postDto.IsLikedByCurrentUser = await IsPostLikedByUser(id, currentUserId);
//         postDto.IsAuthor = post.AuthorId == currentUserId;
//
//         return postDto;
//     }
//
//     public async Task<PostToReturnDto> CreatePostAsync(CreatePostDto createPostDto, string currentUserId)
//     {
//         var post = mapper.Map<Post>(createPostDto);
//         post.AuthorId = currentUserId;
//
//         if (createPostDto.Image != null)
//         {
//             post.ImageUrl = await pictureService.SavePicture(createPostDto.Image);
//         }
//
//         await unitOfWork.Repository<Post>().AddAsync(post);
//         var result = await unitOfWork.CompleteAsync();
//
//         if (result <= 0)
//             return null;
//
//         var spec = new PostSpecification(post.Id);
//         var createdPost = await unitOfWork.Repository<Post>().GetEntityByIdWithSpecAsync(spec);
//         var postDto = mapper.Map<PostToReturnDto>(createdPost);
//         postDto.IsLikedByCurrentUser = false;
//         postDto.IsAuthor = true;
//
//         return postDto;
//     }
//
//     public async Task<PostToReturnDto> UpdatePostAsync(int id, UpdatePostDto updatePostDto, string currentUserId)
//     {
//         var spec = new PostSpecification(id);
//         var post = await unitOfWork.Repository<Post>().GetEntityByIdWithSpecAsync(spec);
//
//         if (post == null)
//             return null;
//
//         if (post.AuthorId != currentUserId)
//             return null;
//
//         mapper.Map(updatePostDto, post);
//         post.UpdatedAt = DateTime.UtcNow;
//
//         if (updatePostDto.Image != null)
//         {
//             if (!string.IsNullOrEmpty(post.ImageUrl))
//             {
//                 await pictureService.DeletePictureAsync(post.ImageUrl);
//             }
//             post.ImageUrl = await pictureService.SavePicture(updatePostDto.Image);
//         }
//
//         unitOfWork.Repository<Post>().Update(post);
//         var result = await unitOfWork.CompleteAsync();
//
//         if (result <= 0)
//             return null;
//
//         spec = new PostSpecification(id);
//         var updatedPost = await unitOfWork.Repository<Post>().GetEntityByIdWithSpecAsync(spec);
//         var postDto = mapper.Map<PostToReturnDto>(updatedPost);
//         postDto.IsLikedByCurrentUser = await IsPostLikedByUser(id, currentUserId);
//         postDto.IsAuthor = true;
//
//         return postDto;
//     }
//
//     public async Task<bool> DeletePostAsync(int id, string currentUserId)
//     {
//         var spec = new PostSpecification(id);
//         var post = await unitOfWork.Repository<Post>().GetEntityByIdWithSpecAsync(spec);
//
//         if (post == null)
//             return false;
//
//         if (post.AuthorId != currentUserId)
//             return false;
//
//         if (!string.IsNullOrEmpty(post.ImageUrl))
//         {
//             await pictureService.DeletePictureAsync(post.ImageUrl);
//         }
//
//         unitOfWork.Repository<Post>().Delete(post);
//         var result = await unitOfWork.CompleteAsync();
//
//         return result > 0;
//     }
//
//     public async Task<CommentToReturnDto> CreateCommentAsync(int postId, CreateCommentDto createCommentDto, string currentUserId)
//     {
//         var post = await unitOfWork.Repository<Post>().GetByIdAsync(postId);
//         if (post == null)
//             return null;
//
//         var comment = mapper.Map<Comment>(createCommentDto);
//         comment.PostId = postId;
//         comment.AuthorId = currentUserId;
//
//         await unitOfWork.Repository<Comment>().AddAsync(comment);
//         var result = await unitOfWork.CompleteAsync();
//
//         if (result <= 0)
//             return null;
//
//         var spec = new CommentSpecification(postId);
//         var comments = await unitOfWork.Repository<Comment>().GetAllWithSpecAsync(spec);
//         var createdComment = comments.FirstOrDefault(c => c.Id == comment.Id);
//
//         return mapper.Map<CommentToReturnDto>(createdComment);
//     }
//
//     public async Task<CommentToReturnDto> UpdateCommentAsync(int postId, int commentId, UpdateCommentDto updateCommentDto, string currentUserId)
//     {
//         var spec = new CommentSpecification(postId);
//         var comments = await unitOfWork.Repository<Comment>().GetAllWithSpecAsync(spec);
//         var comment = comments.FirstOrDefault(c => c.Id == commentId);
//
//         if (comment == null)
//             return null;
//
//         if (comment.AuthorId != currentUserId)
//             return null;
//
//         mapper.Map(updateCommentDto, comment);
//         comment.UpdatedAt = DateTime.UtcNow;
//
//         unitOfWork.Repository<Comment>().Update(comment);
//         var result = await unitOfWork.CompleteAsync();
//
//         if (result <= 0)
//             return null;
//
//         spec = new CommentSpecification(postId);
//         comments = await unitOfWork.Repository<Comment>().GetAllWithSpecAsync(spec);
//         var updatedComment = comments.FirstOrDefault(c => c.Id == commentId);
//
//         return mapper.Map<CommentToReturnDto>(updatedComment);
//     }
//
//     public async Task<bool> DeleteCommentAsync(int postId, int commentId, string currentUserId)
//     {
//         var spec = new CommentSpecification(postId);
//         var comments = await unitOfWork.Repository<Comment>().GetAllWithSpecAsync(spec);
//         var comment = comments.FirstOrDefault(c => c.Id == commentId);
//
//         if (comment == null)
//             return false;
//
//         if (comment.AuthorId != currentUserId)
//             return false;
//
//         unitOfWork.Repository<Comment>().Delete(comment);
//         var result = await unitOfWork.CompleteAsync();
//
//         return result > 0;
//     }
//
//     public async Task<bool> LikePostAsync(int postId, string currentUserId)
//     {
//         var post = await unitOfWork.Repository<Post>().GetByIdAsync(postId);
//         if (post == null)
//             return false;
//
//         var like = await unitOfWork.Repository<Like>().GetFirstOrDefaultAsync(l => 
//             l.PostId == postId && l.UserId == currentUserId);
//
//         if (like != null)
//             return false;
//
//         like = new Like
//         {
//             PostId = postId,
//             UserId = currentUserId
//         };
//
//         await unitOfWork.Repository<Like>().AddAsync(like);
//         var result = await unitOfWork.CompleteAsync();
//
//         return result > 0;
//     }
//
//     public async Task<bool> UnlikePostAsync(int postId, string currentUserId)
//     {
//         var like = await unitOfWork.Repository<Like>().GetFirstOrDefaultAsync(l => 
//             l.PostId == postId && l.UserId == currentUserId);
//
//         if (like == null)
//             return false;
//
//         unitOfWork.Repository<Like>().Delete(like);
//         var result = await unitOfWork.CompleteAsync();
//
//         return result > 0;
//     }
//
//     public async Task<ReportToReturnDto> CreateReportAsync(int postId, CreateReportDto createReportDto, string currentUserId)
//     {
//         var post = await unitOfWork.Repository<Post>().GetByIdAsync(postId);
//         if (post == null)
//             return null;
//
//         var report = mapper.Map<Report>(createReportDto);
//         report.PostId = postId;
//         report.ReporterId = currentUserId;
//
//         await unitOfWork.Repository<Report>().AddAsync(report);
//         var result = await unitOfWork.CompleteAsync();
//
//         if (result <= 0)
//             return null;
//
//         var spec = new ReportSpecification(report.Id);
//         var createdReport = await unitOfWork.Repository<Report>().GetEntityByIdWithSpecAsync(spec);
//
//         return mapper.Map<ReportToReturnDto>(createdReport);
//     }
//
//     public async Task<IEnumerable<ReportToReturnDto>> GetReportsAsync(bool isResolved = false)
//     {
//         var spec = new ReportSpecification(isResolved);
//         var reports = await unitOfWork.Repository<Report>().GetAllWithSpecAsync(spec);
//         return mapper.Map<IEnumerable<ReportToReturnDto>>(reports);
//     }
//
//     public async Task<ReportToReturnDto> ResolveReportAsync(int reportId, string resolution)
//     {
//         var spec = new ReportSpecification(reportId);
//         var report = await unitOfWork.Repository<Report>().GetEntityByIdWithSpecAsync(spec);
//
//         if (report == null)
//             return null;
//
//         if (report.IsResolved)
//             return null;
//
//         report.IsResolved = true;
//         report.Resolution = resolution;
//         report.ResolvedAt = DateTime.UtcNow;
//
//         unitOfWork.Repository<Report>().Update(report);
//         var result = await unitOfWork.CompleteAsync();
//
//         if (result <= 0)
//             return null;
//
//         spec = new ReportSpecification(reportId);
//         var updatedReport = await unitOfWork.Repository<Report>().GetEntityByIdWithSpecAsync(spec);
//
//         return mapper.Map<ReportToReturnDto>(updatedReport);
//     }
//
//     private async Task<bool> IsPostLikedByUser(int postId, string userId)
//     {
//         var like = await unitOfWork.Repository<Like>().GetFirstOrDefaultAsync(l => 
//             l.PostId == postId && l.UserId == userId);
//         return like != null;
//     }
// } 