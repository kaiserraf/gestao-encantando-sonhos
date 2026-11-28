using GesApi.src.Data.ModelsEFCore;

namespace GesApi.src.Utils.UtilsInterfaces {
    public interface IAuthenticateUser {
        public Task<string> CreateAccessToken(long id, ProfileTypeEnum profileTypeId, int addHours);
    }
}