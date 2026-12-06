namespace WindowsFormsApp1
{
    partial class Calculator
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.Complete = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.widthMaterial = new System.Windows.Forms.TextBox();
            this.results = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lengthMaterial = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.lengthFloor = new System.Windows.Forms.TextBox();
            this.widthFloor = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // Complete
            // 
            this.Complete.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.Complete.Cursor = System.Windows.Forms.Cursors.Default;
            this.Complete.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Complete.ForeColor = System.Drawing.SystemColors.ControlLight;
            this.Complete.Location = new System.Drawing.Point(21, 445);
            this.Complete.Name = "Complete";
            this.Complete.Size = new System.Drawing.Size(385, 214);
            this.Complete.TabIndex = 0;
            this.Complete.Text = "Рассчитать";
            this.Complete.UseVisualStyleBackColor = false;
            this.Complete.Click += new System.EventHandler(this.button1_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(16, 53);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(545, 25);
            this.label1.TabIndex = 1;
            this.label1.Text = "Введите размер строительного материала(в метрах)";
            // 
            // widthMaterial
            // 
            this.widthMaterial.BackColor = System.Drawing.SystemColors.Window;
            this.widthMaterial.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.widthMaterial.Location = new System.Drawing.Point(603, 52);
            this.widthMaterial.Multiline = true;
            this.widthMaterial.Name = "widthMaterial";
            this.widthMaterial.Size = new System.Drawing.Size(193, 25);
            this.widthMaterial.TabIndex = 2;
            // 
            // results
            // 
            this.results.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.results.Location = new System.Drawing.Point(779, 445);
            this.results.Multiline = true;
            this.results.Name = "results";
            this.results.ReadOnly = true;
            this.results.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.results.Size = new System.Drawing.Size(440, 214);
            this.results.TabIndex = 5;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label3.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label3.Location = new System.Drawing.Point(906, 405);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(182, 37);
            this.label3.TabIndex = 6;
            this.label3.Text = "Результаты";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label4.Location = new System.Drawing.Point(650, 24);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(90, 25);
            this.label4.TabIndex = 7;
            this.label4.Text = "Ширина";
            // 
            // lengthMaterial
            // 
            this.lengthMaterial.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lengthMaterial.Location = new System.Drawing.Point(843, 52);
            this.lengthMaterial.Multiline = true;
            this.lengthMaterial.Name = "lengthMaterial";
            this.lengthMaterial.Size = new System.Drawing.Size(193, 26);
            this.lengthMaterial.TabIndex = 8;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label5.Location = new System.Drawing.Point(908, 24);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(76, 25);
            this.label5.TabIndex = 10;
            this.label5.Text = "Длина";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label6.Location = new System.Drawing.Point(650, 127);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(90, 25);
            this.label6.TabIndex = 12;
            this.label6.Text = "Ширина";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label7.Location = new System.Drawing.Point(908, 127);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(76, 25);
            this.label7.TabIndex = 13;
            this.label7.Text = "Длина";
            // 
            // lengthFloor
            // 
            this.lengthFloor.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lengthFloor.Location = new System.Drawing.Point(843, 155);
            this.lengthFloor.Multiline = true;
            this.lengthFloor.Name = "lengthFloor";
            this.lengthFloor.Size = new System.Drawing.Size(193, 29);
            this.lengthFloor.TabIndex = 11;
            // 
            // widthFloor
            // 
            this.widthFloor.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.widthFloor.Location = new System.Drawing.Point(603, 157);
            this.widthFloor.Multiline = true;
            this.widthFloor.Name = "widthFloor";
            this.widthFloor.Size = new System.Drawing.Size(193, 27);
            this.widthFloor.TabIndex = 4;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label8.Location = new System.Drawing.Point(16, 154);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(371, 25);
            this.label8.TabIndex = 14;
            this.label8.Text = "Введите размер комнаты(в метрах)";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1241, 688);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.lengthFloor);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.lengthMaterial);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.results);
            this.Controls.Add(this.widthFloor);
            this.Controls.Add(this.widthMaterial);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.Complete);
            this.Name = "Form1";
            this.Text = "Калькулятор строительных материалов";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button Complete;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox widthMaterial;
        private System.Windows.Forms.TextBox results;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox lengthMaterial;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox lengthFloor;
        private System.Windows.Forms.TextBox widthFloor;
        private System.Windows.Forms.Label label8;
    }
}

