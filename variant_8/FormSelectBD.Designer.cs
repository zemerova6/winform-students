namespace variant_8
{
    partial class FormSelectBD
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
            this.btnPodkl = new System.Windows.Forms.Button();
            this.selectBD = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.comboBoxBD = new System.Windows.Forms.ComboBox();
            this.SuspendLayout();
            // 
            // btnPodkl
            // 
            this.btnPodkl.Font = new System.Drawing.Font("Montserrat", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnPodkl.Location = new System.Drawing.Point(164, 191);
            this.btnPodkl.Name = "btnPodkl";
            this.btnPodkl.Size = new System.Drawing.Size(159, 35);
            this.btnPodkl.TabIndex = 11;
            this.btnPodkl.Text = "Подключиться";
            this.btnPodkl.UseVisualStyleBackColor = true;
            this.btnPodkl.Click += new System.EventHandler(this.btnPodkl_Click);
            // 
            // selectBD
            // 
            this.selectBD.AutoSize = true;
            this.selectBD.Font = new System.Drawing.Font("Montserrat", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.selectBD.Location = new System.Drawing.Point(181, 56);
            this.selectBD.Name = "selectBD";
            this.selectBD.Size = new System.Drawing.Size(125, 22);
            this.selectBD.TabIndex = 9;
            this.selectBD.Text = "Выберите БД";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(320, 126);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(0, 13);
            this.label1.TabIndex = 8;
            // 
            // comboBoxBD
            // 
            this.comboBoxBD.FormattingEnabled = true;
            this.comboBoxBD.Location = new System.Drawing.Point(183, 118);
            this.comboBoxBD.Name = "comboBoxBD";
            this.comboBoxBD.Size = new System.Drawing.Size(121, 21);
            this.comboBoxBD.TabIndex = 12;
            // 
            // FormSelectBD
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(487, 279);
            this.Controls.Add(this.comboBoxBD);
            this.Controls.Add(this.btnPodkl);
            this.Controls.Add(this.selectBD);
            this.Controls.Add(this.label1);
            this.Name = "FormSelectBD";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Выбор БД";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnPodkl;
        private System.Windows.Forms.Label selectBD;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox comboBoxBD;
    }
}