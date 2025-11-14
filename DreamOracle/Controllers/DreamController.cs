using DreamOracle.Domain.DTOs;
using DreamOracle.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace DreamOracle.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DreamController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<DreamController> _logger;

        public DreamController(IMediator mediator, ILogger<DreamController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        [HttpPost("interpret-dream")]
        [ProducesResponseType(typeof(InterpretationResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
        [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<InterpretationResponse>> InterpretDream(
            [FromBody] InterpretDreamRequest request)
        {
            try
            {
                _logger.LogInformation("Interpreting dream: {Description}", request.Description);

                if (string.IsNullOrWhiteSpace(request.Description))
                {
                    return BadRequest(new { error = "Dream description is required" });
                }

                var command = new InterpretDreamCommand(request.Description);
                var result = await _mediator.Send(command);

                var response = new InterpretationResponse(
                    result.Interpretation,
                    result.LuckyNumbers,
                    result.Response
                );

                _logger.LogInformation("Dream interpretation completed successfully");
                return Ok(response);
            }
            catch (HttpRequestException ex) when (ex.Message.Contains("rate limit") || ex.Message.Contains("429"))
            {
                _logger.LogWarning(ex, "Rate limit exceeded for dream interpretation");
                return StatusCode(StatusCodes.Status429TooManyRequests, new
                {
                    error = "Too many requests. Please try again later.",
                    retryAfter = 60
                });
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "External API error during dream interpretation");
                return StatusCode(StatusCodes.Status503ServiceUnavailable, new
                {
                    error = "Service temporarily unavailable. Please try again later."
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error during dream interpretation");
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    error = "An unexpected error occurred. Please try again later."
                });
            }
        }

        [HttpPost("interpret-event")]
        [ProducesResponseType(typeof(InterpretationResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
        [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<InterpretationResponse>> InterpretEvent(
            [FromBody] InterpretEventRequest request)
        {
            try
            {
                _logger.LogInformation("Interpreting event: {Description}", request.Description);

                if (string.IsNullOrWhiteSpace(request.Description))
                {
                    return BadRequest(new { error = "Event description is required" });
                }

                var command = new InterpretEventCommand(request.Description);
                var result = await _mediator.Send(command);

                var response = new InterpretationResponse(
                    result.Interpretation,
                    result.LuckyNumbers,
                    result.Response
                );

                _logger.LogInformation("Event interpretation completed successfully");
                return Ok(response);
            }
            catch (HttpRequestException ex) when (ex.Message.Contains("rate limit") || ex.Message.Contains("429"))
            {
                _logger.LogWarning(ex, "Rate limit exceeded for event interpretation");
                return StatusCode(StatusCodes.Status429TooManyRequests, new
                {
                    error = "Too many requests. Please try again later.",
                    retryAfter = 60
                });
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "External API error during event interpretation");
                return StatusCode(StatusCodes.Status503ServiceUnavailable, new
                {
                    error = "Service temporarily unavailable. Please try again later."
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error during event interpretation");
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    error = "An unexpected error occurred. Please try again later."
                });
            }
        }

      
        public record InterpretDreamRequest(string Description);
        public record InterpretEventRequest(string Description);
        public record InterpretationResponse(
            string Interpretation,
            string[] LuckyNumbers,
            string Response
        );
    }
}