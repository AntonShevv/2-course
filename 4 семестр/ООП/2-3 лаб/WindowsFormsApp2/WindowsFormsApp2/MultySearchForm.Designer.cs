namespace WindowsFormsApp2
{
    partial class MultySearchForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label labelMinRooms;
        private System.Windows.Forms.TextBox textBoxMinRooms;
        private System.Windows.Forms.Label labelMaxRooms;
        private System.Windows.Forms.TextBox textBoxMaxRooms;
        private System.Windows.Forms.Label labelMinFloor;
        private System.Windows.Forms.TextBox textBoxMinFloor;
        private System.Windows.Forms.Label labelMaxFloor;
        private System.Windows.Forms.TextBox textBoxMaxFloor;
        private System.Windows.Forms.Label labelMinSquareMeters;
        private System.Windows.Forms.TextBox textBoxMinSquareMeters;
        private System.Windows.Forms.Label labelMaxSquareMeters;
        private System.Windows.Forms.TextBox textBoxMaxSquareMeters;
        private System.Windows.Forms.Label labelMaterialType;
        private System.Windows.Forms.ComboBox comboBoxMaterialType;
        private System.Windows.Forms.Button buttonSearch;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.labelMinRooms = new System.Windows.Forms.Label();
            this.textBoxMinRooms = new System.Windows.Forms.TextBox();
            this.labelMaxRooms = new System.Windows.Forms.Label();
            this.textBoxMaxRooms = new System.Windows.Forms.TextBox();
            this.labelMinFloor = new System.Windows.Forms.Label();
            this.textBoxMinFloor = new System.Windows.Forms.TextBox();
            this.labelMaxFloor = new System.Windows.Forms.Label();
            this.textBoxMaxFloor = new System.Windows.Forms.TextBox();
            this.labelMinSquareMeters = new System.Windows.Forms.Label();
            this.textBoxMinSquareMeters = new System.Windows.Forms.TextBox();
            this.labelMaxSquareMeters = new System.Windows.Forms.Label();
            this.textBoxMaxSquareMeters = new System.Windows.Forms.TextBox();
            this.labelMaterialType = new System.Windows.Forms.Label();
            this.comboBoxMaterialType = new System.Windows.Forms.ComboBox();
            this.buttonSearch = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // labelMinRooms
            // 
            this.labelMinRooms.AutoSize = true;
            this.labelMinRooms.Location = new System.Drawing.Point(27, 25);
            this.labelMinRooms.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelMinRooms.Name = "labelMinRooms";
            this.labelMinRooms.Size = new System.Drawing.Size(231, 16);
            this.labelMinRooms.TabIndex = 14;
            this.labelMinRooms.Text = "Минимальное количество комнат:";
            // 
            // textBoxMinRooms
            // 
            this.textBoxMinRooms.Location = new System.Drawing.Point(279, 21);
            this.textBoxMinRooms.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.textBoxMinRooms.Name = "textBoxMinRooms";
            this.textBoxMinRooms.Size = new System.Drawing.Size(132, 22);
            this.textBoxMinRooms.TabIndex = 13;
            // 
            // labelMaxRooms
            // 
            this.labelMaxRooms.AutoSize = true;
            this.labelMaxRooms.Location = new System.Drawing.Point(27, 62);
            this.labelMaxRooms.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelMaxRooms.Name = "labelMaxRooms";
            this.labelMaxRooms.Size = new System.Drawing.Size(237, 16);
            this.labelMaxRooms.TabIndex = 12;
            this.labelMaxRooms.Text = "Максимальное количество комнат:";
            // 
            // textBoxMaxRooms
            // 
            this.textBoxMaxRooms.Location = new System.Drawing.Point(279, 58);
            this.textBoxMaxRooms.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.textBoxMaxRooms.Name = "textBoxMaxRooms";
            this.textBoxMaxRooms.Size = new System.Drawing.Size(132, 22);
            this.textBoxMaxRooms.TabIndex = 11;
            // 
            // labelMinFloor
            // 
            this.labelMinFloor.AutoSize = true;
            this.labelMinFloor.Location = new System.Drawing.Point(27, 98);
            this.labelMinFloor.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelMinFloor.Name = "labelMinFloor";
            this.labelMinFloor.Size = new System.Drawing.Size(137, 16);
            this.labelMinFloor.TabIndex = 10;
            this.labelMinFloor.Text = "Минимальный этаж:";
            // 
            // textBoxMinFloor
            // 
            this.textBoxMinFloor.Location = new System.Drawing.Point(279, 95);
            this.textBoxMinFloor.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.textBoxMinFloor.Name = "textBoxMinFloor";
            this.textBoxMinFloor.Size = new System.Drawing.Size(132, 22);
            this.textBoxMinFloor.TabIndex = 9;
            // 
            // labelMaxFloor
            // 
            this.labelMaxFloor.AutoSize = true;
            this.labelMaxFloor.Location = new System.Drawing.Point(27, 135);
            this.labelMaxFloor.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelMaxFloor.Name = "labelMaxFloor";
            this.labelMaxFloor.Size = new System.Drawing.Size(143, 16);
            this.labelMaxFloor.TabIndex = 8;
            this.labelMaxFloor.Text = "Максимальный этаж:";
            // 
            // textBoxMaxFloor
            // 
            this.textBoxMaxFloor.Location = new System.Drawing.Point(279, 132);
            this.textBoxMaxFloor.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.textBoxMaxFloor.Name = "textBoxMaxFloor";
            this.textBoxMaxFloor.Size = new System.Drawing.Size(132, 22);
            this.textBoxMaxFloor.TabIndex = 7;
            // 
            // labelMinSquareMeters
            // 
            this.labelMinSquareMeters.AutoSize = true;
            this.labelMinSquareMeters.Location = new System.Drawing.Point(27, 172);
            this.labelMinSquareMeters.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelMinSquareMeters.Name = "labelMinSquareMeters";
            this.labelMinSquareMeters.Size = new System.Drawing.Size(154, 16);
            this.labelMinSquareMeters.TabIndex = 6;
            this.labelMinSquareMeters.Text = "Минимальный метраж:";
            // 
            // textBoxMinSquareMeters
            // 
            this.textBoxMinSquareMeters.Location = new System.Drawing.Point(279, 169);
            this.textBoxMinSquareMeters.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.textBoxMinSquareMeters.Name = "textBoxMinSquareMeters";
            this.textBoxMinSquareMeters.Size = new System.Drawing.Size(132, 22);
            this.textBoxMinSquareMeters.TabIndex = 5;
            // 
            // labelMaxSquareMeters
            // 
            this.labelMaxSquareMeters.AutoSize = true;
            this.labelMaxSquareMeters.Location = new System.Drawing.Point(27, 209);
            this.labelMaxSquareMeters.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelMaxSquareMeters.Name = "labelMaxSquareMeters";
            this.labelMaxSquareMeters.Size = new System.Drawing.Size(160, 16);
            this.labelMaxSquareMeters.TabIndex = 4;
            this.labelMaxSquareMeters.Text = "Максимальный метраж:";
            // 
            // textBoxMaxSquareMeters
            // 
            this.textBoxMaxSquareMeters.Location = new System.Drawing.Point(279, 206);
            this.textBoxMaxSquareMeters.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.textBoxMaxSquareMeters.Name = "textBoxMaxSquareMeters";
            this.textBoxMaxSquareMeters.Size = new System.Drawing.Size(132, 22);
            this.textBoxMaxSquareMeters.TabIndex = 3;
            // 
            // labelMaterialType
            // 
            this.labelMaterialType.AutoSize = true;
            this.labelMaterialType.Location = new System.Drawing.Point(27, 246);
            this.labelMaterialType.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelMaterialType.Name = "labelMaterialType";
            this.labelMaterialType.Size = new System.Drawing.Size(110, 16);
            this.labelMaterialType.TabIndex = 2;
            this.labelMaterialType.Text = "Тип материала:";
            // 
            // comboBoxMaterialType
            // 
            this.comboBoxMaterialType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxMaterialType.FormattingEnabled = true;
            this.comboBoxMaterialType.Items.AddRange(new object[] {
            "Кирпичный",
            "Панельный",
            "Монолитный"});
            this.comboBoxMaterialType.Location = new System.Drawing.Point(279, 242);
            this.comboBoxMaterialType.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.comboBoxMaterialType.Name = "comboBoxMaterialType";
            this.comboBoxMaterialType.Size = new System.Drawing.Size(132, 24);
            this.comboBoxMaterialType.TabIndex = 1;
            // 
            // buttonSearch
            // 
            this.buttonSearch.Location = new System.Drawing.Point(70, 295);
            this.buttonSearch.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.buttonSearch.Name = "buttonSearch";
            this.buttonSearch.Size = new System.Drawing.Size(312, 49);
            this.buttonSearch.TabIndex = 0;
            this.buttonSearch.Text = "Поиск";
            this.buttonSearch.Click += new System.EventHandler(this.buttonSearch_Click_1);
            // 
            // MultySearchForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(428, 369);
            this.Controls.Add(this.buttonSearch);
            this.Controls.Add(this.comboBoxMaterialType);
            this.Controls.Add(this.labelMaterialType);
            this.Controls.Add(this.textBoxMaxSquareMeters);
            this.Controls.Add(this.labelMaxSquareMeters);
            this.Controls.Add(this.textBoxMinSquareMeters);
            this.Controls.Add(this.labelMinSquareMeters);
            this.Controls.Add(this.textBoxMaxFloor);
            this.Controls.Add(this.labelMaxFloor);
            this.Controls.Add(this.textBoxMinFloor);
            this.Controls.Add(this.labelMinFloor);
            this.Controls.Add(this.textBoxMaxRooms);
            this.Controls.Add(this.labelMaxRooms);
            this.Controls.Add(this.textBoxMinRooms);
            this.Controls.Add(this.labelMinRooms);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "MultySearchForm";
            this.Text = "Расширенный поиск";
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}