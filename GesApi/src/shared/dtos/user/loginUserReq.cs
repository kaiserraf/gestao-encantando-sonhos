namespace gesApi.src.shared.dtos.user {
    public class LoginUserReq {
        public string Cpf { get; set; }
        public string Password { get; set; }

        public LoginUserReq() { }

        public LoginUserReq(string cpf, string password) {
            Cpf = cpf;
            Password = password;
        }
    }
}