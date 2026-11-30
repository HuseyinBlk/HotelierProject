using HotelierProject.WebUI.Models;
using HotelierProject.WebUI.Models.Auth;

namespace HotelierProject.WebUI.Services.Abstract;

public interface IAuthApiService
{
    Task<ApiResult> RegisterAsync(RegisterViewModel model);
    Task<(ApiResult Result,string? Token)> LoginAsync(LoginViewModel model);
}