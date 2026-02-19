namespace TestTask.NonEditable
{
    public class LoginResponse
    {
        public const int Success = 1;
        public const int Failure = 0;

        public int ResponseCode;
        public int ClientId;

        public LoginResponse(int responseCode, int clientId)
        {
            ResponseCode = responseCode;
            ClientId = clientId;
        }

        // Allows ServerMock to return an int (Success/Failure) as this class
        public static implicit operator LoginResponse(int code)
        {
            return new LoginResponse(code, -1);
        }
    }
}