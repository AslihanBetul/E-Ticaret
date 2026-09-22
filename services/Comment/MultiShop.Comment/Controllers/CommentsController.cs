using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MultiShop.Comment.Context;
using MultiShop.Comment.Entities;

namespace MultiShop.Comment.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [AllowAnonymous]
    public class CommentsController : ControllerBase
    {

        private readonly CommentContext _commentContext;

        public CommentsController(CommentContext commentContext)
        {
            _commentContext = commentContext;
        }

        [HttpGet]
        public IActionResult GeCommentListt()
        {
            var values = _commentContext.UserComments.ToList();
            return Ok(values);
        }

        [HttpPost]
        public IActionResult CreateComment(UserComment userComment)
        {
          
            _commentContext.UserComments.Add(userComment);
            _commentContext.SaveChanges();
            return Ok("Yorum başarıyla eklendi");

        }
        [HttpDelete("{id}")]
        public IActionResult DeleteComment(int id)
        {
            var value = _commentContext.UserComments.Find(id);
            if (value == null)
            {
                return NotFound("Yorum bulunamadı");
            }

            _commentContext.UserComments.Remove(value);
            _commentContext.SaveChanges();
            return Ok("Yorum başarıyla silindi");
        }

        [HttpGet("{id}")]

        public IActionResult GetCommentById(int id)
        {

            var value = _commentContext.UserComments.Find(id);
            if (value == null)
            {
                return NotFound("Yorum bulunamadı");
            }
            return Ok(value);
        }



        [HttpPut("{id}")]
        public IActionResult UpdateComment(int id, UserComment userComment)
        {
            var value = _commentContext.UserComments.Find(id);
            if (value == null)
            {
                return NotFound();
            }

            value.NameSurname = userComment.NameSurname;
            value.Email = userComment.Email;
            value.CommentDetail = userComment.CommentDetail;
            value.Rating = userComment.Rating;
            value.ImageUrl = userComment.ImageUrl;
            value.CreatedDate = userComment.CreatedDate;

            _commentContext.SaveChanges();

            return Ok("Güncellendi");
        }


        [HttpGet("CommentListByProductId")]
        public IActionResult CommentListByProductId(string id)
        {
            var value = _commentContext.UserComments.Where(x => x.ProductId == id).ToList();
            return Ok(value);
        }

    }
}
