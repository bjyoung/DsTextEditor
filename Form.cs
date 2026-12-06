using System.IO;

namespace DsTextEditor {
    internal struct Form {
        public string? filePath = null;
        public string? pointerStart = null;
        public string? pointerEnd = null;
        public string? txtStart = null;
        public string? txtEnd = null;
        public string? newText = null;

        public Form() {
        }

        public Result IsValid() {
            if (string.IsNullOrEmpty(filePath)) {
                return new Result(false, "No file selected");
            }

            if (!File.Exists(filePath)) {
                return new Result(false, "File not found");
            }

            Result offsetCheckResult = AreOffsetsValid();

            if (!offsetCheckResult.success) {
                return offsetCheckResult;
            }

            if (String.IsNullOrEmpty(newText)) {
                return new Result(false, "Enter a new text value");
            }

            return new Result(true, null);
        }

        private Result AreOffsetsValid() {
            string?[] offsets = [
                pointerStart,
                pointerEnd,
                txtStart,
                txtEnd,
            ];

            if (offsets == null || offsets.Length == 0) {
                return new Result(false, null);
            }

            foreach (string? offset in offsets) {
                if (String.IsNullOrEmpty(offset)) {
                    return new Result(false, "Missing offset");
                }

                if (!HexOps.IsHex(offset)) {
                    return new Result(false, "Offset must be hex value");
                }
            }

            if (!HexOps.HexIsGreater(offsets[1], offsets[0]) || !HexOps.HexIsGreater(offsets[3], offsets[2])) {
                return new Result(false, "Start offset must come before end offset");
            }

            return new Result(true);
        }

        public int GetTextLengthDiff() {
            if (String.IsNullOrEmpty(txtStart) || String.IsNullOrEmpty(txtEnd) || String.IsNullOrEmpty(newText)) {
                return 0;
            }

            int oldTextLength = HexOps.HexDiff(txtEnd, txtStart) + 1; // Plus one to include the last character
            int newTextLength = newText.Length;
            return newTextLength - oldTextLength;
        }
    }
}
