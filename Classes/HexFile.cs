using System.IO;

namespace DsTextEditor {
    internal class HexFile {
        private const string TEMP_FILE_NAME = "DsTextEditor_NewFile";

        /// <summary>
        /// Get file as an array of hex values
        /// </summary>
        /// <returns></returns>
        public static string[] FileToHex(string? filePath) {
            if (String.IsNullOrEmpty(filePath)) {
                return [];
            }

            long fileSize = GetFileSize(filePath);
            string[] fileBytes = new string[fileSize];
            int nextByte;

            using (FileStream fs = new(filePath, FileMode.Open)) {
                for (int i = 0; i < fileBytes.Length; i++) {
                    nextByte = fs.ReadByte();

                    if (nextByte == -1) {
                        break;
                    }

                    fileBytes[i] = nextByte.ToString("X2");
                }
            }

            return fileBytes;
        }

        /// <summary>
        /// Get file size in bytes
        /// </summary>
        public static long GetFileSize(string? filePath) {
            if (string.IsNullOrEmpty(filePath) || !File.Exists(filePath)) {
                return 0;
            }

            return new FileInfo(filePath).Length;
        }

        /// <summary>
        /// Create a copy of the hex array with the new text in it
        /// </summary>
        /// <param name="fileHex">File in hex form</param>
        /// <returns></returns>
        public static string[] InsertText(Form form, string[] fileHex) {
            if (form.newText == null || form.txtStart == null || form.newText == null) {
                throw new ArgumentNullException();
            }

            int lengthDiff = form.GetTextLengthDiff();
            string[] newHex = new string[fileHex.Length + lengthDiff];
            int oldTxtInitPos = HexOps.HexToInt(form.txtStart);

            // Copy everything before the first address over to the new array
            int sourceStartIndex = 0;
            int destStartIndex = 0;
            int numCharsToCopy = oldTxtInitPos;
            Array.Copy(fileHex, sourceStartIndex, newHex, destStartIndex, numCharsToCopy);

            // Convert new text to hex and insert into array
            string[]? textHex = HexOps.ToHex(form.newText) ?? throw new Exception("Failed to convert original text to hex");

            sourceStartIndex = 0;
            destStartIndex = oldTxtInitPos;
            numCharsToCopy = textHex.Length;
            Array.Copy(textHex, sourceStartIndex, newHex, destStartIndex, numCharsToCopy);

            // Copy everything after the last address of the original text into the new array
            int oldTxtEndPos = HexOps.HexToInt(form.txtEnd);
            sourceStartIndex = oldTxtEndPos + 1;
            destStartIndex = oldTxtInitPos + textHex.Length;
            numCharsToCopy = (fileHex.Length - 1) - oldTxtEndPos;
            Array.Copy(fileHex, sourceStartIndex, newHex, destStartIndex, numCharsToCopy);

            return newHex;
        }

        /// <summary>
        /// Update pointer addresses in the DS text file. They must be grouped together
        /// </summary>
        /// <param name="fileHex">File in hex form</param>
        /// <returns>New hex array with updated pontiers</returns>
        public static string[] UpdatePointers(Form form, string[] fileHex) {
            string[] hexCopy = new string[fileHex.Length];
            fileHex.CopyTo(hexCopy, 0);
            int currIndex = HexOps.HexToInt(form.pointerStart);
            int stopIndex = HexOps.HexToInt(form.pointerEnd);
            string? currPointerHex, newPointerHex;
            int lengthDiff = form.GetTextLengthDiff();

            while (currIndex + 4 <= stopIndex) {
                // Go to next address
                currIndex += 4;

                // Get address by reading each hex pair in reverse (aka 46 21 00 00 = 0x00002146)
                currPointerHex = hexCopy[currIndex + 3] + hexCopy[currIndex + 2] + hexCopy[currIndex + 1] + hexCopy[currIndex];

                // Increase hex by length diff
                newPointerHex = (HexOps.HexToInt(currPointerHex) + lengthDiff).ToString("X8");

                // Set new address values back into the hex array
                hexCopy[currIndex + 3] = newPointerHex.Substring(0, 2);
                hexCopy[currIndex + 2] = newPointerHex.Substring(2, 2);
                hexCopy[currIndex + 1] = newPointerHex.Substring(4, 2);
                hexCopy[currIndex] = newPointerHex.Substring(6, 2);
            }

            return hexCopy;
        }

        /// <summary>
        /// Convert a hex string array to bytes
        /// </summary>
        public static byte[] HexToBytes(string[] hex) {
            byte[][] newByteGroups = Array.ConvertAll(hex, hexStr => Convert.FromHexString(hexStr));
            byte[] bytes = new byte[hex.Length];

            for (int i = 0; i < hex.Length; i++) {
                bytes[i] = Convert.ToByte(hex[i], 16);
            }

            return bytes;
        }

        /// <summary>
        /// Save a hex file and prompt user for a save location
        /// </summary>
        /// <param name="hex">string array representing hex values of the new file</param>
        /// <param name="filePath">Path to the user's selected file</param>
        public static void Save(string[] hex, string? fileName) {
            byte[] newBytes = HexToBytes(hex);

            // Clear temp file, in case it still exists
            if (File.Exists(TEMP_FILE_NAME)) {
                File.Delete(TEMP_FILE_NAME);
            }

            File.WriteAllBytes(TEMP_FILE_NAME, newBytes);
            SaveFileDialog saveDialog = new();

            if (fileName != null) {
                saveDialog.FileName = fileName;
            }

            DialogResult dlgResult = saveDialog.ShowDialog();

            if (dlgResult == DialogResult.OK) {
                string saveAsFilePath = saveDialog.FileName;

                if (File.Exists(saveAsFilePath)) {
                    File.Delete(saveAsFilePath);
                }

                File.Move(TEMP_FILE_NAME, saveAsFilePath);
            }
        }
    }
}
