using gesApi.src.shared.data.modelsEFCore;

namespace gesApi.src.shared.utils.utilsInterfaces {
    public interface IAuthenticateUser {
        public Task<string> CreateAccessToken(long id, ProfileTypeEnum profileTypeId, int addHours);
    }
}