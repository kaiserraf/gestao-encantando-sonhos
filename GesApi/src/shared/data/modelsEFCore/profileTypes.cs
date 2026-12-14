
namespace gesApi.src.shared.data.modelsEFCore {
    public class ProfileTypes {
        public ProfileTypeEnum Id { get; set; }
        public string FunctionName { get; set; }

        public ProfileTypes() { }

        public ProfileTypes(ProfileTypeEnum id, string functionName) {
            Id = id;
            FunctionName = functionName;
        }
    }
}

// 1 Admin
// 2 Cashier
// 3 Kitchen
// 4 Front Desk