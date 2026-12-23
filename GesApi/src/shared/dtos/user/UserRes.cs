using gesApi.src.shared.data.modelsEFCore;

namespace gesApi.src.shared.dtos.user {
    public class UserRes {
        public long Id { get; set; }
        public string Name { get; set; }
        public ProfileTypeEnum ProfileTypeId { get; set; }
        public string AcessToken { get; set; }
        public string RefreshToken { get; set; }

        public UserRes(string name, ProfileTypeEnum profileTypeId, string acessToken, string refreshToken) {
            Name = name;
            ProfileTypeId = profileTypeId;
            AcessToken = acessToken;
            RefreshToken = refreshToken;
        }

        public UserRes(string name, ProfileTypeEnum profileTypeId) {
            Name = name;
            ProfileTypeId = profileTypeId;
        }
        
    }
}