using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace W4Share
{
    public partial class BlankMutiPurposeUserControl : UserControl, IUpdatable
    {
        public BlankMutiPurposeUserControl()
        {
            InitializeComponent();
        }
        public BlankMutiPurposeUserControl(string text)
        {
            InitializeComponent();
            label1.Text = $"{text}";
        }
        public void UpdateDisplay(string instruction)
        { }

        public void ShowDialog(string instruction) { }
    }
}
