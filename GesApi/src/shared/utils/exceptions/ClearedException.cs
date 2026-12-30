namespace gesApi.src.shared.utils.exceptions {
    public class ClearedException : Exception {
        public ClearedException() { }

        public ClearedException(string message)
            : base(message) { }

        public ClearedException(string message, Exception inner)
            : base(message, inner) { }
    }
}