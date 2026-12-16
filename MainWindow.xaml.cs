using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using DragDropEffects = System.Windows.DragDropEffects;
using DragEventArgs = System.Windows.DragEventArgs;
using DragEventHandler = System.Windows.DragEventHandler;
using MessageBox = System.Windows.MessageBox;
using Path = System.IO.Path;

namespace DsTextEditor {
    public partial class MainWindow : Window {
        string[]? fileHex;

        public MainWindow() {
            InitializeComponent();
            SetupDragDrop();
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        }

        private void SetupDragDrop() {
            this.AllowDrop = true;
            this.DragEnter += new DragEventHandler(FormDragEnter);
            this.Drop += new DragEventHandler(FormDragDrop);

            txtFileName.AllowDrop = true;
            txtFileName.PreviewDragOver += new DragEventHandler(FormPreviewDragOver);
            txtFileName.DragEnter += new DragEventHandler(FormDragEnter);
            txtFileName.Drop += new DragEventHandler(FormDragDrop);
        }

        private void FormPreviewDragOver(object sender, DragEventArgs e) {
            e.Handled = true;
        }

        private void FormDragEnter(object sender, DragEventArgs e) {
            OnFileDragEnter(e);
        }

        private void FormDragDrop(object sender, DragEventArgs e) {
            OnFileDragDrop(e);
        }

        private void OnFileDragEnter(DragEventArgs e) {
            if (e.Data.GetDataPresent(System.Windows.DataFormats.FileDrop)) {
                e.Effects = DragDropEffects.Copy;
            }
        }

        private void OnFileDragDrop(DragEventArgs e) {
            string[] files = (string[])e.Data.GetData(System.Windows.DataFormats.FileDrop);

            if (files != null && files.Length > 0) {
                txtFileName.Text = files[0];
            }
        }

        private void PreviewOffsetInput(object sender, TextCompositionEventArgs e) {
            e.Handled = !HexOps.IsHex(e.Text);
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

        private void txtFileName_TextChanged(object sender, TextChangedEventArgs args) {
            string filePath = txtFileName.Text;

            if (!String.IsNullOrEmpty(filePath) && File.Exists(filePath)) {
                fileHex = HexFile.FileToHex(filePath);
            }

            UpdateTextPreview();
        }

        private void txtOffsetStart_TextChanged(object sender, TextChangedEventArgs args) {
            UpdateTextPreview();
        }

        private void txtOffsetEnd_TextChanged(object sender, TextChangedEventArgs args) {
            UpdateTextPreview();
        }

        private void UpdateTextPreview() {
            Form form = new() {
                filePath = txtFileName.Text,
                txtStart = txtOffsetStart.Text,
                txtEnd = txtOffsetEnd.Text,
            };

            if (!form.IsTxtPreviewReady()) {
                return;
            }

            try {
                // Pull hex bytes for the target text from the file
                int txtStartIndex = HexOps.HexToInt(form.txtStart);
                int txtEndIndex = HexOps.HexToInt(form.txtEnd);
                int txtLength = txtEndIndex + 1 - txtStartIndex;
                string[] textHex = new string[txtLength];
                fileHex ??= HexFile.FileToHex(form.filePath);

                Array.Copy(fileHex, txtStartIndex, textHex, 0, txtLength);

                // Convert hex to characters
                byte[] bytes = HexFile.HexToBytes(textHex);
                string fileText = Encoding.GetEncoding(1252).GetString(bytes);
                fileText = fileText.Replace("\n", "\\n");

                // Update text preview
                txtPreview.Text = fileText;
            } catch {
                txtPreview.Text = "";
            }
        }

        private void UpdateStatus(string? statusMessage) {
            lblStatus.Content = statusMessage ?? "Ready";
        }

        private void btnUpdate_Click(object sender, RoutedEventArgs e) {
            UpdateStatus("Updating...");
            Form form = GetForm();
            Result result = form.IsValid();

            if (!result.success) {
                UpdateStatus(result.status);
                return;
            }

            try {
                // Make updates to hex array
                fileHex ??= HexFile.FileToHex(form.filePath);
                string[] hex = HexFile.InsertText(form, fileHex);
                hex = HexFile.UpdatePointers(form, hex);

                // Trigger Save As dialog
                string? fileName = Path.GetFileName(form.filePath);
                HexFile.Save(hex, fileName);

                UpdateStatus("Ready");
            } catch (Exception ex) {
                UpdateStatus("Update error");
                ShowError("Update error: " + ex.Message);
            }

        }

        private Form GetForm() {
            return new Form() {
                filePath = txtFileName.Text,
                pointerStart = txtPointerOffsetStart.Text,
                pointerEnd = txtPointerOffsetEnd.Text,
                txtStart = txtOffsetStart.Text,
                txtEnd = txtOffsetEnd.Text,
                newText = txtNew.Text
            };
        }

        private void btnTest_Click(object sender, RoutedEventArgs e) {
            SetupTest1();
        }

        private void SetupTest1() {
            txtPointerOffsetStart.Text = "0000022C";
            txtPointerOffsetEnd.Text = "0000033B";
            txtOffsetStart.Text = "00000019";
            txtOffsetEnd.Text = "00001975";
            txtNew.Text = "Hello";
        }

        private void ShowError(string error) {
            string caption = "Update Error";
            MessageBoxButton button = MessageBoxButton.OK;
            MessageBoxImage icon = MessageBoxImage.Warning;
            MessageBoxResult defaultResult = MessageBoxResult.OK;
            MessageBox.Show(error, caption, button, icon, defaultResult);
        }
    }
}