using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.IO;
using Excel = Microsoft.Office.Interop.Excel;

namespace variant_8
{
    public partial class FormSQL : Form
    {
        Database db = new Database();
        private bool goBackToSelect = false;
        string currentTableTitle = "Список студентов";

        public FormSQL()
        {
            InitializeComponent();
        }

        // Вывод данных выбранной группы в DataGridView
        private void LoadGroupTable(string tableName)
        {
            currentTableTitle = "Список студентов группы " + tableName.Replace("Group_", "");
            DataTable table = new DataTable();
            table.Columns.Add("id", typeof(int));
            table.Columns.Add("fio", typeof(string));
            table.Columns.Add("groupNumber", typeof(string));
            table.Columns.Add("numberZapisi", typeof(int));

            string query = $@"
            SELECT id, fio, groupNumber, numberZapisi
            FROM {tableName}
            WHERE IsDeleted = 0
            ORDER BY numberZapisi";

            SqlCommand command = new SqlCommand(query, db.GetConnection());

            try
            {
                db.openConnection();
                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    table.Rows.Add(
                        reader["id"],
                        reader["fio"],
                        reader["groupNumber"],
                        reader["numberZapisi"]
                    );
                }

                reader.Close();
                dataGridView1.DataSource = table;
            }
            catch (Exception ex)
            {
                new FormWindow("Ошибка при загрузке: " + ex.Message).ShowDialog();
            }
            finally
            {
                db.closeConnection();
            }
        }

