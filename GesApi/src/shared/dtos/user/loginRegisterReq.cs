using gesApi.src.shared.data.modelsEFCore;

namespace gesApi.src.shared.dtos.user {
    public class LoginRegisterReq {
        public string Name { get; set; }
        public string Cpf { get; set; }
        public string Phone { get; set; }
        public string Password { get; set; }
        public ProfileTypeEnum ProfileTypeId { get; set; }
    }
}

