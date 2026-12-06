using System.Windows;
using System.Windows.Input;

namespace DsTextEditor {
    public partial class MainWindow : Window {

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

        private void PreviewOffsetInput(object sender, TextCompositionEventArgs e) {
            e.Handled = !HexOps.IsHex(e.Text);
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

            string[] hex = HexFile.FileToHex(form.filePath);
            hex = HexFile.InsertText(form, hex);
            hex = HexFile.UpdatePointers(form, hex);
            HexFile.Save(hex);
            UpdateStatus("Ready");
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
            txtPointerOffsetStart.Text = "0000022C";
            txtPointerOffsetEnd.Text = "0000033B";
            txtOffsetStart.Text = "0000195A";
            txtOffsetEnd.Text = "00001975";
            txtNew.Text = "Fly to the horizon, etch your name into fate. SUNBURST!";
        }
    }
}