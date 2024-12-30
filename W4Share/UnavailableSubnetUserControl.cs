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
    public partial class UnavailableSubnetUserControl : UserControl, IUpdatable
    {
        public UnavailableSubnetUserControl()
        {
            InitializeComponent();
        }
        public void UpdateDisplay(string instruction)
        { }

        public void ShowDialog(string instruction) { }
    }
}
