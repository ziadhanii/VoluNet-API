// using Core.DTOs;
// using Core.Interfaces;
// using Microsoft.AspNetCore.Authorization;
// using Microsoft.AspNetCore.Mvc;
// using API.Errors;
//
// namespace API.Controllers;
//
// [Authorize]
// public class PostsController(IPostService postService) : BaseApiController
// {
//     [HttpGet]
//     public async Task<ActionResult<IEnumerable<PostToReturnDto>>> GetPosts()
//     {
//         try
//         {
//             var posts = await postService.GetPostsAsync(User.GetId());
//             return Ok(posts);
//         }
//         catch (Exception ex)
//         {
//             return BadRequest(new ApiResponse(400, ex.Message));
//         }
//     }
//
//     [HttpGet("{id}")]
//     public async Task<ActionResult<PostToReturnDto>> GetPost(int id)
//     {
//         try
//         {
//             var post = await postService.GetPostByIdAsync(id, User.GetId());
//             if (post == null)
//                 return NotFound(new ApiResponse(404, "Post not found"));
//
//             return Ok(post);
//         }
//         catch (Exception ex)
//         {
//             return BadRequest(new ApiResponse(400, ex.Message));
//         }
//     }
//
//     [HttpPost]
//     public async Task<ActionResult<PostToReturnDto>> CreatePost([FromForm] CreatePostDto createPostDto)
//     {
//         try
//         {
//             var post = await postService.CreatePostAsync(createPostDto, User.GetId());
//             if (post == null)
//                 return BadRequest(new ApiResponse(400, "Failed to create post"));
//
//             return CreatedAtAction(nameof(GetPost), new { id = post.Id }, post);
//         }
//         catch (Exception ex)
//         {
//             return BadRequest(new ApiResponse(400, ex.Message));
//         }
//     }
//
//     [HttpPut("{id}")]
//     public async Task<ActionResult<PostToReturnDto>> UpdatePost(int id, [FromForm] UpdatePostDto updatePostDto)
//     {
//         try
//         {
//             var post = await postService.UpdatePostAsync(id, updatePostDto, User.GetId());
//             if (post == null)
//                 return NotFound(new ApiResponse(404, "Post not found or you are not authorized to update it"));
//
//             return Ok(post);
//         }
//         catch (Exception ex)
//         {
//             return BadRequest(new ApiResponse(400, ex.Message));
//         }
//     }
//
//     [HttpDelete("{id}")]
//     public async Task<ActionResult> DeletePost(int id)
//     {
//         try
//         {
//             var result = await postService.DeletePostAsync(id, User.GetId());
//             if (!result)
//                 return NotFound(new ApiResponse(404, "Post not found or you are not authorized to delete it"));
//
//             return Ok(new ApiResponse(200, "Post deleted successfully"));
//         }
//         catch (Exception ex)
//         {
//             return BadRequest(new ApiResponse(400, ex.Message));
//         }
//     }
//
//     [HttpPost("{postId}/comments")]
//     public async Task<ActionResult<CommentToReturnDto>> CreateComment(int postId, [FromBody] CreateCommentDto createCommentDto)
//     {
//         try
//         {
//             var comment = await postService.CreateCommentAsync(postId, createCommentDto, User.GetId());
//             if (comment == null)
//                 return BadRequest(new ApiResponse(400, "Failed to create comment"));
//
//             return CreatedAtAction(nameof(GetPost), new { id = postId }, comment);
//         }
//         catch (Exception ex)
//         {
//             return BadRequest(new ApiResponse(400, ex.Message));
//         }
//     }
//
//     [HttpPut("{postId}/comments/{commentId}")]
//     public async Task<ActionResult<CommentToReturnDto>> UpdateComment(int postId, int commentId, [FromBody] UpdateCommentDto updateCommentDto)
//     {
//         try
//         {
//             var comment = await postService.UpdateCommentAsync(commentId, updateCommentDto, User.GetId());
//             if (comment == null)
//                 return NotFound(new ApiResponse(404, "Comment not found or you are not authorized to update it"));
//
//             return Ok(comment);
//         }
//         catch (Exception ex)
//         {
//             return BadRequest(new ApiResponse(400, ex.Message));
//         }
//     }
//
//     [HttpDelete("{postId}/comments/{commentId}")]
//     public async Task<ActionResult> DeleteComment(int postId, int commentId)
//     {
//         try
//         {
//             var result = await postService.DeleteCommentAsync(commentId, User.GetId());
//             if (!result)
//                 return NotFound(new ApiResponse(404, "Comment not found or you are not authorized to delete it"));
//
//             return Ok(new ApiResponse(200, "Comment deleted successfully"));
//         }
//         catch (Exception ex)
//         {
//             return BadRequest(new ApiResponse(400, ex.Message));
//         }
//     }
//
//     [HttpPost("{postId}/like")]
//     public async Task<ActionResult> LikePost(int postId)
//     {
//         try
//         {
//             var result = await postService.LikePostAsync(postId, User.GetId());
//             if (!result)
//                 return BadRequest(new ApiResponse(400, "Failed to like post"));
//
//             return Ok(new ApiResponse(200, "Post liked successfully"));
//         }
//         catch (Exception ex)
//         {
//             return BadRequest(new ApiResponse(400, ex.Message));
//         }
//     }
//
//     [HttpDelete("{postId}/like")]
//     public async Task<ActionResult> UnlikePost(int postId)
//     {
//         try
//         {
//             var result = await postService.UnlikePostAsync(postId, User.GetId());
//             if (!result)
//                 return BadRequest(new ApiResponse(400, "Failed to unlike post"));
//
//             return Ok(new ApiResponse(200, "Post unliked successfully"));
//         }
//         catch (Exception ex)
//         {
//             return BadRequest(new ApiResponse(400, ex.Message));
//         }
//     }
//
//     [HttpPost("{postId}/reports")]
//     public async Task<ActionResult<ReportToReturnDto>> CreateReport(int postId, [FromBody] CreateReportDto createReportDto)
//     {
//         try
//         {
//             var report = await postService.CreateReportAsync(postId, createReportDto, User.GetId());
//             if (report == null)
//                 return BadRequest(new ApiResponse(400, "Failed to create report"));
//
//             return CreatedAtAction(nameof(GetPost), new { id = postId }, report);
//         }
//         catch (Exception ex)
//         {
//             return BadRequest(new ApiResponse(400, ex.Message));
//         }
//     }
//
//     [HttpGet("reports")]
//     [Authorize(Roles = "Admin")]
//     public async Task<ActionResult<IEnumerable<ReportToReturnDto>>> GetReports([FromQuery] bool isResolved = false)
//     {
//         try
//         {
//             var reports = await postService.GetReportsAsync(isResolved);
//             return Ok(reports);
//         }
//         catch (Exception ex)
//         {
//             return BadRequest(new ApiResponse(400, ex.Message));
//         }
//     }
//
//     [HttpPut("reports/{reportId}/resolve")]
//     [Authorize(Roles = "Admin")]
//     public async Task<ActionResult<ReportToReturnDto>> ResolveReport(int reportId, [FromBody] string resolution)
//     {
//         try
//         {
//             var report = await postService.ResolveReportAsync(reportId, resolution);
//             if (report == null)
//                 return NotFound(new ApiResponse(404, "Report not found or already resolved"));
//
//             return Ok(report);
//         }
//         catch (Exception ex)
//         {
//             return BadRequest(new ApiResponse(400, ex.Message));
//         }
//     }
// } 