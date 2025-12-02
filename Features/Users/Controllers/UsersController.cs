using System.Reflection.Metadata.Ecma335;
using JewelleryAPI.Common.API_Response;
using JewelleryAPI.Common.Enums;
using JewelleryAPI.Features.Users.Interfaces;
using JewelleryAPI.Features.Users.RequestDTOs;
using Microsoft.AspNetCore.Mvc;

namespace JewelleryAPI.Features.Users.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UsersController:ControllerBase
{
    private readonly IUserServices _userServices;

    public UsersController(IUserServices userServices)
    {
        _userServices = userServices?? throw new ArgumentNullException(nameof(userServices));
    }
[HttpPost("signup")]
    public async Task<IActionResult> SignUp(SignupRequest user)
    {
        if (user == null || string.IsNullOrWhiteSpace(user.FullName) || string.IsNullOrWhiteSpace(user.Password))
        {
            var badRespnse=new ApiResponse<object>((int)CustomErrorCodes.InvalidRequest,"Password or username or phone number is required/not valid");
            return Ok(badRespnse);
        }

        var userExist = await _userServices.CheckUserExists(user.PhoneNumber);
        if (userExist)
        {
            var badResponse=new ApiResponse<object>((int)CustomErrorCodes.UserAlreadyExists, "PhoneNumber is already Exists");
            return Ok(badResponse);
        }
        
        var response=await _userServices.CreateUser(user);

        if (response == false)
        {
            var failedResponse= new ApiResponse<object>((int)CustomErrorCodes.NoData, "Failed to signup user.");
            return Ok(failedResponse);
        }

        return Ok(new ApiResponse<object>(new { isCreated = response }, "User successfully Created"));
    }
}