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
    public partial class FormCreateBD : Form
    {
        public string CreatedDbName { get; private set; } = "";

        public FormCreateBD()
        {
            InitializeComponent();
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            string dbName = textBoxBDName.Text.Trim();

            if (string.IsNullOrEmpty(dbName))
            {
                MessageBox.Show("Введите название базы данных!");
                return;
            }

            try
            {
                Database db = new Database();
                db.CreateDatabaseAndTables(dbName);

                CreatedDbName = dbName;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при создании БД: " + ex.Message);
            }
        }
    }
}
