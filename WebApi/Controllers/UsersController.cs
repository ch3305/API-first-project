using AutoMapper;
using DTO_s;
using Entities;
using Microsoft.AspNetCore.Mvc;
using Services;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IPasswordService _passwordService;
        private readonly IMapper _mapper;

        public UsersController(IUserService userService, IPasswordService passwordService, IMapper mapper)
        {
            _userService = userService;
            _passwordService = passwordService;
            _mapper = mapper;
        }

        [HttpGet("{id}")]
        public ActionResult<UserDTOResponse> GetUserById(int id)
        {
            var user = _userService.GetUserById(id);
            if (user == null)
                return NotFound();
            return Ok(user);
        }

        [HttpPost]
        public async Task<ActionResult<UserDTOResponse>> Post([FromBody] UserDTORequest request)
        {
            //if (string.IsNullOrWhiteSpace(request.Password) ||
            //    !_passwordService.IsPasswordStrong(request.Password))
            //{
            //    return BadRequest(new { message = "הסיסמה חלשה מדי. יש לבחור סיסמה חזקה יותר." });
            //}

            var user = _mapper.Map<User>(request);
            user.Id = 0;

            var created = await _userService.AddUser(user);
            return CreatedAtAction(nameof(GetUserById), new { id = created.Id }, created);
        }

        [HttpPost("Login")]
        public ActionResult<UserDTOResponse> Login([FromBody] LoginUser loginUser)
        {
            var user = _userService.Login(loginUser);
            if (user == null)
                return Unauthorized();
            return Ok(user);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] UserDTORequest request)
        {
            var user = _mapper.Map<User>(request);
            user.Id = id;

            var updated = await _userService.Update(user);
            if (!updated)
                return NotFound();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _userService.DeleteUser(id);
            return NoContent();
        }
    }
}