using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using SchoolManagement.Application.Auth;
using SchoolManagement.Application.Auth.DTOs;
using SchoolManagement.Application.Common.Interfaces;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace SchoolManagement.Infrastructure.Identity;

public class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IConfiguration _configuration;
    private readonly IEmailService _emailService;

    public AuthService(
        UserManager<ApplicationUser> userManager,
        IConfiguration configuration,
        IEmailService emailService)
    {
        _userManager = userManager;
        _configuration = configuration;
        _emailService = emailService;
    }

    // =========================================================
    // REGISTER
    // =========================================================

    public async Task<AuthResponse> RegisterAsync(
        RegisterRequest request)
    {
        var existingUser =
            await _userManager.FindByEmailAsync(request.Email);

        if (existingUser is not null)
        {
            throw new InvalidOperationException(
                "A user with this email already exists.");
        }

        var user = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            UserName = request.Email,
            Email = request.Email,
            FirstName = request.FirstName,
            LastName = request.LastName,
            IsActive = true
        };

        var result =
            await _userManager.CreateAsync(
                user,
                request.Password);

        if (!result.Succeeded)
        {
            var errors = string.Join(
                ", ",
                result.Errors.Select(
                    e => e.Description));

            throw new InvalidOperationException(errors);
        }

        // Public registration creates a Student account.
        await _userManager.AddToRoleAsync(
            user,
            ApplicationRoles.Student);

        var token =
            await GenerateTokenAsync(user);

        return new AuthResponse
        {
            UserId = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email!,
            Role = ApplicationRoles.Student,
            Token = token
        };
    }


    // =========================================================
    // LOGIN
    // =========================================================

    public async Task<AuthResponse> LoginAsync(
        LoginRequest request)
    {
        var user =
            await _userManager.FindByEmailAsync(
                request.Email);

        if (user is null)
        {
            throw new UnauthorizedAccessException(
                "Invalid email or password.");
        }

        if (!user.IsActive)
        {
            throw new UnauthorizedAccessException(
                "This account is inactive.");
        }

        var passwordValid =
            await _userManager.CheckPasswordAsync(
                user,
                request.Password);

        if (!passwordValid)
        {
            throw new UnauthorizedAccessException(
                "Invalid email or password.");
        }

        var roles =
            await _userManager.GetRolesAsync(user);

        var role =
            roles.FirstOrDefault()
            ?? string.Empty;

        var token =
            await GenerateTokenAsync(user);

        return new AuthResponse
        {
            UserId = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email!,
            Role = role,
            Token = token
        };
    }


    // =========================================================
    // GENERATE JWT
    // =========================================================

    private async Task<string> GenerateTokenAsync(
        ApplicationUser user)
    {
        var roles =
            await _userManager.GetRolesAsync(user);

        var claims = new List<Claim>
        {
            new(
                JwtRegisteredClaimNames.Sub,
                user.Id.ToString()),

            new(
                JwtRegisteredClaimNames.Email,
                user.Email!),

            new(
                ClaimTypes.NameIdentifier,
                user.Id.ToString()),

            new(
                ClaimTypes.Name,
                user.UserName!)
        };

        // Add user roles to JWT claims.
        claims.AddRange(
            roles.Select(role =>
                new Claim(
                    ClaimTypes.Role,
                    role)));
        
        var key =
            _configuration["Jwt:Key"]
            ?? throw new InvalidOperationException(
                "JWT Key is not configured.");

        var issuer =
            _configuration["Jwt:Issuer"]
            ?? throw new InvalidOperationException(
                "JWT Issuer is not configured.");

        var audience =
            _configuration["Jwt:Audience"]
            ?? throw new InvalidOperationException(
                "JWT Audience is not configured.");

        var expirationMinutes =
            _configuration.GetValue<int>(
                "Jwt:ExpirationMinutes");

        if (expirationMinutes <= 0)
        {
            expirationMinutes = 120;
        }

        var securityKey =
            new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(key));

        var credentials =
            new SigningCredentials(
                securityKey,
                SecurityAlgorithms.HmacSha256);

        var token =
            new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(
                    expirationMinutes),
                signingCredentials: credentials);

        return new JwtSecurityTokenHandler()
            .WriteToken(token);
    }


    // =========================================================
    // FORGOT PASSWORD
    // =========================================================

    public async Task ForgotPasswordAsync(
        ForgotPasswordRequest request)
    {
        var user =
            await _userManager.FindByEmailAsync(
                request.Email);

        if (user is null)
        {
            throw new InvalidOperationException(
                "User with this email was not found.");
        }

        if (!user.IsActive)
        {
            throw new InvalidOperationException(
                "This account is inactive.");
        }

        // Generate ASP.NET Identity password reset token.
        var token =
            await _userManager.GeneratePasswordResetTokenAsync(
                user);

        // Encode token so it can safely travel through the URL.
        var encodedToken =
            Uri.EscapeDataString(token);

        var encodedEmail =
            Uri.EscapeDataString(user.Email!);

        // Frontend reset-password page.
        var frontendUrl =
            _configuration["Frontend:Url"]
            ?? "http://localhost:4200";

        var resetUrl =
            $"{frontendUrl}/reset-password" +
            $"?email={encodedEmail}" +
            $"&token={encodedToken}";

        var htmlBody = $"""
            <!DOCTYPE html>
            <html>
            <head>
                <meta charset="UTF-8">
                <title>Password Reset</title>
            </head>

            <body style="
                margin:0;
                padding:0;
                background:#f4f6f8;
                font-family:Arial,Helvetica,sans-serif;
            ">

                <div style="
                    max-width:600px;
                    margin:40px auto;
                    background:#ffffff;
                    border-radius:12px;
                    overflow:hidden;
                    box-shadow:0 4px 20px rgba(0,0,0,0.08);
                ">

                    <div style="
                        padding:30px;
                        background:#1f2937;
                        color:white;
                        text-align:center;
                    ">

                        <h1 style="margin:0;">
                            XYZ School
                        </h1>

                        <p style="
                            margin:8px 0 0;
                            color:#d1d5db;
                        ">
                            School Management System
                        </p>

                    </div>

                    <div style="padding:40px;">

                        <h2 style="
                            margin-top:0;
                            color:#111827;
                        ">
                            Reset your password
                        </h2>

                        <p style="
                            color:#4b5563;
                            line-height:1.6;
                        ">
                            Hello {user.FirstName},
                        </p>

                        <p style="
                            color:#4b5563;
                            line-height:1.6;
                        ">
                            We received a request to reset the password
                            for your school management account.
                        </p>

                        <div style="
                            text-align:center;
                            margin:30px 0;
                        ">

                            <a href="{resetUrl}"
                               style="
                               display:inline-block;
                               padding:14px 28px;
                               background:#2563eb;
                               color:white;
                               text-decoration:none;
                               border-radius:8px;
                               font-weight:bold;
                            ">
                                Reset Password
                            </a>

                        </div>

                        <p style="
                            color:#6b7280;
                            font-size:14px;
                            line-height:1.6;
                        ">
                            If you did not request a password reset,
                            you can safely ignore this email.
                        </p>

                        <p style="
                            color:#6b7280;
                            font-size:14px;
                            line-height:1.6;
                        ">
                            For security reasons, this link should
                            only be used by you.
                        </p>

                    </div>

                    <div style="
                        padding:20px 40px;
                        background:#f9fafb;
                        text-align:center;
                        color:#9ca3af;
                        font-size:12px;
                    ">
                        © 2026 XYZ School.
                        All rights reserved.
                    </div>

                </div>

            </body>
            </html>
            """;

        await _emailService.SendEmailAsync(
            user.Email!,
            "Reset Your XYZ School Password",
            htmlBody);
    }


    // =========================================================
    // RESET PASSWORD
    // =========================================================

    public async Task ResetPasswordAsync(
        ResetPasswordRequest request)
    {
        if (request.NewPassword !=
            request.ConfirmPassword)
        {
            throw new InvalidOperationException(
                "Passwords do not match.");
        }

        var user =
            await _userManager.FindByEmailAsync(
                request.Email);

        if (user is null)
        {
            throw new InvalidOperationException(
                "User with this email was not found.");
        }

        if (!user.IsActive)
        {
            throw new InvalidOperationException(
                "This account is inactive.");
        }

        // IMPORTANT:
        // Do NOT manually Base64 decode the Identity token.
        //
        // ASP.NET Identity generated the token and
        // UserManager.ResetPasswordAsync expects the
        // original token.

        var result =
            await _userManager.ResetPasswordAsync(
                user,
                request.Token,
                request.NewPassword);

        if (!result.Succeeded)
        {
            var errors =
                string.Join(
                    ", ",
                    result.Errors.Select(
                        e => e.Description));

            throw new InvalidOperationException(
                errors);
        }
    }
}