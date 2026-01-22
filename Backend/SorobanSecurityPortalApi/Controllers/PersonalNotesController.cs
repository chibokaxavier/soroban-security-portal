using SorobanSecurityPortalApi.Common;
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
        private readonly IUserContextAccessor _userContextAccessor;
        
        public PersonalNotesController(IPersonalNoteProcessor processor, IUserContextAccessor userContextAccessor)
        {
            _processor = processor;
            _userContextAccessor = userContextAccessor;
        }

        [HttpPost]
        public async Task<IActionResult> AddOrUpdate([FromBody] PersonalNoteModel model)
        {
            var loginId = await _userContextAccessor.GetLoginIdAsync();
            if (loginId == 0) return Unauthorized();
            
            // Ensure the note belongs to the current user
            model.LoginId = loginId;

            var result = await _processor.AddOrUpdate(model);
            return Ok(result);
        }

        [HttpGet("{vulnerabilityId}")]
        public async Task<IActionResult> Get(int vulnerabilityId)
        {
            var loginId = await _userContextAccessor.GetLoginIdAsync();
            if (loginId == 0) return Unauthorized();

            var result = await _processor.Get(loginId, vulnerabilityId);
            return Ok(result);
        }

        [HttpGet("my")]
        public async Task<IActionResult> GetMyNotes()
        {
            var loginId = await _userContextAccessor.GetLoginIdAsync();
            if (loginId == 0) return Unauthorized();

            var result = await _processor.GetList(loginId);
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var loginId = await _userContextAccessor.GetLoginIdAsync();
            if (loginId == 0) return Unauthorized();

            await _processor.Delete(id, loginId);
            return Ok();
        }
    }
}
