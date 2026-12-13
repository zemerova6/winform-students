using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace variant_8
{
    public partial class FormWindow : Form
    {
        public FormWindow(string message)
        {
            InitializeComponent();
            info.Text = message;
        }

        private void ok_error_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
