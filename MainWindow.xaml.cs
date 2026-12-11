using System.Windows;
using System.Windows.Input;
using DragDropEffects = System.Windows.DragDropEffects;
using DragEventArgs = System.Windows.DragEventArgs;
using DragEventHandler = System.Windows.DragEventHandler;

namespace DsTextEditor {
    public partial class MainWindow : Window {

        public MainWindow() {
            InitializeComponent();
            SetupDragDrop();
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
            SetupTest2();
        }

        private void SetupTest1() {
            txtPointerOffsetStart.Text = "0000022C";
            txtPointerOffsetEnd.Text = "0000033B";
            txtOffsetStart.Text = "0000195A";
            txtOffsetEnd.Text = "00001975";
            txtNew.Text = "Fly to the horizon, etch your name into fate. SUNBURST!";
        }

        private void SetupTest2() {
            txtPointerOffsetStart.Text = "0000015C";
            txtPointerOffsetEnd.Text = "0000033B";
            txtOffsetStart.Text = "00000AD3";
            txtOffsetEnd.Text = "00000ADB";
            txtNew.Text = "Sunburst";
        }
    }
}