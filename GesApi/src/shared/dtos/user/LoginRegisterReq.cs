using GesApi.src.Data.ModelsEFCore;

namespace gesApi.src.DTOs {
    public class LoginRegisterReq {
        public string Name { get; set; }
        public string Cpf { get; set; }
        public string Phone { get; set; }
        public string Password { get; set; }
        public ProfileTypeEnum ProfileTypeId { get; set; }
    }
}

