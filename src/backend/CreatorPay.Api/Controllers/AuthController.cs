using CreatorPay.Application.DTOs;
using CreatorPay.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace CreatorPay.Api.Controllers;

[Route("api/auth")]
public class AuthController : BaseController
{
    private readonly IAuthService _auth;
    private readonly ISocialAuthService _social;
    private readonly IEmailService _email;

    public AuthController(IAuthService auth, ISocialAuthService social, IEmailService email)
    {
        _auth = auth;
        _social = social;
        _email = email;
    }

    /// <summary>Whether transactional email is configured, so the UI never claims a mail was sent when it wasn't.</summary>
    [HttpGet("email-status")]
    [AllowAnonymous]
    public IActionResult GetEmailStatus()
        => Ok(Application.Common.ApiResponse<object>.Ok(new { enabled = _email.IsConfigured }));

    [HttpPost("register")]
    [AllowAnonymous]
    [EnableRateLimiting("auth")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        => ToActionResult(await _auth.RegisterAsync(request));

    [HttpPost("login")]
    [AllowAnonymous]
    [EnableRateLimiting("auth")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
        => ToActionResult(await _auth.LoginAsync(request));

    [HttpGet("social/providers")]
    [AllowAnonymous]
    public IActionResult GetSocialProviders()
        => Ok(Application.Common.ApiResponse<SocialProvidersDto>.Ok(_social.GetProviders()));

    [HttpPost("social")]
    [AllowAnonymous]
    [EnableRateLimiting("auth")]
    public async Task<IActionResult> SocialLogin([FromBody] SocialLoginRequest request)
        => ToActionResult(await _social.LoginAsync(request));

    [HttpGet("tiktok/start")]
    [AllowAnonymous]
    [EnableRateLimiting("auth")]
    public IActionResult TikTokStart()
        => ToActionResult(_social.StartTikTokSignin());

    [HttpPost("tiktok/exchange")]
    [AllowAnonymous]
    [EnableRateLimiting("auth")]
    public async Task<IActionResult> TikTokExchange([FromBody] TikTokExchangeRequest request)
        => ToActionResult(await _social.TikTokSigninExchangeAsync(request));

    [HttpPost("social/register")]
    [AllowAnonymous]
    [EnableRateLimiting("auth")]
    public async Task<IActionResult> SocialRegister([FromBody] SocialRegisterRequest request)
        => ToActionResult(await _social.RegisterAsync(request));

    [HttpPost("refresh")]
    [AllowAnonymous]
    [EnableRateLimiting("auth")]
    public async Task<IActionResult> Refresh([FromBody] RefreshTokenRequest request)
        => ToActionResult(await _auth.RefreshTokenAsync(request));

    [HttpPost("logout")]
    [Authorize]
    public async Task<IActionResult> Logout()
        => ToActionResult(await _auth.LogoutAsync(GetUserId()));

    [HttpGet("profile")]
    [Authorize]
    public async Task<IActionResult> GetProfile()
        => ToActionResult(await _auth.GetProfileAsync(GetUserId()));

    [HttpPost("change-password")]
    [Authorize]
    [EnableRateLimiting("auth")]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest request)
        => ToActionResult(await _auth.ChangePasswordAsync(GetUserId(), request));

    [HttpPost("forgot-password")]
    [EnableRateLimiting("auth")]
    public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequest request)
        => ToActionResult(await _auth.RequestPasswordResetAsync(request.Email));

    [HttpPost("reset-password")]
    [EnableRateLimiting("auth")]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequest request)
        => ToActionResult(await _auth.ResetPasswordAsync(request));

    [HttpPost("verify-email")]
    [EnableRateLimiting("auth")]
    public async Task<IActionResult> VerifyEmail([FromBody] VerifyEmailRequest request)
        => ToActionResult(await _auth.VerifyEmailAsync(request));

    [HttpPost("change-email")]
    [Authorize]
    [EnableRateLimiting("auth")]
    public async Task<IActionResult> ChangeEmail([FromBody] ChangeEmailRequest request)
        => ToActionResult(await _auth.ChangeEmailAsync(GetUserId(), request));

    [HttpPost("check-email")]
    [EnableRateLimiting("auth")]
    public async Task<IActionResult> CheckEmail([FromBody] CheckEmailRequest request)
        => ToActionResult(await _auth.IsEmailAvailableAsync(request.Email));

    [HttpPost("check-tiktok")]
    [EnableRateLimiting("auth")]
    public async Task<IActionResult> CheckTikTok([FromBody] CheckTikTokRequest request)
        => ToActionResult(await _auth.IsTikTokUsernameAvailableAsync(request.Username));

    [HttpPost("resend-verification")]
    [EnableRateLimiting("auth")]
    public async Task<IActionResult> ResendVerification([FromBody] ResendVerificationRequest request)
        => ToActionResult(await _auth.ResendVerificationEmailAsync(request.Email));
}
