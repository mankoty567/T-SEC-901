using Epitech.TSec901.Stg1.Domain;
using Epitech.TSec901.Stg1.Repositories;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;

namespace Epitech.TSec901.Stg1.Api.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class UserDataController : Controller
    {
        private readonly ILogger<UserDataController> _logger;
        private readonly IUserDataRepository _repository;

        public UserDataController(ILogger<UserDataController> logger, IUserDataRepository userDataRepository)
        {
            _logger = logger;
            _repository = userDataRepository;
        }

        private ActionResult NormalResponse(List<UserData> userDatas)
        {
            if (userDatas == null || !userDatas.Any())
                return NoContent();

            var count = userDatas.Count;
            return Ok(new UserDataLookupResponse
            {
                UserDatas = userDatas,
                Message = $"Successfully returned {count} user data{(count > 1 ? "s" : string.Empty)}!"
            });
        }

        private ObjectResult ErrorResponse(Exception ex, string safeErrorMessage)
        {
            _logger.LogError(ex, safeErrorMessage);

            return StatusCode(StatusCodes.Status500InternalServerError, new BaseResponse
            {
                Message = safeErrorMessage
            });
        }

        // GET: api/UserData
        [HttpGet]
        public async Task<IActionResult> GetAllUserData()
        {
            try
            {
                var UserDatas = await _repository.GetAllUserDataAsync().ConfigureAwait(false);
                return NormalResponse(UserDatas.ToList());
            }
            catch (Exception ex)
            {
                const string SAFE_ERROR_MESSAGE = "Error while processing request to retrieve all user datas !";
                return ErrorResponse(ex, SAFE_ERROR_MESSAGE);
            }
        }

        // GET: api/UserData/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserDataById(string id)
        {
            try
            {
                var userData = await _repository.GetUserDataByIdAsync(id).ConfigureAwait(false);
                return Ok(userData);
            }
            catch (Exception ex)
            {
                const string SAFE_ERROR_MESSAGE = "Error while processing request to find user data by ID!";
                return ErrorResponse(ex, SAFE_ERROR_MESSAGE);
            }
        }

        // POST: api/UserData
        [HttpPost]
        public async Task<IActionResult> CreateUserData([FromBody] UserData userData)
        {
            try
            {
                await _repository.CreateUserDataAsync(userData);
                return StatusCode(StatusCodes.Status201Created, new UserDataResponse
                {
                    Id = userData.Id,
                    Message = "Add user data request completed successfully!"
                });
            }
            catch (InvalidOperationException ex)
            {
                _logger.Log(LogLevel.Warning, ex, "Client made a bad request!");
                return BadRequest(new BaseResponse
                {
                    Message = ex.Message
                });
            }
            catch (Exception ex)
            {
                const string SAFE_ERROR_MESSAGE = "Error while processing request to add user data to a post!";
                _logger.Log(LogLevel.Error, ex, SAFE_ERROR_MESSAGE);

                return StatusCode(StatusCodes.Status500InternalServerError, new UserDataResponse
                {
                    Id = userData.Id,
                    Message = SAFE_ERROR_MESSAGE
                });
            }
        }

        // PUT: api/UserData/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUserData(string id, [FromBody] UserData userData)
        {
            if (userData == null || id != userData.Id)
            {
                _logger.LogWarning("Invalid request data: {Id}", id);
                return BadRequest(new BaseResponse
                {
                    Message = "Invalid request data"
                });
            }

            try
            {
                var result = await _repository.UpdateUserDataAsync(userData).ConfigureAwait(false);

                if (result)
                {
                    return Ok(new BaseResponse
                    {
                        Message = "Edit user data request completed successfully!"
                    });
                }

                return NotFound(new BaseResponse
                {
                    Message = "User data not found!"
                });
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Client made a bad request: {Id}", id);
                return BadRequest(new BaseResponse
                {
                    Message = ex.Message
                });
            }
            catch (Exception ex)
            {
                const string SAFE_ERROR_MESSAGE = "Error while processing request to edit the user data!";
                _logger.LogError(ex, SAFE_ERROR_MESSAGE);

                return StatusCode(StatusCodes.Status500InternalServerError, new BaseResponse
                {
                    Message = SAFE_ERROR_MESSAGE
                });
            }
        }

        // DELETE: api/UserData/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUserData(string id)
        {
            try
            {
                var result = await _repository.DeleteUserDataByIdAsync(id).ConfigureAwait(false);

                if (result)
                {
                    return Ok(new BaseResponse
                    {
                        Message = "Delete user data completed successfully !"
                    });
                }

                return NotFound(new BaseResponse
                {
                    Message = "User data not found!"
                });
            }
            catch (InvalidOperationException ex)
            {
                _logger.Log(LogLevel.Warning, ex, "Client made a bad request!");
                return BadRequest(new BaseResponse
                {
                    Message = ex.Message
                });
            }
            catch (Exception ex)
            {
                const string SAFE_ERROR_MESSAGE = "Error while processing request to delete user data !";
                _logger.Log(LogLevel.Error, ex, SAFE_ERROR_MESSAGE);

                return StatusCode(StatusCodes.Status500InternalServerError, new BaseResponse
                {
                    Message = SAFE_ERROR_MESSAGE
                });
            }
        }
    }
}
