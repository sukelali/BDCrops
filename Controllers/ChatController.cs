using BDCrops.Dto;
using Microsoft.AspNetCore.Mvc;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;

namespace BDCrops.Controllers
{
    [Route("api/chat")]
    [ApiController]
    [Produces("application/json")]
    public class ChatController : ControllerBase
    {

        private readonly Kernel _kernel;

        public ChatController(Kernel kernel)
        {
            _kernel = kernel;
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> SendMessage([FromBody] ChatRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Message))
                return BadRequest("Message cannot be empty.");

            var chat = _kernel.GetRequiredService<IChatCompletionService>();

            var result = await chat.GetChatMessageContentAsync(request.Message);

            return Ok(result.Content);
        }
    }
}
