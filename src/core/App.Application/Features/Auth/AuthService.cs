using App.Application.Contracts.Auth;
using App.Application.Contracts.Persistence;
using App.Domain.Entities;
using App.Domain.Options;
using Microsoft.Extensions.Options;

namespace App.Application.Features.Auth
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IRefreshTokenRepository _refreshTokenRepository;
        private readonly IRoleRepository _roleRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IJwtTokenService _jwtTokenService;
        private readonly JwtOptions _jwtOptions;

        public AuthService(
            IUserRepository userRepository,
            IRefreshTokenRepository refreshTokenRepository,
            IRoleRepository roleRepository,
            IUnitOfWork unitOfWork,
            IJwtTokenService jwtTokenService,
            IOptions<JwtOptions> jwtOptions)
        {
            _userRepository = userRepository;
            _refreshTokenRepository = refreshTokenRepository;
            _roleRepository = roleRepository;
            _unitOfWork = unitOfWork;
            _jwtTokenService = jwtTokenService;
            _jwtOptions = jwtOptions.Value;
        }

        public async Task<ServiceResult<AuthResponseDto>> LoginAsync(LoginRequestDto request)
        {
            // Find user by username or email
            var user = await _userRepository.GetByUsernameAsync(request.UsernameOrEmail) 
                       ?? await _userRepository.GetByEmailAsync(request.UsernameOrEmail);

            if (user == null)
            {
                return ServiceResult<AuthResponseDto>.Fail("Kullanıcı adı veya şifre hatalı", System.Net.HttpStatusCode.Unauthorized);
            }

            // Verify password
            if (!BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            {
                return ServiceResult<AuthResponseDto>.Fail("Kullanıcı adı veya şifre hatalı", System.Net.HttpStatusCode.Unauthorized);
            }

            // Check if user is active
            if (!user.IsActive)
            {
                return ServiceResult<AuthResponseDto>.Fail("Kullanıcı hesabı aktif değil", System.Net.HttpStatusCode.Forbidden);
            }

            // Get user permissions
            var permissions = await _userRepository.GetUserPermissionsAsync(user.Id);

            // Generate tokens
            var accessToken = _jwtTokenService.GenerateAccessToken(user, permissions);
            var refreshToken = _jwtTokenService.GenerateRefreshToken();

            // Save refresh token
            var refreshTokenEntity = new RefreshToken
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                Token = refreshToken,
                CreatedAt = DateTime.UtcNow,
                ExpiresAt = DateTime.UtcNow.AddDays(_jwtOptions.RefreshTokenExpirationDays)
            };

            await _refreshTokenRepository.AddAsync(refreshTokenEntity);
            await _unitOfWork.SaveChangesAsync();

            return ServiceResult<AuthResponseDto>.Success(new AuthResponseDto
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                ExpiresIn = _jwtOptions.AccessTokenExpirationMinutes * 60
            });
        }

        public async Task<ServiceResult<AuthResponseDto>> RegisterAsync(RegisterRequestDto request)
        {
            // Check if username exists
            if (await _userRepository.IsUsernameExistsAsync(request.Username))
            {
                return ServiceResult<AuthResponseDto>.Fail("Bu kullanıcı adı zaten kullanılıyor", System.Net.HttpStatusCode.BadRequest);
            }

            // Check if email exists
            if (await _userRepository.IsEmailExistsAsync(request.Email))
            {
                return ServiceResult<AuthResponseDto>.Fail("Bu email adresi zaten kullanılıyor", System.Net.HttpStatusCode.BadRequest);
            }

            // Hash password
            var passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);

            // Create user
            var user = new User
            {
                Id = Guid.NewGuid(),
                Username = request.Username,
                Email = request.Email,
                PasswordHash = passwordHash,
                FirstName = request.FirstName,
                LastName = request.LastName,
                IsActive = true,
                IsEmailConfirmed = false
            };

            await _userRepository.AddAsync(user);

            // Assign default "User" role
            var userRole = await _roleRepository.GetByNameAsync("User");
            if (userRole != null)
            {
                user.UserRoles.Add(new UserRole
                {
                    UserId = user.Id,
                    RoleId = userRole.Id
                });
            }

            await _unitOfWork.SaveChangesAsync();

            // Get user permissions
            var permissions = await _userRepository.GetUserPermissionsAsync(user.Id);

            // Generate tokens
            var accessToken = _jwtTokenService.GenerateAccessToken(user, permissions);
            var refreshToken = _jwtTokenService.GenerateRefreshToken();

            // Save refresh token
            var refreshTokenEntity = new RefreshToken
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                Token = refreshToken,
                CreatedAt = DateTime.UtcNow,
                ExpiresAt = DateTime.UtcNow.AddDays(_jwtOptions.RefreshTokenExpirationDays)
            };

            await _refreshTokenRepository.AddAsync(refreshTokenEntity);
            await _unitOfWork.SaveChangesAsync();

            return ServiceResult<AuthResponseDto>.Success(new AuthResponseDto
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                ExpiresIn = _jwtOptions.AccessTokenExpirationMinutes * 60
            });
        }

        public async Task<ServiceResult<AuthResponseDto>> RefreshTokenAsync(RefreshTokenRequestDto request)
        {
            var refreshToken = await _refreshTokenRepository.GetByTokenAsync(request.RefreshToken);

            if (refreshToken == null)
            {
                return ServiceResult<AuthResponseDto>.Fail("Geçersiz refresh token", System.Net.HttpStatusCode.Unauthorized);
            }

            if (!refreshToken.IsActive)
            {
                return ServiceResult<AuthResponseDto>.Fail("Refresh token süresi dolmuş veya iptal edilmiş", System.Net.HttpStatusCode.Unauthorized);
            }

            var user = await _userRepository.GetUserWithRolesAsync(refreshToken.UserId);
            if (user == null || !user.IsActive)
            {
                return ServiceResult<AuthResponseDto>.Fail("Kullanıcı bulunamadı veya aktif değil", System.Net.HttpStatusCode.Unauthorized);
            }

            // Get user permissions
            var permissions = await _userRepository.GetUserPermissionsAsync(user.Id);

            // Generate new tokens
            var newAccessToken = _jwtTokenService.GenerateAccessToken(user, permissions);
            var newRefreshToken = _jwtTokenService.GenerateRefreshToken();

            // Revoke old refresh token
            refreshToken.RevokedAt = DateTime.UtcNow;
            _refreshTokenRepository.Update(refreshToken);

            // Save new refresh token
            var newRefreshTokenEntity = new RefreshToken
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                Token = newRefreshToken,
                CreatedAt = DateTime.UtcNow,
                ExpiresAt = DateTime.UtcNow.AddDays(_jwtOptions.RefreshTokenExpirationDays)
            };

            await _refreshTokenRepository.AddAsync(newRefreshTokenEntity);
            await _unitOfWork.SaveChangesAsync();

            return ServiceResult<AuthResponseDto>.Success(new AuthResponseDto
            {
                AccessToken = newAccessToken,
                RefreshToken = newRefreshToken,
                ExpiresIn = _jwtOptions.AccessTokenExpirationMinutes * 60
            });
        }

        public async Task<ServiceResult> RevokeTokenAsync(string token)
        {
            var refreshToken = await _refreshTokenRepository.GetByTokenAsync(token);

            if (refreshToken == null)
            {
                return ServiceResult.Fail("Token bulunamadı", System.Net.HttpStatusCode.NotFound);
            }

            if (refreshToken.IsRevoked)
            {
                return ServiceResult.Fail("Token zaten iptal edilmiş", System.Net.HttpStatusCode.BadRequest);
            }

            refreshToken.RevokedAt = DateTime.UtcNow;
            _refreshTokenRepository.Update(refreshToken);
            await _unitOfWork.SaveChangesAsync();

            return ServiceResult.Success();
        }

        public async Task<ServiceResult> ChangePasswordAsync(Guid userId, ChangePasswordRequestDto request)
        {
            var user = await _userRepository.GetByIdAsync(userId);

            if (user == null)
            {
                return ServiceResult.Fail("Kullanıcı bulunamadı", System.Net.HttpStatusCode.NotFound);
            }

            // Verify old password
            if (!BCrypt.Net.BCrypt.Verify(request.OldPassword, user.PasswordHash))
            {
                return ServiceResult.Fail("Mevcut şifre hatalı", System.Net.HttpStatusCode.BadRequest);
            }

            // Update password
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);
            _userRepository.Update(user);

            // Revoke all refresh tokens
            await _refreshTokenRepository.RevokeAllUserTokensAsync(userId);

            await _unitOfWork.SaveChangesAsync();

            return ServiceResult.Success();
        }
    }
}
