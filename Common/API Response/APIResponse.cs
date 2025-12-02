using JewelleryAPI.Common.Enums;
using Microsoft.AspNetCore.Mvc;

namespace JewelleryAPI.Common.API_Response;

public class ApiResponse<T>
{
    public int Code { get; set; }
    public string? Message { get; set; }
    public object? Data { get; set; }

    public ApiResponse()
    {
    }

    public ApiResponse(int code, string? message)
    {
        Code = code;
        Message = message;
    }

    public ApiResponse(object? data, string? message)
    {
        Data = data;
        Message = message;
    }
    
}