        // Загрузка общего списка 1 курса (таблица All_Students)
        private void LoadAllStudentsTable()
        {
            currentTableTitle = "Общий список студентов 1 курса";
            DataTable table = new DataTable();
            table.Columns.Add("id", typeof(int));
            table.Columns.Add("fio", typeof(string));
            table.Columns.Add("groupNumber", typeof(int));
            table.Columns.Add("numberZapisi", typeof(int));

            string query = "SELECT id, fio, groupNumber, numberZapisi FROM All_Students ORDER BY groupNumber DESC, numberZapisi";

            SqlCommand command = new SqlCommand(query, db.GetConnection());

            try
            {
                db.openConnection();
                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    table.Rows.Add(
                        reader["id"],
                        reader["fio"],
                        reader["groupNumber"],
                        reader["numberZapisi"]
                    );
                }

                reader.Close();
                dataGridView1.DataSource = table;
            }
            catch (Exception ex)
            {
                new FormWindow("Ошибка при загрузке общего списка: " + ex.Message).ShowDialog();
            }
            finally
            {
                db.closeConnection();
            }
        }

        // Получение имени таблицы по номеру группы
        private string GetTableNameByGroup(string groupNumber)
        {
            if (groupNumber == "101" || groupNumber == "Group_101") return "Group_101";
            if (groupNumber == "102" || groupNumber == "Group_102") return "Group_102";
            if (groupNumber == "103" || groupNumber == "Group_103") return "Group_103";
            return "";
        }

        // Создание бд
        private void btnCreateBD_Click(object sender, EventArgs e)
        {
            FormCreateBD createForm = new FormCreateBD();
            createForm.ShowDialog();

            if (createForm.CreatedDbName != "")
            {
                db = new Database();
                db.CreateDatabaseAndTables(createForm.CreatedDbName);

                dataGridView1.DataSource = null;
                new FormWindow($"Вы переключились на базу '{createForm.CreatedDbName}'").ShowDialog();
            }
        }

        // Подключение бд
        private void selectBD_Click(object sender, EventArgs e)
        {
            FormSelectBD selectForm = new FormSelectBD();
            selectForm.ShowDialog();

            if (selectForm.SelectedDatabase != "")
            {
                db = new Database();

                db.CreateDatabaseAndTables(selectForm.SelectedDatabase);

                dataGridView1.DataSource = null;

                new FormWindow($"Вы подключились к базе '{selectForm.SelectedDatabase}'").ShowDialog();
            }
        }

        // Добавление студента
        private void btnAdd_Click(object sender, EventArgs e)
        {
            string fio = textBoxName.Text.Trim();
            string groupNumber = textBoxGroup.Text.Trim();
            string numberZapisiText = numCustomPos.Text.Trim();

            if (fio == "" || groupNumber == "")
            {
                new FormWindow("Заполни ФИО и Группу!").ShowDialog();
                return;
            }

            string targetTable = GetTableNameByGroup(groupNumber);
            if (targetTable == "")
            {
                new FormWindow("Неизвестная группа! Ожидается 101, 102 или 103.").ShowDialog();
                return;
            }

            try
            {
                db.openConnection();
                int newNumberZapisi = 1;

                if (radioFirst.Checked)
                {
                    string shiftQuery = $"UPDATE {targetTable} SET numberZapisi = numberZapisi + 1 WHERE IsDeleted = 0";
                    new SqlCommand(shiftQuery, db.GetConnection()).ExecuteNonQuery();
                    newNumberZapisi = 1;
                }
                else if (numCustomPos.Enabled)
                {
                    int customPos = (int)numCustomPos.Value;
                    if (customPos < 1) customPos = 1;

                    string shiftQuery = $"UPDATE {targetTable} SET numberZapisi = numberZapisi + 1 WHERE IsDeleted = 0 AND numberZapisi >= @pos";
                    SqlCommand shiftCmd = new SqlCommand(shiftQuery, db.GetConnection());
                    shiftCmd.Parameters.Add("@pos", SqlDbType.Int).Value = customPos;
                    shiftCmd.ExecuteNonQuery();
                    newNumberZapisi = customPos;
                }
                else
                {
                    string maxQuery = $"SELECT ISNULL(MAX(numberZapisi), 0) + 1 FROM {targetTable} WHERE IsDeleted = 0";
                    newNumberZapisi = Convert.ToInt32(new SqlCommand(maxQuery, db.GetConnection()).ExecuteScalar());
                }

                string insertQuery = $@"
                INSERT INTO {targetTable} (fio, groupNumber, numberZapisi, IsDeleted)
                VALUES (@fio, @groupNumber, @numberZapisi, 0)";

                SqlCommand command = new SqlCommand(insertQuery, db.GetConnection());
                command.Parameters.Add("@fio", SqlDbType.NVarChar).Value = fio;
                command.Parameters.Add("@groupNumber", SqlDbType.Int).Value = Convert.ToInt32(groupNumber);
                command.Parameters.Add("@numberZapisi", SqlDbType.Int).Value = newNumberZapisi;

                if (command.ExecuteNonQuery() > 0)
                {
                    new FormWindow("Студент добавлен!").ShowDialog();
                    LoadGroupTable(targetTable);
                }
            }
            catch (Exception ex)
            {
                new FormWindow("Ошибка: " + ex.Message).ShowDialog();
            }
            finally
            {
                db.closeConnection();
            }

            textBoxName.Clear();
            textBoxGroup.Clear();
            numCustomPos.Value = 1;
        }

        // Изменение записи
        private void btnChange_Click(object sender, EventArgs e)
        {
            string newFio = textBoxNewFio.Text.Trim();
            string newGroup = textBoxNewNumber.Text.Trim();
            string idInputText = textBoxChangeId.Text.Trim();
            string numInputText = textBoxChangeNum.Text.Trim();

            if (newFio == "" || newGroup == "")
            {
                new FormWindow("Заполни новое ФИО и новую группу!").ShowDialog();
                return;
            }

            string targetTable = GetTableNameByGroup(newGroup);
            if (targetTable == "")
            {
                new FormWindow("Неизвестная группа!").ShowDialog();
                return;
            }

            int idValue;
            bool hasId = int.TryParse(idInputText, out idValue);

            int numValue;
            bool hasNum = int.TryParse(numInputText, out numValue);

            if (!hasId && !hasNum)
            {
                new FormWindow("Укажи id или номер записи для изменения!").ShowDialog();
                return;
            }

            string setClause = "fio = @fio, groupNumber = @groupNumber";
            string whereClause = "";

            if (hasId)
            {
                setClause += ", id = @newId";
                whereClause = "id = @oldId AND IsDeleted = 0";
                if (hasNum) setClause += ", numberZapisi = @newNum";
            }
            else
            {
                setClause += ", numberZapisi = @newNum";
                whereClause = "numberZapisi = @oldNum AND IsDeleted = 0";
            }

            string updateQuery = $"UPDATE {targetTable} SET {setClause} WHERE {whereClause}";

            try
            {
                db.openConnection();
                SqlCommand command = new SqlCommand(updateQuery, db.GetConnection());
                command.Parameters.Add("@fio", SqlDbType.NVarChar).Value = newFio;
                command.Parameters.Add("@groupNumber", SqlDbType.Int).Value = Convert.ToInt32(newGroup);

                if (hasId)
                {
                    command.Parameters.Add("@newId", SqlDbType.Int).Value = idValue;
                    command.Parameters.Add("@oldId", SqlDbType.Int).Value = idValue;
                    if (hasNum) command.Parameters.Add("@newNum", SqlDbType.Int).Value = numValue;
                }
                else
                {
                    command.Parameters.Add("@newNum", SqlDbType.Int).Value = numValue;
                    command.Parameters.Add("@oldNum", SqlDbType.Int).Value = numValue;
                }

                if (command.ExecuteNonQuery() > 0)
                {
                    new FormWindow("Запись изменена!").ShowDialog();
                    LoadGroupTable(targetTable);
                }
                else
                {
                    new FormWindow("Запись не найдена.").ShowDialog();
                }
            }
            catch (Exception ex)
            {
                new FormWindow("Ошибка: " + ex.Message).ShowDialog();
            }
            finally
            {
                db.closeConnection();
            }

            textBoxNewFio.Clear();
            textBoxNewNumber.Clear();
            textBoxChangeId.Clear();
            textBoxChangeNum.Clear();
        }

        // Удаление студента
        private void btnDelete_Click(object sender, EventArgs e)
        {
            string idInputText = textBoxDelId.Text.Trim();
            string numInputText = textBoxDelNum.Text.Trim();

            int deleteId;
            bool hasId = int.TryParse(idInputText, out deleteId);

            int deleteNum;
            bool hasNum = int.TryParse(numInputText, out deleteNum);

            if (!hasId && !hasNum)
            {
                new FormWindow("Укажи id или номер записи для удаления!").ShowDialog();
                return;
            }

            string[] groupTables = { "Group_101", "Group_102", "Group_103" };

            string preferredTable = "";
            if (!hasId && dataGridView1.CurrentRow != null && dataGridView1.CurrentRow.Cells["groupNumber"].Value != null)
            {
                preferredTable = GetTableNameByGroup(dataGridView1.CurrentRow.Cells["groupNumber"].Value.ToString().Trim());
            }
            if (preferredTable != "")
            {
                groupTables = new string[] { preferredTable };
            }

            bool deletedAny = false;
            bool purgedDeleted = false;
            string lastUpdatedTable = "";

            try
            {
                db.openConnection();

                foreach (string table in groupTables)
                {
                    SqlCommand findCmd = new SqlCommand();
                    findCmd.Connection = db.GetConnection();

                    if (hasId)
                    {
                        findCmd.CommandText = $"SELECT numberZapisi FROM {table} WHERE id = @id AND IsDeleted = 0";
                        findCmd.Parameters.Add("@id", SqlDbType.Int).Value = deleteId;
                    }
                    else
                    {
                        findCmd.CommandText = $"SELECT numberZapisi FROM {table} WHERE numberZapisi = @numberZapisi AND IsDeleted = 0";
                        findCmd.Parameters.Add("@numberZapisi", SqlDbType.Int).Value = deleteNum;
                    }

                    object numObj = findCmd.ExecuteScalar();
                    if (numObj == null || numObj == DBNull.Value) continue;

                    int deletedNumberZapisi = Convert.ToInt32(numObj);

                    // Помечаем как удаленного
                    SqlCommand softDeleteCmd = new SqlCommand();
                    softDeleteCmd.Connection = db.GetConnection();

                    if (hasId)
                    {
                        softDeleteCmd.CommandText = $"UPDATE {table} SET IsDeleted = 1 WHERE id = @id AND IsDeleted = 0";
                        softDeleteCmd.Parameters.Add("@id", SqlDbType.Int).Value = deleteId;
                    }
                    else
                    {
                        softDeleteCmd.CommandText = $"UPDATE {table} SET IsDeleted = 1 WHERE numberZapisi = @numberZapisi AND IsDeleted = 0";
                        softDeleteCmd.Parameters.Add("@numberZapisi", SqlDbType.Int).Value = deleteNum;
                    }

                    if (softDeleteCmd.ExecuteNonQuery() > 0)
                    {
                        // Сдвигаем номера вверх у оставшихся записей
                        SqlCommand shiftCmd = new SqlCommand(
                        $"UPDATE {table} SET numberZapisi = numberZapisi - 1 WHERE IsDeleted = 0 AND numberZapisi > @deletedNum",
                        db.GetConnection());
                        shiftCmd.Parameters.Add("@deletedNum", SqlDbType.Int).Value = deletedNumberZapisi;
                        shiftCmd.ExecuteNonQuery();

                        // Считаем статистику
                        string statsQuery = $@"
                        SELECT
                        COUNT(*) AS TotalCount,
                        SUM(CASE WHEN IsDeleted = 1 THEN 1 ELSE 0 END) AS DeletedCount
                        FROM {table}";

                        SqlCommand statsCmd = new SqlCommand(statsQuery, db.GetConnection());
                        int totalCount = 0;
                        int deletedCount = 0;

                        using (SqlDataReader reader = statsCmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                totalCount = reader["TotalCount"] != DBNull.Value ? Convert.ToInt32(reader["TotalCount"]) : 0;
                                deletedCount = reader["DeletedCount"] != DBNull.Value ? Convert.ToInt32(reader["DeletedCount"]) : 0;
                            }
                        }

                        // Очистка, если удаленных > 50%
                        if (totalCount > 0 && deletedCount > totalCount / 2.0)
                        {
                            SqlCommand purgeCmd = new SqlCommand($"DELETE FROM {table} WHERE IsDeleted = 1", db.GetConnection());
                            purgeCmd.ExecuteNonQuery();
                            purgedDeleted = true;
                        }

                        deletedAny = true;
                        lastUpdatedTable = table;
                        if (hasId) break;
                    }
                }

                if (deletedAny)
                {
                    string message = "";

                    if (purgedDeleted)
                    {
                        message = "Запись удалена, номера пересчитаны, а помеченные строки очищены из базы (удалённых больше половины)!";
                    }
                    else
                    {
                        message = "Запись удалена, номера пересчитаны!";
                    }

                    new FormWindow(message).ShowDialog();
                    LoadGroupTable(lastUpdatedTable);
                }
                else
                {
                    new FormWindow("Запись с таким id или номером не найдена.").ShowDialog();
                }
            }
            catch (Exception ex)
            {
                new FormWindow("Ошибка: " + ex.Message).ShowDialog();
            }
            finally
            {
                db.closeConnection();
            }

            textBoxDelId.Clear();
            textBoxDelNum.Clear();
        }

        // Объединение и сортировка по убыванию группы
        private void btnMerge_Click(object sender, EventArgs e)
        {
            DataTable table = new DataTable();
            table.Columns.Add("id");
            table.Columns.Add("fio");
            table.Columns.Add("groupNumber");
            table.Columns.Add("numberZapisi");

            string query = @"
            SELECT id, fio, groupNumber, numberZapisi FROM Group_101 WHERE IsDeleted = 0
            UNION ALL
            SELECT id, fio, groupNumber, numberZapisi FROM Group_102 WHERE IsDeleted = 0
            UNION ALL
            SELECT id, fio, groupNumber, numberZapisi FROM Group_103 WHERE IsDeleted = 0
            ORDER BY groupNumber DESC";

            try
            {
                db.openConnection();
                SqlCommand command = new SqlCommand(query, db.GetConnection());
                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    table.Rows.Add(
                        reader["id"].ToString(),
                        reader["fio"].ToString(),
                        reader["groupNumber"].ToString(),
                        reader["numberZapisi"].ToString()
                    );
                }
                reader.Close();

                // Сквозная нумерация
                for (int i = 0; i < table.Rows.Count; i++)
                {
                    table.Rows[i]["numberZapisi"] = i + 1;
                }

                dataGridView1.DataSource = table;

                string createTableQuery = @"
                IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='All_Students' and xtype='U')
                CREATE TABLE All_Students (
                id INT PRIMARY KEY,
                fio NVARCHAR(100),
                groupNumber INT,
                numberZapisi INT
                )";
                new SqlCommand(createTableQuery, db.GetConnection()).ExecuteNonQuery();

                new SqlCommand("DELETE FROM All_Students", db.GetConnection()).ExecuteNonQuery();

                foreach (DataRow row in table.Rows)
                {
                    string insertQuery = @"
                    INSERT INTO All_Students (id, fio, groupNumber, numberZapisi) 
                    VALUES (@id, @fio, @groupNumber, @numberZapisi)";

                    SqlCommand insertCmd = new SqlCommand(insertQuery, db.GetConnection());
                    insertCmd.Parameters.Add("@id", SqlDbType.Int).Value = row["id"];
                    insertCmd.Parameters.Add("@fio", SqlDbType.NVarChar).Value = row["fio"];
                    insertCmd.Parameters.Add("@groupNumber", SqlDbType.Int).Value = row["groupNumber"];
                    insertCmd.Parameters.Add("@numberZapisi", SqlDbType.Int).Value = row["numberZapisi"];
                    insertCmd.ExecuteNonQuery();
                }

                new FormWindow("Общий список сохранен в базу данных (таблица All_Students)!").ShowDialog();
            }
            catch (Exception ex)
            {
                new FormWindow("Ошибка при объединении: " + ex.Message).ShowDialog();
            }
            finally
            {
                db.closeConnection();
            }
        }

        // Выгрузка в PDF
        private void btnPDF_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count == 0 || dataGridView1.DataSource == null)
            {
                new FormWindow("Нет данных для выгрузки!").ShowDialog();
                return;
            }

            SaveFileDialog saveDialog = new SaveFileDialog();
            saveDialog.Filter = "PDF файлы (*.pdf)|*.pdf";
            saveDialog.Title = "Сохранить отчет в PDF";

            string cleanFileName = currentTableTitle.Replace(" ", "_") + ".pdf";
            saveDialog.FileName = cleanFileName;

            if (saveDialog.ShowDialog() != DialogResult.OK) return;

            try
            {
                DataTable dt = (DataTable)dataGridView1.DataSource;

                var Документ = new Document();
                var Писатель = PdfWriter.GetInstance(Документ, new FileStream(saveDialog.FileName, FileMode.Create));

                Документ.Open();

                var БазовыйШрифт = BaseFont.CreateFont(@"C:\WINDOWS\Fonts\times.ttf", "CP1251", BaseFont.EMBEDDED);
                var Шрифт = new iTextSharp.text.Font(БазовыйШрифт, 12, iTextSharp.text.Font.NORMAL);
                Шрифт.Color = BaseColor.BLACK;

                Документ.Add(new Paragraph(currentTableTitle, Шрифт));
                Документ.Add(new Paragraph(" "));

                var Табл = new PdfPTable(dt.Columns.Count);
                Табл.HorizontalAlignment = Element.ALIGN_CENTER;

                var Ячейка = new PdfPCell(new Phrase("Ячейка", Шрифт));
                Ячейка.GrayFill = 0.92F;
                Ячейка.FixedHeight = 20.0F;
                Ячейка.BorderColor = BaseColor.BLACK;

                foreach (DataColumn col in dt.Columns)
                {
                    Ячейка.Phrase = new Phrase(col.ColumnName, Шрифт);
                    Табл.AddCell(Ячейка);
                }

                foreach (DataRow row in dt.Rows)
                {
                    foreach (var item in row.ItemArray)
                    {
                        Ячейка.Phrase = new Phrase(item.ToString(), Шрифт);
                        Табл.AddCell(Ячейка);
                    }
                }

                Документ.Add(Табл);
                Документ.Close();
                Писатель.Close();

                new FormWindow("Отчет успешно выгружен в PDF!").ShowDialog();
            }
            catch (Exception ex)
            {
                new FormWindow("Ошибка экспорта: " + ex.Message).ShowDialog();
            }
        }

        // Выгрузка в Excel
        private void btnExcel_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count == 0 || dataGridView1.DataSource == null)
            {
                new FormWindow("Нет данных для выгрузки!").ShowDialog();
                return;
            }

            SaveFileDialog saveDialog = new SaveFileDialog();
            saveDialog.Filter = "Excel файлы (*.xlsx)|*.xlsx";
            saveDialog.Title = "Сохранить отчет в Excel";
            string cleanFileName = currentTableTitle.Replace(" ", "_") + ".xlsx";
            saveDialog.FileName = cleanFileName;

            if (saveDialog.ShowDialog() != DialogResult.OK) return;

            try
            {
                DataTable dt = (DataTable)dataGridView1.DataSource;

                var XL = new Excel.Application();
                XL.Visible = true;
                XL.DisplayAlerts = false;

                var Книга = XL.Workbooks.Add(Type.Missing);
                Excel.Worksheet Лист = (Excel.Worksheet)Книга.Worksheets[1];

                for (int c = 0; c < dt.Columns.Count; c++)
                {
                    Лист.Cells[1, c + 1] = dt.Columns[c].ColumnName;
                }

                for (int r = 0; r < dt.Rows.Count; r++)
                {
                    for (int c = 0; c < dt.Columns.Count; c++)
                    {
                        Лист.Cells[r + 2, c + 1] = dt.Rows[r][c].ToString();
                    }
                }

                Лист.Columns.AutoFit();

                Книга.SaveAs(saveDialog.FileName);

                new FormWindow("Отчет успешно выгружен в Excel!").ShowDialog();
            }
            catch (Exception ex)
            {
                new FormWindow("Ошибка экспорта в Excel: " + ex.Message).ShowDialog();
            }
        }

        // Загрузка групп
        private void btn101_Click(object sender, EventArgs e)
        {
            LoadGroupTable("Group_101");
        }

        private void btn102_Click(object sender, EventArgs e)
        {
            LoadGroupTable("Group_102");
        }

        private void btn103_Click(object sender, EventArgs e)
        {
            LoadGroupTable("Group_103");
        }

        // Открыть список всех студентов 1 курса
        private void btnOpenAll_Click(object sender, EventArgs e)
        {
            LoadAllStudentsTable();
            new FormWindow("Открыт общий список 1 курса!").ShowDialog();
        }

        // Изменение радокнопок
        private void radioFirst_CheckedChanged(object sender, EventArgs e)
        {
            if (radioFirst.Checked) numCustomPos.Enabled = false;

        }
        private void radioLast_CheckedChanged(object sender, EventArgs e)
        {
            if (radioLast.Checked) numCustomPos.Enabled = false;
        }
        private void radioCustom_CheckedChanged(object sender, EventArgs e)
        {
            if (radioCustom.Checked) numCustomPos.Enabled = true;
        }

        private void radioChangeNum_CheckedChanged(object sender, EventArgs e)
        {
            if (radioChangeNum.Checked)
            {
                textBoxChangeId.Enabled = false;
                textBoxChangeId.Clear();
                textBoxChangeNum.Enabled = true;
            }
        }

        private void radioChangeId_CheckedChanged(object sender, EventArgs e)
        {
            if (radioChangeId.Checked)
            {
                textBoxChangeId.Enabled = true;
                textBoxChangeNum.Enabled = false;
                textBoxChangeNum.Clear();
            }
        }

        // Обработчики меню
        private void группа101ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoadGroupTable("group_101");
        }
        private void группа102ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoadGroupTable("group_102");
        }
        private void группа103ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoadGroupTable("group_103");
        }

        private void добавитьСтудентаToolStripMenuItem_Click(object sender, EventArgs e)
        {
            btnAdd_Click(sender, e);
        }
        private void изменитьЗаписьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            btnChange_Click(sender, e);
        }
        private void удалитьСтудентаToolStripMenuItem_Click(object sender, EventArgs e)
        {
            btnDelete_Click(sender, e);
        }
        private void объединитьИОтсортироватьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            btnMerge_Click(sender, e);
        }
        private void создатьБДToolStripMenuItem_Click(object sender, EventArgs e)
        {
            btnCreateBD_Click(sender, e);
        }
        private void подключитьБДToolStripMenuItem_Click(object sender, EventArgs e)
        {
            selectBD_Click(sender, e);
        }

        // Назад в меню
        private void назадВМенюВыбораToolStripMenuItem_Click(object sender, EventArgs e)
        {
            goBackToSelect = true;
            foreach (Form openForm in Application.OpenForms)
            {
                if (openForm is FormSelect) { openForm.Show(); this.Close(); return; }
            }
            new FormSelect().Show();
            this.Close();
        }

        private void FormSQL_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!goBackToSelect && e.CloseReason == CloseReason.UserClosing) Application.Exit();
        }
    }
}