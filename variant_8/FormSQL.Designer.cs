namespace variant_8
{
    partial class FormSQL
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.создатьБДToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.подключитьБДToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.действияToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.выборГруппыToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.группа101ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.группа102ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.группа103ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.добавитьСтудентаToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.изменитьЗаписьToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.удалитьСтудентаToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.объединитьИОтсортироватьToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.назадВМенюВыбораToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.btnMerge = new System.Windows.Forms.Button();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.radioChangeId = new System.Windows.Forms.RadioButton();
            this.radioChangeNum = new System.Windows.Forms.RadioButton();
            this.textBoxChangeNum = new System.Windows.Forms.TextBox();
            this.btnChange = new System.Windows.Forms.Button();
            this.textBoxChangeId = new System.Windows.Forms.TextBox();
            this.textBoxNewNumber = new System.Windows.Forms.TextBox();
            this.newFio = new System.Windows.Forms.Label();
            this.newNumber = new System.Windows.Forms.Label();
            this.textBoxNewFio = new System.Windows.Forms.TextBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btnDelete = new System.Windows.Forms.Button();
            this.radioDelId = new System.Windows.Forms.RadioButton();
            this.radioDelNum = new System.Windows.Forms.RadioButton();
            this.textBoxDelId = new System.Windows.Forms.TextBox();
            this.textBoxDelNum = new System.Windows.Forms.TextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.textBoxGroup = new System.Windows.Forms.TextBox();
            this.radioFirst = new System.Windows.Forms.RadioButton();
            this.radioLast = new System.Windows.Forms.RadioButton();
            this.radioCustom = new System.Windows.Forms.RadioButton();
            this.numCustomPos = new System.Windows.Forms.NumericUpDown();
            this.btnAdd = new System.Windows.Forms.Button();
            this.textBoxName = new System.Windows.Forms.TextBox();
            this.fio = new System.Windows.Forms.Label();
            this.number = new System.Windows.Forms.Label();
            this.btnCreate = new System.Windows.Forms.Button();
            this.SaveFile = new System.Windows.Forms.Button();
            this.OpenFile = new System.Windows.Forms.Button();
            this.btnCreateBD = new System.Windows.Forms.Button();
            this.selectBD = new System.Windows.Forms.Button();
            this.btnExcel = new System.Windows.Forms.Button();
            this.btnPDF = new System.Windows.Forms.Button();
            this.btnOpenAll = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.menuStrip1.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numCustomPos)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(12, 40);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(459, 622);
            this.dataGridView1.TabIndex = 0;
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.создатьБДToolStripMenuItem,
            this.подключитьБДToolStripMenuItem,
            this.действияToolStripMenuItem,
            this.назадВМенюВыбораToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(987, 24);
            this.menuStrip1.TabIndex = 1;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // создатьБДToolStripMenuItem
            // 
            this.создатьБДToolStripMenuItem.Name = "создатьБДToolStripMenuItem";
            this.создатьБДToolStripMenuItem.Size = new System.Drawing.Size(80, 20);
            this.создатьБДToolStripMenuItem.Text = "Создать БД";
            this.создатьБДToolStripMenuItem.Click += new System.EventHandler(this.создатьБДToolStripMenuItem_Click);
            // 
            // подключитьБДToolStripMenuItem
            // 
            this.подключитьБДToolStripMenuItem.Name = "подключитьБДToolStripMenuItem";
            this.подключитьБДToolStripMenuItem.Size = new System.Drawing.Size(107, 20);
            this.подключитьБДToolStripMenuItem.Text = "Подключить БД";
            this.подключитьБДToolStripMenuItem.Click += new System.EventHandler(this.подключитьБДToolStripMenuItem_Click);
            // 
            // действияToolStripMenuItem
            // 
            this.действияToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.выборГруппыToolStripMenuItem,
            this.добавитьСтудентаToolStripMenuItem,
            this.изменитьЗаписьToolStripMenuItem,
            this.удалитьСтудентаToolStripMenuItem,
            this.объединитьИОтсортироватьToolStripMenuItem});
            this.действияToolStripMenuItem.Name = "действияToolStripMenuItem";
            this.действияToolStripMenuItem.Size = new System.Drawing.Size(70, 20);
            this.действияToolStripMenuItem.Text = "Действия";
            // 
            // выборГруппыToolStripMenuItem
            // 
            this.выборГруппыToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.группа101ToolStripMenuItem,
            this.группа102ToolStripMenuItem,
            this.группа103ToolStripMenuItem});
            this.выборГруппыToolStripMenuItem.Name = "выборГруппыToolStripMenuItem";
            this.выборГруппыToolStripMenuItem.Size = new System.Drawing.Size(235, 22);
            this.выборГруппыToolStripMenuItem.Text = "Выбор группы";
            // 
            // группа101ToolStripMenuItem
            // 
            this.группа101ToolStripMenuItem.Name = "группа101ToolStripMenuItem";
            this.группа101ToolStripMenuItem.Size = new System.Drawing.Size(133, 22);
            this.группа101ToolStripMenuItem.Text = "группа 101";
            this.группа101ToolStripMenuItem.Click += new System.EventHandler(this.группа101ToolStripMenuItem_Click);
            // 
            // группа102ToolStripMenuItem
            // 
            this.группа102ToolStripMenuItem.Name = "группа102ToolStripMenuItem";
            this.группа102ToolStripMenuItem.Size = new System.Drawing.Size(133, 22);
            this.группа102ToolStripMenuItem.Text = "группа 102";
            this.группа102ToolStripMenuItem.Click += new System.EventHandler(this.группа102ToolStripMenuItem_Click);
            // 
            // группа103ToolStripMenuItem
            // 
            this.группа103ToolStripMenuItem.Name = "группа103ToolStripMenuItem";
            this.группа103ToolStripMenuItem.Size = new System.Drawing.Size(133, 22);
            this.группа103ToolStripMenuItem.Text = "группа 103";
            this.группа103ToolStripMenuItem.Click += new System.EventHandler(this.группа103ToolStripMenuItem_Click);
            // 
            // добавитьСтудентаToolStripMenuItem
            // 
            this.добавитьСтудентаToolStripMenuItem.Name = "добавитьСтудентаToolStripMenuItem";
            this.добавитьСтудентаToolStripMenuItem.Size = new System.Drawing.Size(235, 22);
            this.добавитьСтудентаToolStripMenuItem.Text = "Добавить студента";
            this.добавитьСтудентаToolStripMenuItem.Click += new System.EventHandler(this.добавитьСтудентаToolStripMenuItem_Click);
            // 
            // изменитьЗаписьToolStripMenuItem
            // 
            this.изменитьЗаписьToolStripMenuItem.Name = "изменитьЗаписьToolStripMenuItem";
            this.изменитьЗаписьToolStripMenuItem.Size = new System.Drawing.Size(235, 22);
            this.изменитьЗаписьToolStripMenuItem.Text = "Изменить запись";
            this.изменитьЗаписьToolStripMenuItem.Click += new System.EventHandler(this.изменитьЗаписьToolStripMenuItem_Click);
            // 
            // удалитьСтудентаToolStripMenuItem
            // 
            this.удалитьСтудентаToolStripMenuItem.Name = "удалитьСтудентаToolStripMenuItem";
            this.удалитьСтудентаToolStripMenuItem.Size = new System.Drawing.Size(235, 22);
            this.удалитьСтудентаToolStripMenuItem.Text = "Удалить студента";
            this.удалитьСтудентаToolStripMenuItem.Click += new System.EventHandler(this.удалитьСтудентаToolStripMenuItem_Click);
            // 
            // объединитьИОтсортироватьToolStripMenuItem
            // 
            this.объединитьИОтсортироватьToolStripMenuItem.Name = "объединитьИОтсортироватьToolStripMenuItem";
            this.объединитьИОтсортироватьToolStripMenuItem.Size = new System.Drawing.Size(235, 22);
            this.объединитьИОтсортироватьToolStripMenuItem.Text = "Объединить и отсортировать";
            this.объединитьИОтсортироватьToolStripMenuItem.Click += new System.EventHandler(this.объединитьИОтсортироватьToolStripMenuItem_Click);
            // 
            // назадВМенюВыбораToolStripMenuItem
            // 
            this.назадВМенюВыбораToolStripMenuItem.Name = "назадВМенюВыбораToolStripMenuItem";
            this.назадВМенюВыбораToolStripMenuItem.Size = new System.Drawing.Size(187, 20);
            this.назадВМенюВыбораToolStripMenuItem.Text = "Назад в меню выбора режима";
            this.назадВМенюВыбораToolStripMenuItem.Click += new System.EventHandler(this.назадВМенюВыбораToolStripMenuItem_Click);
            // 
            // btnMerge
            // 
            this.btnMerge.Font = new System.Drawing.Font("Montserrat", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnMerge.Location = new System.Drawing.Point(753, 368);
            this.btnMerge.Name = "btnMerge";
            this.btnMerge.Size = new System.Drawing.Size(222, 71);
            this.btnMerge.TabIndex = 40;
            this.btnMerge.Text = "Объединить файлы и отсортировать";
            this.btnMerge.UseVisualStyleBackColor = true;
            this.btnMerge.Click += new System.EventHandler(this.btnMerge_Click);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.radioChangeId);
            this.groupBox3.Controls.Add(this.radioChangeNum);
            this.groupBox3.Controls.Add(this.textBoxChangeNum);
            this.groupBox3.Controls.Add(this.btnChange);
            this.groupBox3.Controls.Add(this.textBoxChangeId);
            this.groupBox3.Controls.Add(this.textBoxNewNumber);
            this.groupBox3.Controls.Add(this.newFio);
            this.groupBox3.Controls.Add(this.newNumber);
            this.groupBox3.Controls.Add(this.textBoxNewFio);
            this.groupBox3.Font = new System.Drawing.Font("Montserrat", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.groupBox3.Location = new System.Drawing.Point(494, 414);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(240, 205);
            this.groupBox3.TabIndex = 38;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Изменение записи";
            // 
            // radioChangeId
            // 
            this.radioChangeId.AutoSize = true;
            this.radioChangeId.Font = new System.Drawing.Font("Montserrat", 9.749999F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.radioChangeId.Location = new System.Drawing.Point(11, 56);
            this.radioChangeId.Name = "radioChangeId";
            this.radioChangeId.Size = new System.Drawing.Size(131, 22);
            this.radioChangeId.TabIndex = 22;
            this.radioChangeId.Text = "Изменить по ID";
            this.radioChangeId.UseVisualStyleBackColor = true;
            this.radioChangeId.CheckedChanged += new System.EventHandler(this.radioChangeId_CheckedChanged);
            // 
            // radioChangeNum
            // 
            this.radioChangeNum.AutoSize = true;
            this.radioChangeNum.Checked = true;
            this.radioChangeNum.Font = new System.Drawing.Font("Montserrat", 9.749999F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.radioChangeNum.Location = new System.Drawing.Point(11, 28);
            this.radioChangeNum.Name = "radioChangeNum";
            this.radioChangeNum.Size = new System.Drawing.Size(167, 22);
            this.radioChangeNum.TabIndex = 21;
            this.radioChangeNum.TabStop = true;
            this.radioChangeNum.Text = "Изменить по номеру";
            this.radioChangeNum.UseVisualStyleBackColor = true;
            this.radioChangeNum.CheckedChanged += new System.EventHandler(this.radioChangeNum_CheckedChanged);
            // 
            // textBoxChangeNum
            // 
            this.textBoxChangeNum.Font = new System.Drawing.Font("Montserrat", 8.249999F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.textBoxChangeNum.Location = new System.Drawing.Point(184, 29);
            this.textBoxChangeNum.Name = "textBoxChangeNum";
            this.textBoxChangeNum.Size = new System.Drawing.Size(48, 21);
            this.textBoxChangeNum.TabIndex = 23;
            this.textBoxChangeNum.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // btnChange
            // 
            this.btnChange.Font = new System.Drawing.Font("Montserrat", 9.749999F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnChange.Location = new System.Drawing.Point(68, 158);
            this.btnChange.Name = "btnChange";
            this.btnChange.Size = new System.Drawing.Size(104, 36);
            this.btnChange.TabIndex = 29;
            this.btnChange.Text = "Изменить";
            this.btnChange.UseVisualStyleBackColor = true;
            this.btnChange.Click += new System.EventHandler(this.btnChange_Click);
            // 
            // textBoxChangeId
            // 
            this.textBoxChangeId.Font = new System.Drawing.Font("Montserrat", 8.249999F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.textBoxChangeId.Location = new System.Drawing.Point(148, 56);
            this.textBoxChangeId.Name = "textBoxChangeId";
            this.textBoxChangeId.Size = new System.Drawing.Size(84, 21);
            this.textBoxChangeId.TabIndex = 24;
            this.textBoxChangeId.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // textBoxNewNumber
            // 
            this.textBoxNewNumber.Font = new System.Drawing.Font("Montserrat", 8.249999F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.textBoxNewNumber.Location = new System.Drawing.Point(106, 121);
            this.textBoxNewNumber.Name = "textBoxNewNumber";
            this.textBoxNewNumber.Size = new System.Drawing.Size(126, 21);
            this.textBoxNewNumber.TabIndex = 28;
            this.textBoxNewNumber.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // newFio
            // 
            this.newFio.AutoSize = true;
            this.newFio.Font = new System.Drawing.Font("Montserrat", 8.249999F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.newFio.Location = new System.Drawing.Point(8, 90);
            this.newFio.Name = "newFio";
            this.newFio.Size = new System.Drawing.Size(35, 15);
            this.newFio.TabIndex = 25;
            this.newFio.Text = "ФИО";
            // 
            // newNumber
            // 
            this.newNumber.AutoSize = true;
            this.newNumber.Font = new System.Drawing.Font("Montserrat", 8.249999F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.newNumber.Location = new System.Drawing.Point(8, 124);
            this.newNumber.Name = "newNumber";
            this.newNumber.Size = new System.Drawing.Size(92, 15);
            this.newNumber.TabIndex = 27;
            this.newNumber.Text = "Номер группы";
            // 
            // textBoxNewFio
            // 
            this.textBoxNewFio.Font = new System.Drawing.Font("Montserrat", 8.249999F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.textBoxNewFio.Location = new System.Drawing.Point(49, 87);
            this.textBoxNewFio.Name = "textBoxNewFio";
            this.textBoxNewFio.Size = new System.Drawing.Size(183, 21);
            this.textBoxNewFio.TabIndex = 26;
            this.textBoxNewFio.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.btnDelete);
            this.groupBox2.Controls.Add(this.radioDelId);
            this.groupBox2.Controls.Add(this.radioDelNum);
            this.groupBox2.Controls.Add(this.textBoxDelId);
            this.groupBox2.Controls.Add(this.textBoxDelNum);
            this.groupBox2.Font = new System.Drawing.Font("Montserrat", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.groupBox2.Location = new System.Drawing.Point(753, 503);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(222, 159);
            this.groupBox2.TabIndex = 39;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Удаление студентов";
            // 
            // btnDelete
            // 
            this.btnDelete.Font = new System.Drawing.Font("Montserrat", 9.749999F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnDelete.Location = new System.Drawing.Point(59, 112);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(104, 36);
            this.btnDelete.TabIndex = 19;
            this.btnDelete.Text = "Удалить";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // radioDelId
            // 
            this.radioDelId.AutoSize = true;
            this.radioDelId.Checked = true;
            this.radioDelId.Font = new System.Drawing.Font("Montserrat", 9.749999F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.radioDelId.Location = new System.Drawing.Point(15, 41);
            this.radioDelId.Name = "radioDelId";
            this.radioDelId.Size = new System.Drawing.Size(119, 22);
            this.radioDelId.TabIndex = 15;
            this.radioDelId.TabStop = true;
            this.radioDelId.Text = "Удалить по ID";
            this.radioDelId.UseVisualStyleBackColor = true;
            // 
            // radioDelNum
            // 
            this.radioDelNum.AutoSize = true;
            this.radioDelNum.Font = new System.Drawing.Font("Montserrat", 9.749999F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.radioDelNum.Location = new System.Drawing.Point(15, 69);
            this.radioDelNum.Name = "radioDelNum";
            this.radioDelNum.Size = new System.Drawing.Size(155, 22);
            this.radioDelNum.TabIndex = 16;
            this.radioDelNum.Text = "Удалить по номеру";
            this.radioDelNum.UseVisualStyleBackColor = true;
            // 
            // textBoxDelId
            // 
            this.textBoxDelId.Font = new System.Drawing.Font("Montserrat", 8.249999F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.textBoxDelId.Location = new System.Drawing.Point(140, 41);
            this.textBoxDelId.Name = "textBoxDelId";
            this.textBoxDelId.Size = new System.Drawing.Size(68, 21);
            this.textBoxDelId.TabIndex = 17;
            this.textBoxDelId.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // textBoxDelNum
            // 
            this.textBoxDelNum.Font = new System.Drawing.Font("Montserrat", 8.249999F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.textBoxDelNum.Location = new System.Drawing.Point(170, 70);
            this.textBoxDelNum.Name = "textBoxDelNum";
            this.textBoxDelNum.Size = new System.Drawing.Size(38, 21);
            this.textBoxDelNum.TabIndex = 18;
            this.textBoxDelNum.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.textBoxGroup);
            this.groupBox1.Controls.Add(this.radioFirst);
            this.groupBox1.Controls.Add(this.radioLast);
            this.groupBox1.Controls.Add(this.radioCustom);
            this.groupBox1.Controls.Add(this.numCustomPos);
            this.groupBox1.Controls.Add(this.btnAdd);
            this.groupBox1.Controls.Add(this.textBoxName);
            this.groupBox1.Controls.Add(this.fio);
            this.groupBox1.Controls.Add(this.number);
            this.groupBox1.Font = new System.Drawing.Font("Montserrat", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.groupBox1.Location = new System.Drawing.Point(494, 208);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(240, 200);
            this.groupBox1.TabIndex = 37;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Добавление студентов";
            // 
            // textBoxGroup
            // 
            this.textBoxGroup.Font = new System.Drawing.Font("Montserrat", 8.249999F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.textBoxGroup.Location = new System.Drawing.Point(140, 64);
            this.textBoxGroup.Name = "textBoxGroup";
            this.textBoxGroup.Size = new System.Drawing.Size(82, 21);
            this.textBoxGroup.TabIndex = 10;
            this.textBoxGroup.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // radioFirst
            // 
            this.radioFirst.AutoSize = true;
            this.radioFirst.Checked = true;
            this.radioFirst.Font = new System.Drawing.Font("Montserrat", 9.749999F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.radioFirst.Location = new System.Drawing.Point(22, 91);
            this.radioFirst.Name = "radioFirst";
            this.radioFirst.Size = new System.Drawing.Size(88, 22);
            this.radioFirst.TabIndex = 4;
            this.radioFirst.TabStop = true;
            this.radioFirst.Text = "В начало";
            this.radioFirst.UseVisualStyleBackColor = true;
            this.radioFirst.CheckedChanged += new System.EventHandler(this.radioFirst_CheckedChanged);
            // 
            // radioLast
            // 
            this.radioLast.AutoSize = true;
            this.radioLast.Font = new System.Drawing.Font("Montserrat", 9.749999F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.radioLast.Location = new System.Drawing.Point(141, 91);
            this.radioLast.Name = "radioLast";
            this.radioLast.Size = new System.Drawing.Size(81, 22);
            this.radioLast.TabIndex = 5;
            this.radioLast.Text = "В конец";
            this.radioLast.UseVisualStyleBackColor = true;
            this.radioLast.CheckedChanged += new System.EventHandler(this.radioLast_CheckedChanged);
            // 
            // radioCustom
            // 
            this.radioCustom.AutoSize = true;
            this.radioCustom.Font = new System.Drawing.Font("Montserrat", 9.749999F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.radioCustom.Location = new System.Drawing.Point(22, 119);
            this.radioCustom.Name = "radioCustom";
            this.radioCustom.Size = new System.Drawing.Size(113, 22);
            this.radioCustom.TabIndex = 6;
            this.radioCustom.Text = "На позицию:";
            this.radioCustom.UseVisualStyleBackColor = true;
            this.radioCustom.CheckedChanged += new System.EventHandler(this.radioCustom_CheckedChanged);
            // 
            // numCustomPos
            // 
            this.numCustomPos.Enabled = false;
            this.numCustomPos.Font = new System.Drawing.Font("Montserrat", 8.999999F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.numCustomPos.Location = new System.Drawing.Point(161, 119);
            this.numCustomPos.Name = "numCustomPos";
            this.numCustomPos.Size = new System.Drawing.Size(61, 22);
            this.numCustomPos.TabIndex = 7;
            this.numCustomPos.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // btnAdd
            // 
            this.btnAdd.Font = new System.Drawing.Font("Montserrat", 9.749999F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnAdd.Location = new System.Drawing.Point(68, 158);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(104, 36);
            this.btnAdd.TabIndex = 8;
            this.btnAdd.Text = "Добавить";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // textBoxName
            // 
            this.textBoxName.Font = new System.Drawing.Font("Montserrat", 8.249999F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.textBoxName.Location = new System.Drawing.Point(70, 37);
            this.textBoxName.Name = "textBoxName";
            this.textBoxName.Size = new System.Drawing.Size(152, 21);
            this.textBoxName.TabIndex = 9;
            this.textBoxName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // fio
            // 
            this.fio.AutoSize = true;
            this.fio.Font = new System.Drawing.Font("Montserrat", 8.249999F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.fio.Location = new System.Drawing.Point(19, 41);
            this.fio.Name = "fio";
            this.fio.Size = new System.Drawing.Size(35, 15);
            this.fio.TabIndex = 12;
            this.fio.Text = "ФИО";
            // 
            // number
            // 
            this.number.AutoSize = true;
            this.number.Font = new System.Drawing.Font("Montserrat", 8.249999F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.number.Location = new System.Drawing.Point(19, 68);
            this.number.Name = "number";
            this.number.Size = new System.Drawing.Size(92, 15);
            this.number.TabIndex = 13;
            this.number.Text = "Номер группы";
            // 
            // btnCreate
            // 
            this.btnCreate.Font = new System.Drawing.Font("Montserrat", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnCreate.Location = new System.Drawing.Point(753, 191);
            this.btnCreate.Name = "btnCreate";
            this.btnCreate.Size = new System.Drawing.Size(222, 44);
            this.btnCreate.TabIndex = 36;
            this.btnCreate.Text = "Группа 101";
            this.btnCreate.UseVisualStyleBackColor = true;
            this.btnCreate.Click += new System.EventHandler(this.btn101_Click);
            // 
            // SaveFile
            // 
            this.SaveFile.Font = new System.Drawing.Font("Montserrat", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.SaveFile.Location = new System.Drawing.Point(753, 297);
            this.SaveFile.Name = "SaveFile";
            this.SaveFile.Size = new System.Drawing.Size(222, 44);
            this.SaveFile.TabIndex = 35;
            this.SaveFile.Text = "Группа 103";
            this.SaveFile.UseVisualStyleBackColor = true;
            this.SaveFile.Click += new System.EventHandler(this.btn103_Click);
            // 
            // OpenFile
            // 
            this.OpenFile.Font = new System.Drawing.Font("Montserrat", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.OpenFile.Location = new System.Drawing.Point(753, 243);
            this.OpenFile.Name = "OpenFile";
            this.OpenFile.Size = new System.Drawing.Size(222, 44);
            this.OpenFile.TabIndex = 34;
            this.OpenFile.Text = "Группа 102";
            this.OpenFile.UseVisualStyleBackColor = true;
            this.OpenFile.Click += new System.EventHandler(this.btn102_Click);
            // 
            // btnCreateBD
            // 
            this.btnCreateBD.Font = new System.Drawing.Font("Montserrat", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnCreateBD.Location = new System.Drawing.Point(494, 40);
            this.btnCreateBD.Name = "btnCreateBD";
            this.btnCreateBD.Size = new System.Drawing.Size(240, 56);
            this.btnCreateBD.TabIndex = 41;
            this.btnCreateBD.Text = "Создать БД";
            this.btnCreateBD.UseVisualStyleBackColor = true;
            this.btnCreateBD.Click += new System.EventHandler(this.btnCreateBD_Click);
            // 
            // selectBD
            // 
            this.selectBD.Font = new System.Drawing.Font("Montserrat", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.selectBD.Location = new System.Drawing.Point(494, 102);
            this.selectBD.Name = "selectBD";
            this.selectBD.Size = new System.Drawing.Size(240, 56);
            this.selectBD.TabIndex = 42;
            this.selectBD.Text = "Выбрать БД для подключения";
            this.selectBD.UseVisualStyleBackColor = true;
            this.selectBD.Click += new System.EventHandler(this.selectBD_Click);
            // 
            // btnExcel
            // 
            this.btnExcel.Font = new System.Drawing.Font("Montserrat", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnExcel.Location = new System.Drawing.Point(753, 102);
            this.btnExcel.Name = "btnExcel";
            this.btnExcel.Size = new System.Drawing.Size(222, 56);
            this.btnExcel.TabIndex = 44;
            this.btnExcel.Text = "Выгрузить в Excel";
            this.btnExcel.UseVisualStyleBackColor = true;
            this.btnExcel.Click += new System.EventHandler(this.btnExcel_Click);
            // 
            // btnPDF
            // 
            this.btnPDF.Font = new System.Drawing.Font("Montserrat", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnPDF.Location = new System.Drawing.Point(753, 40);
            this.btnPDF.Name = "btnPDF";
            this.btnPDF.Size = new System.Drawing.Size(222, 56);
            this.btnPDF.TabIndex = 43;
            this.btnPDF.Text = "Выгрузить в PDF";
            this.btnPDF.UseVisualStyleBackColor = true;
            this.btnPDF.Click += new System.EventHandler(this.btnPDF_Click);
            // 
            // btnOpenAll
            // 
            this.btnOpenAll.Font = new System.Drawing.Font("Montserrat", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnOpenAll.Location = new System.Drawing.Point(753, 446);
            this.btnOpenAll.Name = "btnOpenAll";
            this.btnOpenAll.Size = new System.Drawing.Size(222, 51);
            this.btnOpenAll.TabIndex = 45;
            this.btnOpenAll.Text = "Открыть файл 1 курса";
            this.btnOpenAll.UseVisualStyleBackColor = true;
            this.btnOpenAll.Click += new System.EventHandler(this.btnOpenAll_Click);
            // 
            // FormSQL
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(987, 674);
            this.Controls.Add(this.btnOpenAll);
            this.Controls.Add(this.btnExcel);
            this.Controls.Add(this.btnPDF);
            this.Controls.Add(this.selectBD);
            this.Controls.Add(this.btnCreateBD);
            this.Controls.Add(this.btnMerge);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.btnCreate);
            this.Controls.Add(this.SaveFile);
            this.Controls.Add(this.OpenFile);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "FormSQL";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Студенты 1 курса (бд)";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FormSQL_FormClosing);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numCustomPos)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem действияToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem назадВМенюВыбораToolStripMenuItem;
        private System.Windows.Forms.Button btnMerge;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.RadioButton radioChangeId;
        private System.Windows.Forms.RadioButton radioChangeNum;
        private System.Windows.Forms.TextBox textBoxChangeNum;
        private System.Windows.Forms.Button btnChange;
        private System.Windows.Forms.TextBox textBoxChangeId;
        private System.Windows.Forms.TextBox textBoxNewNumber;
        private System.Windows.Forms.Label newFio;
        private System.Windows.Forms.Label newNumber;
        private System.Windows.Forms.TextBox textBoxNewFio;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.RadioButton radioDelId;
        private System.Windows.Forms.RadioButton radioDelNum;
        private System.Windows.Forms.TextBox textBoxDelId;
        private System.Windows.Forms.TextBox textBoxDelNum;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox textBoxGroup;
        private System.Windows.Forms.RadioButton radioFirst;
        private System.Windows.Forms.RadioButton radioLast;
        private System.Windows.Forms.RadioButton radioCustom;
        private System.Windows.Forms.NumericUpDown numCustomPos;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.TextBox textBoxName;
        private System.Windows.Forms.Label fio;
        private System.Windows.Forms.Label number;
        private System.Windows.Forms.Button btnCreate;
        private System.Windows.Forms.Button SaveFile;
        private System.Windows.Forms.Button OpenFile;
        private System.Windows.Forms.ToolStripMenuItem выборГруппыToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem группа101ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem группа102ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem группа103ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem объединитьИОтсортироватьToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem добавитьСтудентаToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem изменитьЗаписьToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem удалитьСтудентаToolStripMenuItem;
        private System.Windows.Forms.Button btnCreateBD;
        private System.Windows.Forms.Button selectBD;
        private System.Windows.Forms.Button btnExcel;
        private System.Windows.Forms.Button btnPDF;
        private System.Windows.Forms.ToolStripMenuItem создатьБДToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem подключитьБДToolStripMenuItem;
        private System.Windows.Forms.Button btnOpenAll;
    }
}