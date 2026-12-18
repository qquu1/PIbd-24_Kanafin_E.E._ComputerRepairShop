namespace ComputerRepairShop.Forms.Reports
{
    partial class FormWordReport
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
            this.groupBoxEntities = new System.Windows.Forms.GroupBox();
            this.checkBoxEmployees = new System.Windows.Forms.CheckBox();
            this.checkBoxDevices = new System.Windows.Forms.CheckBox();
            this.checkBoxClients = new System.Windows.Forms.CheckBox();
            this.buttonGenerate = new System.Windows.Forms.Button();
            this.groupBoxEntities.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBoxEntities
            // 
            this.groupBoxEntities.Controls.Add(this.checkBoxEmployees);
            this.groupBoxEntities.Controls.Add(this.checkBoxDevices);
            this.groupBoxEntities.Controls.Add(this.checkBoxClients);
            this.groupBoxEntities.Location = new System.Drawing.Point(12, 12);
            this.groupBoxEntities.Name = "groupBoxEntities";
            this.groupBoxEntities.Size = new System.Drawing.Size(260, 130);
            this.groupBoxEntities.TabIndex = 0;
            this.groupBoxEntities.TabStop = false;
            this.groupBoxEntities.Text = "Выберите справочники";
            // 
            // checkBoxEmployees
            // 
            this.checkBoxEmployees.AutoSize = true;
            this.checkBoxEmployees.Location = new System.Drawing.Point(20, 90);
            this.checkBoxEmployees.Name = "checkBoxEmployees";
            this.checkBoxEmployees.Size = new System.Drawing.Size(94, 19);
            this.checkBoxEmployees.TabIndex = 2;
            this.checkBoxEmployees.Text = "Сотрудники";
            this.checkBoxEmployees.UseVisualStyleBackColor = true;
            // 
            // checkBoxDevices
            // 
            this.checkBoxDevices.AutoSize = true;
            this.checkBoxDevices.Location = new System.Drawing.Point(20, 60);
            this.checkBoxDevices.Name = "checkBoxDevices";
            this.checkBoxDevices.Size = new System.Drawing.Size(88, 19);
            this.checkBoxDevices.TabIndex = 1;
            this.checkBoxDevices.Text = "Устройства";
            this.checkBoxDevices.UseVisualStyleBackColor = true;
            // 
            // checkBoxClients
            // 
            this.checkBoxClients.AutoSize = true;
            this.checkBoxClients.Location = new System.Drawing.Point(20, 30);
            this.checkBoxClients.Name = "checkBoxClients";
            this.checkBoxClients.Size = new System.Drawing.Size(73, 19);
            this.checkBoxClients.TabIndex = 0;
            this.checkBoxClients.Text = "Клиенты";
            this.checkBoxClients.UseVisualStyleBackColor = true;
            // 
            // buttonGenerate
            // 
            this.buttonGenerate.Location = new System.Drawing.Point(12, 160);
            this.buttonGenerate.Name = "buttonGenerate";
            this.buttonGenerate.Size = new System.Drawing.Size(260, 40);
            this.buttonGenerate.TabIndex = 1;
            this.buttonGenerate.Text = "Сформировать отчет";
            this.buttonGenerate.UseVisualStyleBackColor = true;
            this.buttonGenerate.Click += new System.EventHandler(this.buttonGenerate_Click);
            // 
            // FormWordReport
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(284, 211);
            this.Controls.Add(this.buttonGenerate);
            this.Controls.Add(this.groupBoxEntities);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormWordReport";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Экспорт справочников в Word";
            this.groupBoxEntities.ResumeLayout(false);
            this.groupBoxEntities.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.GroupBox groupBoxEntities;
        private System.Windows.Forms.CheckBox checkBoxEmployees;
        private System.Windows.Forms.CheckBox checkBoxDevices;
        private System.Windows.Forms.CheckBox checkBoxClients;
        private System.Windows.Forms.Button buttonGenerate;
    }
}