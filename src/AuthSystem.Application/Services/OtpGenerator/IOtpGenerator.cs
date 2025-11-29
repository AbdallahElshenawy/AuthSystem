namespace AuthSystem.Application.Services.OtpGenerator
{
    public interface IOtpGenerator
    {
        string GenerateOtp(int length = 6);
    }
}
