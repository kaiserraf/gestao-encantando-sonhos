using GesApi.src.Data.ModelsEFCore;

namespace gesApi.src.Data.ModelsEFCore {
    public class ProfileTypes {
        public ProfileTypeEnum Id { get; set; }
        public string FunctionName { get; set; }
    }
}

// 1 Admin
// 2 Cashier
// 3 Kitchen
// 4 Front Desk