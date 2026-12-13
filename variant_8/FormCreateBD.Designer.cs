namespace variant_8
{
    partial class FormCreateBD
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
            this.btnCreate = new System.Windows.Forms.Button();
            this.textBoxBDName = new System.Windows.Forms.TextBox();
            this.newNameBD = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnCreate
            // 
            this.btnCreate.Font = new System.Drawing.Font("Montserrat", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnCreate.Location = new System.Drawing.Point(178, 190);
            this.btnCreate.Name = "btnCreate";
            this.btnCreate.Size = new System.Drawing.Size(131, 35);
            this.btnCreate.TabIndex = 7;
            this.btnCreate.Text = "Создать";
            this.btnCreate.UseVisualStyleBackColor = true;
            this.btnCreate.Click += new System.EventHandler(this.btnCreate_Click);
            // 
            // textBoxBDName
            // 
            this.textBoxBDName.Location = new System.Drawing.Point(191, 119);
            this.textBoxBDName.Name = "textBoxBDName";
            this.textBoxBDName.Size = new System.Drawing.Size(105, 20);
            this.textBoxBDName.TabIndex = 6;
            // 
            // newNameBD
            // 
            this.newNameBD.AutoSize = true;
            this.newNameBD.Font = new System.Drawing.Font("Montserrat", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.newNameBD.Location = new System.Drawing.Point(143, 53);
            this.newNameBD.Name = "newNameBD";
            this.newNameBD.Size = new System.Drawing.Size(200, 22);
            this.newNameBD.TabIndex = 5;
            this.newNameBD.Text = "Введите имя новой бд";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(320, 126);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(0, 13);
            this.label1.TabIndex = 4;
            // 
            // FormCreateBD
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(487, 279);
            this.Controls.Add(this.btnCreate);
            this.Controls.Add(this.textBoxBDName);
            this.Controls.Add(this.newNameBD);
            this.Controls.Add(this.label1);
            this.Name = "FormCreateBD";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Создание БД";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnCreate;
        private System.Windows.Forms.TextBox textBoxBDName;
        private System.Windows.Forms.Label newNameBD;
        private System.Windows.Forms.Label label1;
    }
}