namespace gesApi.src.shared.utils.exceptions {
    public class ValueOutOfRangeException : Exception {
        public ValueOutOfRangeException() { }

        public ValueOutOfRangeException(string message)
            : base(message) { }

        public ValueOutOfRangeException(string message, Exception inner)
            : base(message, inner) { }
    }
}