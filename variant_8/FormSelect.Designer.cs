namespace variant_8
{
    partial class FormSelect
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
            this.labelWork = new System.Windows.Forms.Label();
            this.btnFile = new System.Windows.Forms.Button();
            this.btnSQL = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // labelWork
            // 
            this.labelWork.AutoSize = true;
            this.labelWork.Font = new System.Drawing.Font("Montserrat", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelWork.Location = new System.Drawing.Point(140, 59);
            this.labelWork.Name = "labelWork";
            this.labelWork.Size = new System.Drawing.Size(207, 21);
            this.labelWork.TabIndex = 0;
            this.labelWork.Text = "Выберите режим работы";
            // 
            // btnFile
            // 
            this.btnFile.Font = new System.Drawing.Font("Montserrat", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnFile.Location = new System.Drawing.Point(39, 117);
            this.btnFile.Name = "btnFile";
            this.btnFile.Size = new System.Drawing.Size(187, 104);
            this.btnFile.TabIndex = 1;
            this.btnFile.Text = "Работа с типизированным файлом";
            this.btnFile.UseVisualStyleBackColor = true;
            this.btnFile.Click += new System.EventHandler(this.btnFile_Click);
            // 
            // btnSQL
            // 
            this.btnSQL.Font = new System.Drawing.Font("Montserrat", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnSQL.Location = new System.Drawing.Point(261, 117);
            this.btnSQL.Name = "btnSQL";
            this.btnSQL.Size = new System.Drawing.Size(187, 104);
            this.btnSQL.TabIndex = 2;
            this.btnSQL.Text = "Работа с базой данных (SQL Server)";
            this.btnSQL.UseVisualStyleBackColor = true;
            this.btnSQL.Click += new System.EventHandler(this.btnSQL_Click);
            // 
            // FormSelect
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(487, 279);
            this.Controls.Add(this.btnSQL);
            this.Controls.Add(this.btnFile);
            this.Controls.Add(this.labelWork);
            this.Name = "FormSelect";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Выбор работы";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labelWork;
        private System.Windows.Forms.Button btnFile;
        private System.Windows.Forms.Button btnSQL;
    }
}