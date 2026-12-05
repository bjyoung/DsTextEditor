using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Input;
using System.Xml;

namespace DsTextEditor {
    public partial class MainWindow : Window {
        [GeneratedRegex("[0-9a-fA-F]+")]
        private static partial Regex hexRegex { get; }

        private const string TEMP_FILE_NAME = "";

        public MainWindow() {
            InitializeComponent();
        }

        private void btnFilePicker_Click(object sender, RoutedEventArgs e) {
            var fileDialog = new OpenFileDialog();
            var result = fileDialog.ShowDialog();

            switch (result) {
                case System.Windows.Forms.DialogResult.OK:
                    txtFileName.Text = fileDialog.FileName;
                    break;
                case System.Windows.Forms.DialogResult.Cancel:
                default:
                    txtFileName.Text = null;
                    break; 
            }
        }

        private static bool IsHex(string text) {
            return hexRegex.IsMatch(text);
        }

        private void PreviewOffsetInput(object sender, TextCompositionEventArgs e) {
            e.Handled = !IsHex(e.Text);
        }

        private void UpdateStatus(string statusMessage) {
            lblStatus.Content = statusMessage;
        }

        private void btnUpdate_Click(object sender, RoutedEventArgs e) {
            UpdateStatus("Updating...");

            // Get input
            string filePath = txtFileName.Text;
            bool isValidFile = IsValidFile(filePath);

            if (!isValidFile) return;

            string pointerStart = txtPointerOffsetStart.Text;
            string pointerEnd = txtPointerOffsetEnd.Text;
            string txtStart = txtOffsetStart.Text;
            string txtEnd = txtOffsetEnd.Text;

            if (!AreOffsetsValid()) return;

            string newText = txtNew.Text;

            if (String.IsNullOrEmpty(newText)) {
                UpdateStatus("Enter a new text value");
                return;
            }

            string[] oldHex = GetFileAsHex(filePath);

            // Calculate diff in length between old and new text input
            int oldTextLength = HexDiff(txtEnd, txtStart) + 1; // Plus one to include the last character
            int newTextLength = newText.Length;
            int lengthDiff = newTextLength - oldTextLength;

            // Update text
            string[] newHex = new string[oldHex.Length + lengthDiff];
            int oldTxtInitPos = HexToInt(txtStart);

            // Copy everything before the first address over to the new array
            int sourceStartIndex = 0;
            int destStartIndex = 0;
            int numCharsToCopy = oldTxtInitPos;
            Array.Copy(oldHex, sourceStartIndex, newHex, destStartIndex, numCharsToCopy);

            // Convert new text to hex and insert into array
            string[]? textHex = ToHex(newText);

            if (textHex == null) {
                UpdateStatus("Failed to convert text to hex");
                return;
            }

            sourceStartIndex = 0;
            destStartIndex = oldTxtInitPos;
            numCharsToCopy = textHex.Length;
            Array.Copy(textHex, sourceStartIndex, newHex, destStartIndex, numCharsToCopy);

            // Copy everything after the last address of the original text into the new array
            int oldTxtEndPos = HexToInt(txtEnd);
            sourceStartIndex = oldTxtEndPos;
            destStartIndex = oldTxtEndPos + lengthDiff; // Plus one to not overwrite the last char of the new text
            numCharsToCopy = oldHex.Length - oldTxtEndPos;
            Array.Copy(oldHex, sourceStartIndex, newHex, destStartIndex, numCharsToCopy);

            // Start at pointer start index, skip to next offset and update each address from there on based on length diff
            int currIndex = HexToInt(pointerStart);
            int stopIndex = HexToInt(pointerEnd);
            string? currPointerHex = null;
            string? newPointerHex = null;

            while (currIndex <= stopIndex)
            {
                // Go to next address
                currIndex += 4;

                // Get address by reading each hex pair in reverse (aka 46 21 00 00 = 0x00002146)
                currPointerHex = newHex[currIndex + 3] + newHex[currIndex + 2] + newHex[currIndex + 1] + newHex[currIndex];

                // Increase hex by length diff
                newPointerHex = (HexToInt(currPointerHex) + lengthDiff).ToString("X8");

                // Set new address values back into the hex array
                newHex[currIndex + 3] = newPointerHex.Substring(0, 2);
                newHex[currIndex + 2] = newPointerHex.Substring(2, 2);
                newHex[currIndex + 1] = newPointerHex.Substring(4, 2);
                newHex[currIndex] = newPointerHex.Substring(6, 2);
            }

            // Convert updated hex array and save in a temporary file
            byte[][] newByteGroups = Array.ConvertAll(newHex, hexStr => Convert.FromHexString(hexStr));
            byte[] newBytes = new byte[newHex.Length];

            for (int i = 0; i < newHex.Length; i++)
            {
                newBytes[i] = Convert.ToByte(newHex[i], 16);
            }

            File.WriteAllBytes("temp", newBytes);

            SaveFileDialog saveDialog = new();
            DialogResult result = saveDialog.ShowDialog();

            if (result == System.Windows.Forms.DialogResult.OK)
            {
                String saveAsFilePath = saveDialog.FileName;
                File.Move("temp", saveAsFilePath);
            }

            UpdateStatus("Ready");
        }

