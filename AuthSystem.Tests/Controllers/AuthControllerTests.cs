using AuthSystem.Api.Controllers;
using AuthSystem.Application.DTOs.Auth;
using AuthSystem.Application.Services.Auth;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace AuthSystem.Tests.Controllers
{
    public class AuthControllerTests
    {
        private readonly Mock<IAuthService> _mockAuthService;
        private readonly Mock<ILogger<AuthController>> _mockLogger;
        private readonly AuthController _controller;

        public AuthControllerTests()
        {
            _mockAuthService = new Mock<IAuthService>();
            _mockLogger = new Mock<ILogger<AuthController>>();
            _controller = new AuthController(_mockAuthService.Object, _mockLogger.Object);
        }

        #region Register Tests

        /// <summary>
        /// Tests successful registration returns an HTTP 200 OK result with the response object.
        /// </summary>
        [Fact]
        public async Task Register_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var request = new RegisterRequest(
                "John", 
                "Doe",  
                "test@example.com", 
                "SecurePass123!"    
            );

            var response = new AuthResponse
            (
                Guid.NewGuid(),
                request.Email,
                request.FirstName,
                request.LastName,
                "", 
                "", 
                "" 
            );

            _mockAuthService
                .Setup(s => s.RegisterAsync(It.IsAny<RegisterRequest>()))
                .ReturnsAsync(response);

            // Act
            var result = await _controller.Register(request);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.NotNull(okResult.Value);
            _mockAuthService.Verify(s => s.RegisterAsync(request), Times.Once);
        }

        /// <summary>
        /// Tests registration with a duplicate email, expecting an HTTP 400 Bad Request.
        /// </summary>
        [Fact]
        public async Task Register_WithDuplicateEmail_ReturnsBadRequest()
        {
            // Arrange
            var request = new RegisterRequest(
                "John",
                "Doe",
                "existing@example.com",
                "SecurePass123!"
            );

            // Setup the service to throw an ApplicationException (simulating a business rule violation)
            _mockAuthService
                .Setup(s => s.RegisterAsync(It.IsAny<RegisterRequest>()))
                .ThrowsAsync(new ApplicationException("Email already exists"));

            // Act
            var result = await _controller.Register(request);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.NotNull(badRequestResult.Value);
        }

        /// <summary>
        /// Tests for an unexpected exception during registration, expecting an HTTP 500 Internal Server Error.
        /// </summary>
        [Fact]
        public async Task Register_WithUnexpectedException_ReturnsInternalServerError()
        {
            // Arrange
            var request = new RegisterRequest(
                "John",
                "Doe",
                "test@example.com",
                "SecurePass123!"
            );

            // Setup the service to throw a generic Exception
            _mockAuthService
                .Setup(s => s.RegisterAsync(It.IsAny<RegisterRequest>()))
                .ThrowsAsync(new Exception("Unexpected error"));

            // Act
            var result = await _controller.Register(request);

            // Assert
            var statusCodeResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusCodeResult.StatusCode);
        }

        #endregion

        #region Login Tests

        /// <summary>
        /// Tests successful standard login returns an HTTP 200 OK result with tokens.
        /// </summary>
        [Fact]
        public async Task Login_WithValidCredentials_ReturnsOkWithToken()
        {
            // Arrange
            var request = new LoginRequest("test@example.com", "SecurePass123!");


            // In Login_WithValidCredentials_ReturnsOkWithToken
            var response = new AuthResponse
            (
                Guid.NewGuid(),
                "John", 
                "Doe",  
                "test@example.com",
                "", 
                "jwt-token", 
                "refresh-token" 
            );

            _mockAuthService
                .Setup(s => s.LoginAsync(It.IsAny<LoginRequest>()))
                .ReturnsAsync(response);

            // Act
            var result = await _controller.Login(request);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = okResult.Value as AuthResponse;
            Assert.NotNull(returnValue);
            Assert.Equal("jwt-token", returnValue.AccessToken);
            Assert.Equal("refresh-token", returnValue.RefreshToken);
        }

        /// <summary>
        /// Tests login with invalid credentials, expecting an HTTP 401 Unauthorized.
        /// </summary>
        [Fact]
        public async Task Login_WithInvalidCredentials_ReturnsUnauthorized()
        {
            // Arrange
            var request = new LoginRequest("test@example.com", "WrongPassword");

            // Setup the service to throw an ApplicationException (simulating a validation/auth failure)
            _mockAuthService
                .Setup(s => s.LoginAsync(It.IsAny<LoginRequest>()))
                .ThrowsAsync(new ApplicationException("Invalid credentials"));

            // Act
            var result = await _controller.Login(request);

            // Assert
            var unauthorizedResult = Assert.IsType<UnauthorizedObjectResult>(result);
            Assert.NotNull(unauthorizedResult.Value);
        }

        #endregion

        #region OTP Tests

        /// <summary>
        /// Tests a successful request for an OTP email returns an HTTP 200 OK.
        /// </summary>
        [Fact]
        public async Task RequestOtp_WithValidEmail_ReturnsOk()
        {
            // Arrange
            var request = new RequestOtpRequest("test@example.com");

            _mockAuthService
                .Setup(s => s.RequestOtpAsync(It.IsAny<string>()))
                .Returns(Task.CompletedTask);

            // Act
            var result = await _controller.RequestOtp(request);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.NotNull(okResult.Value);
            _mockAuthService.Verify(s => s.RequestOtpAsync(request.Email), Times.Once);
        }

        /// <summary>
        /// Tests verification of a valid OTP returns an HTTP 200 OK with the tokens.
        /// </summary>
        [Fact]
        public async Task VerifyOtp_WithValidOtp_ReturnsOkWithToken()
        {
            // Arrange
            var request = new VerifyOtpRequest("test@example.com", "123456");

            var response = new AuthResponse
            (
                Guid.NewGuid(),
                "John",
                "Doe",
                "test@example.com",
                "",
                "jwt-token",
                "refresh-token"
            );

            _mockAuthService
                .Setup(s => s.VerifyOtpAsync(It.IsAny<string>(), It.IsAny<string>()))
                .ReturnsAsync(response);

            // Act
            var result = await _controller.VerifyOtp(request);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.NotNull(okResult.Value);
        }

        /// <summary>
        /// Tests verification with an invalid or expired OTP, expecting an HTTP 400 Bad Request.
        /// </summary>
        [Fact]
        public async Task VerifyOtp_WithInvalidOtp_ReturnsBadRequest()
        {
            // Arrange
            var request = new VerifyOtpRequest("test@example.com", "000000");

            // Setup the service to throw an ApplicationException (simulating OTP failure)
            _mockAuthService
                .Setup(s => s.VerifyOtpAsync(It.IsAny<string>(), It.IsAny<string>()))
                .ThrowsAsync(new ApplicationException("Invalid or expired OTP"));

            // Act
            var result = await _controller.VerifyOtp(request);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.NotNull(badRequestResult.Value);
        }

        #endregion

        #region Refresh Token Tests

        /// <summary>
        /// Tests a successful refresh token request returns new access and refresh tokens (HTTP 200 OK).
        /// </summary>
        [Fact]
        public async Task RefreshToken_WithValidToken_ReturnsNewTokens()
        {
            // Arrange
            var request = new RefreshTokenRequest("valid-refresh-token");
            var response = new AuthResponse
                      (
                          Guid.NewGuid(),
                          "John",
                          "Doe",
                          "test@example.com",
                          "",
                          "jwt-token",
                          "refresh-token"
                      );

            _mockAuthService
                .Setup(s => s.RefreshTokenAsync(It.IsAny<string>()))
                .ReturnsAsync(response);

            // Act
            var result = await _controller.RefreshToken(request);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.NotNull(okResult.Value);
        }

        /// <summary>
        /// Tests a refresh token request with an invalid token, expecting an HTTP 401 Unauthorized.
        /// </summary>
        [Fact]
        public async Task RefreshToken_WithInvalidToken_ReturnsUnauthorized()
        {
            // Arrange
            var request = new RefreshTokenRequest("invalid-token");

            // Setup the service to throw an ApplicationException (simulating invalid token)
            _mockAuthService
                .Setup(s => s.RefreshTokenAsync(It.IsAny<string>()))
                .ThrowsAsync(new ApplicationException("Invalid refresh token"));

            // Act
            var result = await _controller.RefreshToken(request);

            // Assert
            var unauthorizedResult = Assert.IsType<UnauthorizedObjectResult>(result);
            Assert.NotNull(unauthorizedResult.Value);
        }

        #endregion
    }
}