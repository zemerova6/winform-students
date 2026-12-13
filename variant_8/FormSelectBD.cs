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
    public partial class FormSelectBD : Form
    {
        public string SelectedDatabase { get; private set; } = "";
        public FormSelectBD()
        {
            InitializeComponent();
            LoadDatabases();
        }

        private void LoadDatabases()
        {
            try
            {
                Database db = new Database();
                var list = db.GetDatabasesList();
                comboBoxBD.Items.Clear();
                comboBoxBD.Items.AddRange(list.ToArray());

                if (comboBoxBD.Items.Count > 0)
                    comboBoxBD.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                new FormWindow("Ошибка загрузки списка БД: " + ex.Message).ShowDialog();
            }
        }

        private void btnPodkl_Click(object sender, EventArgs e)
        {
            if (comboBoxBD.SelectedItem == null)
            {
                new FormWindow("Выберите базу данных из списка!").ShowDialog();
                return;
            }

            SelectedDatabase = comboBoxBD.SelectedItem.ToString();
            this.Close();
        }
    }
}