        private void btnTest_Click(object sender, RoutedEventArgs e)
        {
            txtPointerOffsetStart.Text = "0000022C";
            txtPointerOffsetEnd.Text = "0000033B";
            txtOffsetStart.Text = "0000195A";
            txtOffsetEnd.Text = "00001975";
            txtNew.Text = "Fly to the horizon, etch your name into fate. SUNBURST!";
        }

        private bool IsValidFile(string filePath) {
            if (string.IsNullOrEmpty(filePath)) {
                UpdateStatus("No file selected");
                return false;
            }

            // Check if file is valid or not
            if (!File.Exists(filePath)) {
                UpdateStatus("File not found");
                return false;
            }

            return true;
        }

        private bool AreOffsetsValid() {
            string[] offsets = [
                txtPointerOffsetStart.Text,
                txtPointerOffsetEnd.Text,
                txtOffsetStart.Text,
                txtOffsetEnd.Text,
            ];

            if (offsets == null || offsets.Length == 0) {
                return false;
            }

            foreach (string offset in offsets) {
                if (String.IsNullOrEmpty(offset)) {
                    UpdateStatus("Missing offset");
                    return false;
                }

                if (!IsHex(offset)) {
                    UpdateStatus("Offset must be hex value");
                    return false;
                }
            }

            if (!HexIsGreater(offsets[1], offsets[0]) || !HexIsGreater(offsets[3], offsets[2])) {
                UpdateStatus("Start offset must come before end offset");
                return false;
            }

            return true;
        }

        /// <summary>
        /// Returns true if x is greater than y
        /// </summary>
        /// <param name="x">Hex as string</param>
        /// <param name="y">Hex as string</param>
        private static bool HexIsGreater(string x, string y) {
            return HexToInt(x) > HexToInt(y);
        }

        private static int HexToInt(string x) {
            return Convert.ToInt32(x, 16);
        }

        /// <summary>
        /// Returns the difference between x and y as an int
        /// </summary>
        /// <param name="x">Hex as string</param>
        /// <param name="y">Hex as string</param>
        private static int HexDiff(string x, string y) {
            return HexToInt(x) - HexToInt(y);
        }

        /// <summary>
        /// Get file size in bytes
        /// </summary>
        private long GetFileSize(string filePath) {
            if (string.IsNullOrEmpty(filePath) || !File.Exists(filePath)) {
                return 0;
            }

            return new FileInfo(filePath).Length;
        }

        private string[] GetFileAsHex(string filePath) {


            long fileSize = GetFileSize(filePath);
            string[] fileBytes = new string[fileSize];
            int nextByte;

            using (FileStream fs = new(filePath, FileMode.Open))
            {
                for (int i = 0; i < fileBytes.Length; i++)
                {
                    nextByte = fs.ReadByte();

                    if (nextByte == -1)
                    {
                        break;
                    }

                    fileBytes[i] = nextByte.ToString("X2");
                }
            }

            return fileBytes;
        }

        private string[]? ToHex(string text) {
            try {
                byte[] bytes = Encoding.UTF8.GetBytes(text);
                string[] hexes = new string[bytes.Length];

                for (int i = 0; i < bytes.Length; i++)
                {
                    hexes[i] = bytes[i].ToString("X2");
                }

                return hexes;
            } catch {
                return null;
            }

        }
    }
}