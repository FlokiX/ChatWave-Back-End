using Microsoft.AspNetCore.Mvc;
using MyChatApp.Application.Interfaces;
using MyChatApp.Domain.Entities;

namespace MyChatApp.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ContactsController : ControllerBase
    {
        private readonly IContactService _contactService;

        public ContactsController(IContactService contactService)
        {
            _contactService = contactService;
        }

        // GET api/contacts/{userId}
        [HttpGet("{userId}")]
        public async Task<ActionResult<List<Contact>>> GetContacts(Guid userId)
        {
            var contacts = await _contactService.GetContactsForUserAsync(userId);
            return Ok(contacts);
        }

        // POST api/contacts/{ownerUserId}/add
        [HttpPost("{ownerUserId}/add")]
        public async Task<ActionResult<Contact>> AddContact(Guid ownerUserId, [FromBody] AddContactRequest request)
        {
            var result = await _contactService.AddContactAsync(ownerUserId, request.TargetUsername);

            if (!result.IsSuccess)
                return BadRequest(new { errors = result.Errors });

            return Ok(result.Value);
        }

        // Удалить контакт
        [HttpDelete("{ownerUserId}/{contactId}")]
        public async Task<IActionResult> DeleteContact(Guid ownerUserId, Guid contactId)
        {
            var result = await _contactService.RemoveContactAsync(ownerUserId, contactId);

            if (!result.IsSuccess)
                return BadRequest(new { errors = result.Errors });

            return NoContent(); 
        }

    }

    public class AddContactRequest
    {
        public string TargetUsername { get; set; } = null!;
    }
}
