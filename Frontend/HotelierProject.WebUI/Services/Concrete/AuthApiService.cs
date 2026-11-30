using System.Net;
using System.Text.Json;
using HotelierProject.WebUI.Models;
using HotelierProject.WebUI.Models.Auth;
using HotelierProject.WebUI.Services.Abstract;
using Microsoft.AspNetCore.Mvc;

namespace HotelierProject.WebUI.Services.Concrete;

public class AuthApiService(HttpClient httpClient) : IAuthApiService
{
    public async Task<ApiResult> RegisterAsync(RegisterViewModel model)
    {
        var response = await httpClient.PostAsJsonAsync("auth/register", model);
        if (response.IsSuccessStatusCode)
        {
            return ApiResult.Success();
        }
        if (response.StatusCode == HttpStatusCode.BadRequest)
        {
            var problemDetails = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
            return ApiResult.Fail(problemDetails?.Errors);
        }
        return ApiResult.Fail(null, "Kayıt işlemi sırasında bir hata oluştu.");
    }

    public async Task<(ApiResult Result, string? Token)> LoginAsync(LoginViewModel model)
    {
        var response = await httpClient.PostAsJsonAsync("auth/login", model);
        if (response.IsSuccessStatusCode)
        {
            var result = await response.Content.ReadFromJsonAsync<JsonElement>();
            var token = result.GetProperty("token").GetString();
            return (ApiResult.Success(), token);
        }
        if (response.StatusCode == HttpStatusCode.BadRequest)
        {
            var problemDetails = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
            if (problemDetails?.Errors != null && problemDetails.Errors.Count > 0)
            {
                return (ApiResult.Fail(problemDetails.Errors), null);
            }
            
            var errorJson = await response.Content.ReadFromJsonAsync<JsonElement>();
            var msg = errorJson.TryGetProperty("message", out var p) ? p.GetString() : "Giriş başarısız.";
            return (ApiResult.Fail(null, msg), null);
        }
        return (ApiResult.Fail(null, "Giriş yapılırken bir sunucu hatası oluştu."), null);
    }
}