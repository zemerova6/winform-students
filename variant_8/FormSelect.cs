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
    public partial class FormSelect : Form
    {
        public FormSelect()
        {
            InitializeComponent();
        }

        private void btnFile_Click(object sender, EventArgs e)
        {
            FormFile fileForm = new FormFile();
            fileForm.Show();
            this.Close();
        }

        private void btnSQL_Click(object sender, EventArgs e)
        {
            FormSQL sqlForm = new FormSQL();
            sqlForm.Show();
            this.Close();
        }
    }
}
