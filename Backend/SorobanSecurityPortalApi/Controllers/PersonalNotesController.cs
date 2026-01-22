using SorobanSecurityPortalApi.Common.Extensions;
using SorobanSecurityPortalApi.Data.Processors;
using SorobanSecurityPortalApi.Models.DbModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace SorobanSecurityPortalApi.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/v1/personal-notes")]
    public class PersonalNotesController : ControllerBase
    {
        private readonly IPersonalNoteProcessor _processor;
        
        public PersonalNotesController(IPersonalNoteProcessor processor)
        {
            _processor = processor;
        }

        [HttpPost]
        public async Task<IActionResult> AddOrUpdate([FromBody] PersonalNoteModel model)
        {
            var loginId = this.GetLogin();
            if (loginId == null) return Unauthorized();
            
            // Ensure the note belongs to the current user
            // We use the login ID from the token, ignoring whatever might be in the body for LoginId
            if (long.TryParse(loginId, out var id))
            {
                model.LoginId = (int)id;
            }
            else
            {
                // Fallback or error handling if ID format is unexpected, purely illustrative
                return BadRequest("Invalid user ID");
            }

            var result = await _processor.AddOrUpdate(model);
            return Ok(result);
        }

        [HttpGet("{vulnerabilityId}")]
        public async Task<IActionResult> Get(int vulnerabilityId)
        {
            var loginIdStr = this.GetLogin();
            if (loginIdStr == null || !int.TryParse(loginIdStr, out var loginId)) return Unauthorized();

            var result = await _processor.Get(loginId, vulnerabilityId);
            return Ok(result);
        }

        [HttpGet("my")]
        public async Task<IActionResult> GetMyNotes()
        {
            var loginIdStr = this.GetLogin();
            if (loginIdStr == null || !int.TryParse(loginIdStr, out var loginId)) return Unauthorized();

            var result = await _processor.GetList(loginId);
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var loginIdStr = this.GetLogin();
            if (loginIdStr == null || !int.TryParse(loginIdStr, out var loginId)) return Unauthorized();

            await _processor.Delete(id, loginId);
            return Ok();
        }
    }
}
