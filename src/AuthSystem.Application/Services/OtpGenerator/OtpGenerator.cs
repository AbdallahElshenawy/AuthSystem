namespace AuthSystem.Application.Services.OtpGenerator
{
    public class OtpGenerator : IOtpGenerator
    {
        private static readonly Random Random = new();

        public string GenerateOtp(int length = 6)
        {
            const string chars = "0123456789";
            var otp = new char[length];

            for (int i = 0; i < length; i++)
            {
                otp[i] = chars[Random.Next(chars.Length)];
            }

            return new string(otp);
        }
    }
}