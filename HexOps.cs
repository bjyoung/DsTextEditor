using System.IO;
using System.Text;
using System.Text.RegularExpressions;

namespace DsTextEditor {
    internal class HexOps {
        private static Regex hexRegex = new("[0-9a-fA-F]+");

        public static bool IsHex(string text) {
            return hexRegex.IsMatch(text);
        }

        /// <summary>
        /// Returns true if x is greater than y
        /// </summary>
        /// <param name="x">Hex as string</param>
        /// <param name="y">Hex as string</param>
        public static bool HexIsGreater(string? x, string? y) {
            return HexToInt(x) > HexToInt(y);
        }

        public static int HexToInt(string? x) {
            if (x == null) {
                return 0;
            }

            return Convert.ToInt32(x, 16);
        }

        /// <summary>
        /// Returns the difference between x and y as an int
        /// </summary>
        /// <param name="x">Hex as string</param>
        /// <param name="y">Hex as string</param>
        public static int HexDiff(string? x, string? y) {
            return HexToInt(x) - HexToInt(y);
        }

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
        private static long GetFileSize(string? filePath) {
            if (string.IsNullOrEmpty(filePath) || !File.Exists(filePath)) {
                return 0;
            }

            return new FileInfo(filePath).Length;
        }

        /// <summary>
        /// Convert string to hex
        /// </summary>
        public static string[]? ToHex(string? text) {
            if (text == null) {
                return [];
            }

            try {
                byte[] bytes = Encoding.UTF8.GetBytes(text);
                string[] hexes = new string[bytes.Length];

                for (int i = 0; i < bytes.Length; i++) {
                    hexes[i] = bytes[i].ToString("X2");
                }

                return hexes;
            } catch {
                return null;
            }
        }
    }
}
