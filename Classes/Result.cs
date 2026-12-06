namespace DsTextEditor {
    internal struct Result {
        public bool success = true;
        public string? status = null;

        public Result(bool success = true) {
            this.success = success;
            this.status = null;
        }

        public Result(bool success = true, string? status = null) {
            this.success = success;
            this.status = status;
        }
    }
}
