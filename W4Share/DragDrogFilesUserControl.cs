using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace W4Share
{
    public partial class DragDrogFilesUserControl : UserControl, IUpdatable
    {
        public DragDrogFilesUserControl()
        {
            InitializeComponent();
        }

        private void DragDrogFilesUserControl_DragDrop(object sender, DragEventArgs e)
        { }
        private void DragDrogFilesUserControl_DragEnter(object sender, DragEventArgs e)
        { }
        public void UpdateDisplay(string instruction)
        { }

        public void ShowDialog(string instruction) { }
        private void StartZipping(string[] paths)
        {
            if (paths.All(path => File.Exists(path) || Directory.Exists(path)))
            {
                Panel? parent = (Panel)this.Parent;
                parent.Controls.Clear();
                ZippingUserControl zippingUC = new ZippingUserControl();
                parent.Controls.Add(zippingUC);
                zippingUC.Dock = DockStyle.Fill;
                ContentAreaTracker.StationContentArea = zippingUC;
                W4ShareSender.RequestSendPermission(paths);
            }
        }

        private void panel1_DragDrop(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                string[] paths = (string[])e.Data.GetData(DataFormats.FileDrop);
                StartZipping(paths);
            }
        }

        private void panel1_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                string[] paths = (string[])e.Data.GetData(DataFormats.FileDrop);

                if (paths != null && paths.Length <= 4 && paths.All(path => File.Exists(path) || Directory.Exists(path)))
                {                                           // MUST BE EITHER A FILE PATH OR A FOLDER PATH
                    e.Effect = DragDropEffects.Copy;
                }
                else
                {

                    e.Effect = DragDropEffects.None;
                }
            }
            else
            {
                e.Effect = DragDropEffects.None;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                // Configure the dialog
                openFileDialog.Multiselect = false;
                openFileDialog.Filter = "All Files|*.*";
                openFileDialog.Title = "Chọn 1 File Để Gửi";

                // Show the dialog and process the result
                DialogResult result = openFileDialog.ShowDialog();

                if (result == DialogResult.OK)
                {                  

                    string[] selectedFile = [openFileDialog.FileName];
                    StartZipping (selectedFile);
                }
                else if (result == DialogResult.Cancel)
                {
                   
                }
            }
        }
    }
}
