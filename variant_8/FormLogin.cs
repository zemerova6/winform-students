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
    public partial class FormLogin : Form
    {
        private const string AccessPassword = "1234";
        public FormLogin()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxPassword.Text))
            {
                new FormWindow("Введите пароль!").ShowDialog();
                return;
            }

            if (textBoxPassword.Text == AccessPassword)
            {
                this.Hide();
                FormSelect selectForm = new FormSelect();
                selectForm.Show();
            }
            else
            {
                new FormWindow("Неверный пароль!").ShowDialog();
                textBoxPassword.Clear();
                textBoxPassword.Focus();
            }
        }
    }
}
