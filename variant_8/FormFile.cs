using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace variant_8
{
    public partial class FormFile : Form
    {
        string filename = "";
        Student[] students = new Student[0];
        private bool goBackToSelect = false;

        // Находит запись с заданным id
        int IdSearch(ulong id, Student[] students)
        {
            for (int i = 0; i < students.Length; i++) if (students[i].Id == id) return i;
            return -1;
        }

        // Удаляет элемент с заданной позицией
        void Remove(ref Student[] students, int pos)
        {
            for (int i = pos; i < students.Length - 1; i++) students[i] = students[i + 1];
            Array.Resize(ref students, students.Length - 1);
        }

        // Добавляет элемент на заданную позицию
        void Add(ref Student[] students, Student newStudent, int pos)
        {
            Array.Resize(ref students, students.Length + 1);
            for (int i = students.Length - 1; i >= pos; i--) students[i] = students[i - 1];
            students[pos - 1] = newStudent;
        }

        // Считывает из файла все данные
        Student[] ReadFile(ref string filename)
        {
            try
            {
                List<Student> list = new List<Student>();
                using (FileStream file = new FileStream(filename, FileMode.Open))
                {
                    BinaryFormatter bf = new BinaryFormatter();
                    while (file.Position < file.Length)
                    {
                        Student s = (Student)bf.Deserialize(file);
                        list.Add(s);
                    }
                }
                return list.ToArray();
            }
            catch (FileNotFoundException)
            {
                new FormWindow("Файл не существует!").ShowDialog();
                filename = "";
                return new Student[0];
            }
            catch
            {
                return new Student[0];
            }
        }

        // Записывает все данные в файл
        void WriteFile(string filename, Student[] students)
        {
            try
            {
                using (FileStream file = new FileStream(filename, FileMode.Create))
                {
                    BinaryFormatter bf = new BinaryFormatter();
                    foreach (Student s in students)
                    {
                        bf.Serialize(file, s);
                    }
                }
            }
            catch (Exception ex)
            {
                new FormWindow("Ошибка при сохранении: " + ex.Message).ShowDialog();
            }
        }

        // Выводим содержимое файла
        void ShowInfo(string filename, Student[] students)
        {
            if (filename == "") info.Text = "ФАЙЛ НЕ ОТКРЫТ";
            else info.Text = "ОТКРЫТ ФАЙЛ: " + filename;

            info.AppendText(Environment.NewLine + "*********************************************************" + Environment.NewLine);

            if (students.Length == 0)
            {
                info.AppendText("Нет записей!" + Environment.NewLine);
                return;
            }

            int i = 1;
            foreach (Student student in students)
            {
                if (student.Deleted) continue;

                info.AppendText($"ЗАПИСЬ №{i++}" + Environment.NewLine);
                info.AppendText($"ID: {student.Id}" + Environment.NewLine);
                info.AppendText($"ФИО: {student.Name}" + Environment.NewLine);
                info.AppendText($"ГРУППА: {student.Group}" + Environment.NewLine);
                info.AppendText("---------------------------------------------------------" + Environment.NewLine);
            }
        }

        // Поиск по визуальному номеру (пропуская удаленных)
        int FindByVisibleNumber(int visibleNum)
        {
            int count = 0;
            for (int i = 0; i < students.Length; i++)
            {
                if (students[i].Deleted) continue;
                count++;
                if (count == visibleNum) return i;
            }
            return -1;
        }

        // Безопасное получение номера группы из TextBox
        bool TryGetGroup(TextBox textBox, out int groupNumber)
        {
            groupNumber = 0;
            if (textBox.Text == "") return false;
            return int.TryParse(textBox.Text.Trim(), out groupNumber);
        }

        // Добавление в файл через вспомогательный temp.bin
        bool AddToFileWithTempFile(Student newStudent)
        {
            string tempFile = "temp.bin";
            try
            {
                using (FileStream oldFile = new FileStream(filename, FileMode.Open))
                using (FileStream newFile = new FileStream(tempFile, FileMode.Create))
                {
                    BinaryFormatter bf = new BinaryFormatter();
                    while (oldFile.Position < oldFile.Length)
                    {
                        Student s = (Student)bf.Deserialize(oldFile);
                        bf.Serialize(newFile, s);
                    }
                    bf.Serialize(newFile, newStudent);
                }

                File.Delete(filename);
                File.Move(tempFile, filename);
                return true;
            }
            catch (Exception ex)
            {
                new FormWindow("Ошибка при записи: " + ex.Message).ShowDialog();
                return false;
            }
        }

        // Добавление нового студента в файл через вспомогательный файл
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (filename == "")
            {
                new FormWindow("Сначала откройте или создайте файл!").ShowDialog();
                return;
            }

            if (!TryGetGroup(textBoxGroup, out int groupNumber))
            {
                new FormWindow("Введите корректный номер группы (число)!").ShowDialog();
                return;
            }
            if (textBoxName.Text == "")
            {
                new FormWindow("Заполните ФИО!").ShowDialog();
                return;
            }

            Student newStudent = new Student(textBoxName.Text, groupNumber);

            if (radioFirst.Checked)
                Add(ref students, newStudent, 1);
            else if (radioCustom.Checked)
            {
                int pos = (int)numCustomPos.Value;
                if (pos < 1) pos = 1;
                if (pos > students.Length + 1) pos = students.Length + 1;
                Add(ref students, newStudent, pos);
            }
            else
                Add(ref students, newStudent, students.Length + 1);

            if (AddToFileWithTempFile(newStudent))
            {
                textBoxName.Clear();
                textBoxGroup.Clear();
                ShowInfo(filename, students);
            }
        }

        // Изменение данных студента в файле (по номеру или ID)
        private void btnChange_Click(object sender, EventArgs e)
        {
            if (students.Length == 0)
            {
                new FormWindow("Ни одна запись не создана!").ShowDialog();
                return;
            }

            if (!TryGetGroup(textBoxNewNumber, out int newGroupNum) || textBoxNewFio.Text == "")
            {
                new FormWindow("Заполните новые ФИО и группу (группа должна быть числом)!").ShowDialog();
                return;
            }

            int index = -1;

            if (radioChangeNum.Checked)
            {
                if (!int.TryParse(textBoxChangeNum.Text, out int visibleNum) || visibleNum < 1)
                {
                    new FormWindow("Введите корректный номер!").ShowDialog();
                    return;
                }

                index = FindByVisibleNumber(visibleNum);

                if (index == -1)
                {
                    new FormWindow("Записи с таким номером нет!").ShowDialog();
                    return;
                }
            }
            else if (radioChangeId.Checked)
            {
                if (!ulong.TryParse(textBoxChangeId.Text, out ulong id))
                {
                    new FormWindow("Введите корректный ID!").ShowDialog();
                    return;
                }
                index = IdSearch(id, students);
                if (index == -1)
                {
                    new FormWindow("Записи с таким ID нет!").ShowDialog();
                    return;
                }
            }
            else
            {
                new FormWindow("Выберите способ поиска!").ShowDialog();
                return;
            }

            students[index].Name = textBoxNewFio.Text;
            students[index].Group = newGroupNum;

            WriteFile(filename, students);

            textBoxChangeNum.Clear();
            textBoxChangeId.Clear();
            textBoxNewFio.Clear();
            textBoxNewNumber.Clear();
            ShowInfo(filename, students);
        }

        // Удаление студента из файла (с пометкой и очисткой файла)
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (students.Length == 0)
            {
                new FormWindow("Ни одна запись не создана!").ShowDialog();
                return;
            }

            int indexToDelete = -1;

            if (radioDelNum.Checked)
            {
                if (!int.TryParse(textBoxDelNum.Text, out int visibleNum) || visibleNum < 1)
                {
                    new FormWindow("Введите корректный номер!").ShowDialog();
                    return;
                }

                indexToDelete = FindByVisibleNumber(visibleNum);

                if (indexToDelete == -1)
                {
                    new FormWindow("Записи с данным номером не существует!").ShowDialog();
                    return;
                }
            }
            else if (radioDelId.Checked)
            {
                if (!ulong.TryParse(textBoxDelId.Text, out ulong id))
                {
                    new FormWindow("Введите корректный ID!").ShowDialog();
                    return;
                }
                indexToDelete = IdSearch(id, students);
                if (indexToDelete == -1)
                {
                    new FormWindow("Записи с данным ID не существует!").ShowDialog();
                    return;
                }
            }
            else
            {
                new FormWindow("Выберите способ удаления!").ShowDialog();
                return;
            }

            students[indexToDelete].Deleted = true;

            int deletedCount = 0;
            foreach (Student s in students) if (s.Deleted) deletedCount++;

            if (deletedCount > students.Length / 2)
            {
                for (int i = students.Length - 1; i >= 0; i--)
                {
                    if (students[i].Deleted) Remove(ref students, i);
                }

                WriteFile(filename, students);
                new FormWindow("Удалено больше половины. Файл очищен!").ShowDialog();
            }
            else
            {
                WriteFile(filename, students);
            }

            textBoxDelId.Clear();
            textBoxDelNum.Clear();
            ShowInfo(filename, students);
        }

        // Обработка открытия файла
        private void OpenFile_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.Cancel) return;
            filename = openFileDialog1.FileName;
            students = ReadFile(ref filename);
            ShowInfo(filename, students);
        }

        // Обработка сохранения в файл
        private void SaveFile_Click(object sender, EventArgs e)
        {
            if (filename == "")
            {
                if (saveFileDialog1.ShowDialog() == DialogResult.Cancel) return;
                filename = saveFileDialog1.FileName;
            }

            WriteFile(filename, students);
            ShowInfo(filename, students);
            new FormWindow("Изменения успешно сохранены в файл!").ShowDialog();
        }

        // Создание нового файла
        private void btnCreate_Click(object sender, EventArgs e)
        {
            if (saveFileDialog1.ShowDialog() == DialogResult.Cancel) return;

            filename = saveFileDialog1.FileName;
            students = new Student[0];

            try
            {
                using (FileStream file = new FileStream(filename, FileMode.Create)) { }

                ShowInfo(filename, students);
                new FormWindow("Файл успешно создан!").ShowDialog();
            }
            catch (Exception ex)
            {
                new FormWindow("Ошибка при создании: " + ex.Message).ShowDialog();
            }
        }

        // Объединение файлов и сортировка
        private void btnMerge_Click(object sender, EventArgs e)
        {
            OpenFileDialog openDialog = new OpenFileDialog();
            openDialog.Title = "Выберите файлы групп для объединения";
            openDialog.Filter = "Файлы данных (*.bin)|*.bin|Все файлы (*.*)|*.*";
            openDialog.Multiselect = true;

            if (openDialog.ShowDialog() != DialogResult.OK) return;

            List<Student> allStudents = new List<Student>();

            foreach (string filePath in openDialog.FileNames)
            {
                string tempFilename = filePath;
                Student[] fileStudents = ReadFile(ref tempFilename);

                foreach (Student s in fileStudents)
                {
                    if (!s.Deleted)
                    {
                        allStudents.Add(s);
                    }
                }
            }

            if (allStudents.Count == 0)
            {
                new FormWindow("В выбранных файлах нет студентов!").ShowDialog();
                return;
            }

            allStudents.Sort((s1, s2) => s2.Group.CompareTo(s1.Group));

            SaveFileDialog saveDialog = new SaveFileDialog();
            saveDialog.Title = "Сохранить общий список";
            saveDialog.Filter = "Файлы данных (*.bin)|*.bin";

            if (saveDialog.ShowDialog() != DialogResult.OK) return;

            try
            {
                string newFileName = saveDialog.FileName;

                WriteFile(newFileName, allStudents.ToArray());

                filename = newFileName;
                students = allStudents.ToArray();
                ShowInfo(filename, students);

                new FormWindow($"Объединено {allStudents.Count} студентов из {openDialog.FileNames.Length} файлов!").ShowDialog();
            }
            catch (Exception ex)
            {
                new FormWindow("Ошибка при создании общего файла: " + ex.Message).ShowDialog();
            }
        }

        // Изменения радио-кнопок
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

        // Обработчики меню
        private void открытьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            btnCreate_Click(sender, e);
        }

        private void открытьToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            OpenFile_Click(sender, e);
        }

        private void сохранитьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFile_Click(sender, e);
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

        // Конструктор
        public FormFile()
        {
            InitializeComponent();
            ShowInfo(filename, students);
        }

        private void назадВМенюВыбораРежимаToolStripMenuItem_Click(object sender, EventArgs e)
        {
            goBackToSelect = true;

            foreach (Form openForm in Application.OpenForms)
            {
                if (openForm is FormSelect)
                {
                    openForm.Show();
                    this.Close();
                    return;
                }
            }

            new FormSelect().Show();
            this.Close();
        }

        private void FormFile_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!goBackToSelect && e.CloseReason == CloseReason.UserClosing)
            {
                Application.Exit();
            }
        }
    }

    [Serializable]
    class Student
    {
        public string Name;
        public int Group;
        public ulong Id;
        public bool Deleted;

        // Конструктор
        public Student(string name, int group)
        {
            Name = name;
            Group = group;
            Deleted = false;
            Id = ID();
        }

        // Возвращает ключ записи
        private ulong ID()
        {
            Random rnd = new Random();
            return (ulong)rnd.Next(1, 10000);
        }
    }
}