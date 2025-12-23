namespace Tyuiu.SvaykinVE.Sprint6.Review.V16
{
    partial class FormMain
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dataGridViewRes_SV = new DataGridView();
            groupBoxInput_SV = new GroupBox();
            button1 = new Button();
            buttonRes_SV = new Button();
            textBoxInputL_SV = new TextBox();
            textBoxTxtL_SV = new TextBox();
            textBoxInputK_SV = new TextBox();
            textBoxTxtK_SV = new TextBox();
            textBoxInputC_SV = new TextBox();
            textBoxTxtC_SV = new TextBox();
            textBoxInputDiapEnd_SV = new TextBox();
            textBoxTxtDiapEnd_SV = new TextBox();
            textBoxInputDiapStart_SV = new TextBox();
            textBoxTxtDiapStart_SV = new TextBox();
            textBoxInputColumns_SV = new TextBox();
            textBoxTxtColumns_SV = new TextBox();
            textBoxInputRows_SV = new TextBox();
            textBoxTxtRows_SV = new TextBox();
            groupBoxOutput_SV = new GroupBox();
            textBoxOutputRes_SV = new TextBox();
            textBoxTxtRes_SV = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dataGridViewRes_SV).BeginInit();
            groupBoxInput_SV.SuspendLayout();
            groupBoxOutput_SV.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridViewRes_SV
            // 
            dataGridViewRes_SV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewRes_SV.Location = new Point(7, 37);
            dataGridViewRes_SV.Name = "dataGridViewRes_SV";
            dataGridViewRes_SV.Size = new Size(264, 272);
            dataGridViewRes_SV.TabIndex = 0;
            dataGridViewRes_SV.CellContentClick += dataGridViewRes_SV_CellContentClick;
            // 
            // groupBoxInput_SV
            // 
            groupBoxInput_SV.Controls.Add(button1);
            groupBoxInput_SV.Controls.Add(buttonRes_SV);
            groupBoxInput_SV.Controls.Add(textBoxInputL_SV);
            groupBoxInput_SV.Controls.Add(textBoxTxtL_SV);
            groupBoxInput_SV.Controls.Add(textBoxInputK_SV);
            groupBoxInput_SV.Controls.Add(textBoxTxtK_SV);
            groupBoxInput_SV.Controls.Add(textBoxInputC_SV);
            groupBoxInput_SV.Controls.Add(textBoxTxtC_SV);
            groupBoxInput_SV.Controls.Add(textBoxInputDiapEnd_SV);
            groupBoxInput_SV.Controls.Add(textBoxTxtDiapEnd_SV);
            groupBoxInput_SV.Controls.Add(textBoxInputDiapStart_SV);
            groupBoxInput_SV.Controls.Add(textBoxTxtDiapStart_SV);
            groupBoxInput_SV.Controls.Add(textBoxInputColumns_SV);
            groupBoxInput_SV.Controls.Add(textBoxTxtColumns_SV);
            groupBoxInput_SV.Controls.Add(textBoxInputRows_SV);
            groupBoxInput_SV.Controls.Add(textBoxTxtRows_SV);
            groupBoxInput_SV.Location = new Point(12, 12);
            groupBoxInput_SV.Name = "groupBoxInput_SV";
            groupBoxInput_SV.Size = new Size(497, 426);
            groupBoxInput_SV.TabIndex = 1;
            groupBoxInput_SV.TabStop = false;
            groupBoxInput_SV.Text = "Ввод данных";
            // 
            // button1
            // 
            button1.Image = Properties.Resources.information;
            button1.Location = new Point(270, 239);
            button1.Name = "button1";
            button1.Size = new Size(150, 150);
            button1.TabIndex = 15;
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // buttonRes_SV
            // 
            buttonRes_SV.Image = Properties.Resources.accept;
            buttonRes_SV.Location = new Point(270, 38);
            buttonRes_SV.Name = "buttonRes_SV";
            buttonRes_SV.Size = new Size(150, 150);
            buttonRes_SV.TabIndex = 14;
            buttonRes_SV.UseVisualStyleBackColor = true;
            buttonRes_SV.Click += buttonRes_SV_Click;
            // 
            // textBoxInputL_SV
            // 
            textBoxInputL_SV.Location = new Point(6, 366);
            textBoxInputL_SV.Name = "textBoxInputL_SV";
            textBoxInputL_SV.Size = new Size(181, 23);
            textBoxInputL_SV.TabIndex = 13;
            textBoxInputL_SV.TextChanged += textBoxInputL_SV_TextChanged;
            // 
            // textBoxTxtL_SV
            // 
            textBoxTxtL_SV.BackColor = SystemColors.Menu;
            textBoxTxtL_SV.BorderStyle = BorderStyle.None;
            textBoxTxtL_SV.Location = new Point(12, 344);
            textBoxTxtL_SV.Name = "textBoxTxtL_SV";
            textBoxTxtL_SV.ReadOnly = true;
            textBoxTxtL_SV.Size = new Size(159, 16);
            textBoxTxtL_SV.TabIndex = 12;
            textBoxTxtL_SV.Text = "Введите значение l";
            // 
            // textBoxInputK_SV
            // 
            textBoxInputK_SV.Location = new Point(6, 315);
            textBoxInputK_SV.Name = "textBoxInputK_SV";
            textBoxInputK_SV.Size = new Size(181, 23);
            textBoxInputK_SV.TabIndex = 11;
            textBoxInputK_SV.TextChanged += textBoxInputK_SV_TextChanged;
            // 
            // textBoxTxtK_SV
            // 
            textBoxTxtK_SV.BackColor = SystemColors.Menu;
            textBoxTxtK_SV.BorderStyle = BorderStyle.None;
            textBoxTxtK_SV.Location = new Point(12, 293);
            textBoxTxtK_SV.Name = "textBoxTxtK_SV";
            textBoxTxtK_SV.ReadOnly = true;
            textBoxTxtK_SV.Size = new Size(159, 16);
            textBoxTxtK_SV.TabIndex = 10;
            textBoxTxtK_SV.Text = "Введите значение k";
            // 
            // textBoxInputC_SV
            // 
            textBoxInputC_SV.Location = new Point(6, 264);
            textBoxInputC_SV.Name = "textBoxInputC_SV";
            textBoxInputC_SV.Size = new Size(181, 23);
            textBoxInputC_SV.TabIndex = 9;
            textBoxInputC_SV.TextChanged += textBoxInputC_SV_TextChanged;
            // 
            // textBoxTxtC_SV
            // 
            textBoxTxtC_SV.BackColor = SystemColors.Menu;
            textBoxTxtC_SV.BorderStyle = BorderStyle.None;
            textBoxTxtC_SV.Location = new Point(12, 242);
            textBoxTxtC_SV.Name = "textBoxTxtC_SV";
            textBoxTxtC_SV.ReadOnly = true;
            textBoxTxtC_SV.Size = new Size(159, 16);
            textBoxTxtC_SV.TabIndex = 8;
            textBoxTxtC_SV.Text = "Введите значение с";
            // 
            // textBoxInputDiapEnd_SV
            // 
            textBoxInputDiapEnd_SV.Location = new Point(6, 213);
            textBoxInputDiapEnd_SV.Name = "textBoxInputDiapEnd_SV";
            textBoxInputDiapEnd_SV.Size = new Size(181, 23);
            textBoxInputDiapEnd_SV.TabIndex = 7;
            textBoxInputDiapEnd_SV.TextChanged += textBoxInputDiapEnd_SV_TextChanged;
            // 
            // textBoxTxtDiapEnd_SV
            // 
            textBoxTxtDiapEnd_SV.BackColor = SystemColors.Menu;
            textBoxTxtDiapEnd_SV.BorderStyle = BorderStyle.None;
            textBoxTxtDiapEnd_SV.Location = new Point(12, 191);
            textBoxTxtDiapEnd_SV.Name = "textBoxTxtDiapEnd_SV";
            textBoxTxtDiapEnd_SV.ReadOnly = true;
            textBoxTxtDiapEnd_SV.Size = new Size(159, 16);
            textBoxTxtDiapEnd_SV.TabIndex = 6;
            textBoxTxtDiapEnd_SV.Text = "Введите конец диапозона";
            // 
            // textBoxInputDiapStart_SV
            // 
            textBoxInputDiapStart_SV.Location = new Point(6, 162);
            textBoxInputDiapStart_SV.Name = "textBoxInputDiapStart_SV";
            textBoxInputDiapStart_SV.Size = new Size(181, 23);
            textBoxInputDiapStart_SV.TabIndex = 5;
            textBoxInputDiapStart_SV.TextChanged += textBoxInputDiapStart_SV_TextChanged;
            // 
            // textBoxTxtDiapStart_SV
            // 
            textBoxTxtDiapStart_SV.BackColor = SystemColors.Menu;
            textBoxTxtDiapStart_SV.BorderStyle = BorderStyle.None;
            textBoxTxtDiapStart_SV.Location = new Point(12, 140);
            textBoxTxtDiapStart_SV.Name = "textBoxTxtDiapStart_SV";
            textBoxTxtDiapStart_SV.ReadOnly = true;
            textBoxTxtDiapStart_SV.Size = new Size(159, 16);
            textBoxTxtDiapStart_SV.TabIndex = 4;
            textBoxTxtDiapStart_SV.Text = "Введите начало диапозона";
            // 
            // textBoxInputColumns_SV
            // 
            textBoxInputColumns_SV.Location = new Point(6, 111);
            textBoxInputColumns_SV.Name = "textBoxInputColumns_SV";
            textBoxInputColumns_SV.Size = new Size(181, 23);
            textBoxInputColumns_SV.TabIndex = 3;
            textBoxInputColumns_SV.TextChanged += textBoxInputColumns_SV_TextChanged;
            // 
            // textBoxTxtColumns_SV
            // 
            textBoxTxtColumns_SV.BackColor = SystemColors.Menu;
            textBoxTxtColumns_SV.BorderStyle = BorderStyle.None;
            textBoxTxtColumns_SV.Location = new Point(12, 89);
            textBoxTxtColumns_SV.Name = "textBoxTxtColumns_SV";
            textBoxTxtColumns_SV.ReadOnly = true;
            textBoxTxtColumns_SV.Size = new Size(175, 16);
            textBoxTxtColumns_SV.TabIndex = 2;
            textBoxTxtColumns_SV.Text = "Введите количество столбцов";
            // 
            // textBoxInputRows_SV
            // 
            textBoxInputRows_SV.Location = new Point(6, 60);
            textBoxInputRows_SV.Name = "textBoxInputRows_SV";
            textBoxInputRows_SV.Size = new Size(181, 23);
            textBoxInputRows_SV.TabIndex = 1;
            textBoxInputRows_SV.TextChanged += textBoxInputRows_SV_TextChanged;
            // 
            // textBoxTxtRows_SV
            // 
            textBoxTxtRows_SV.BackColor = SystemColors.Menu;
            textBoxTxtRows_SV.BorderStyle = BorderStyle.None;
            textBoxTxtRows_SV.Location = new Point(12, 38);
            textBoxTxtRows_SV.Name = "textBoxTxtRows_SV";
            textBoxTxtRows_SV.ReadOnly = true;
            textBoxTxtRows_SV.Size = new Size(159, 16);
            textBoxTxtRows_SV.TabIndex = 0;
            textBoxTxtRows_SV.Text = "Введите количество строк";
            // 
            // groupBoxOutput_SV
            // 
            groupBoxOutput_SV.Controls.Add(textBoxOutputRes_SV);
            groupBoxOutput_SV.Controls.Add(textBoxTxtRes_SV);
            groupBoxOutput_SV.Controls.Add(dataGridViewRes_SV);
            groupBoxOutput_SV.Location = new Point(509, 12);
            groupBoxOutput_SV.Name = "groupBoxOutput_SV";
            groupBoxOutput_SV.Size = new Size(279, 426);
            groupBoxOutput_SV.TabIndex = 2;
            groupBoxOutput_SV.TabStop = false;
            groupBoxOutput_SV.Text = "Вывод данных";
            // 
            // textBoxOutputRes_SV
            // 
            textBoxOutputRes_SV.Location = new Point(38, 366);
            textBoxOutputRes_SV.Name = "textBoxOutputRes_SV";
            textBoxOutputRes_SV.ReadOnly = true;
            textBoxOutputRes_SV.Size = new Size(181, 23);
            textBoxOutputRes_SV.TabIndex = 15;
            textBoxOutputRes_SV.TextChanged += textBoxOutputRes_SV_TextChanged;
            // 
            // textBoxTxtRes_SV
            // 
            textBoxTxtRes_SV.BackColor = SystemColors.Menu;
            textBoxTxtRes_SV.BorderStyle = BorderStyle.None;
            textBoxTxtRes_SV.Location = new Point(44, 344);
            textBoxTxtRes_SV.Name = "textBoxTxtRes_SV";
            textBoxTxtRes_SV.ReadOnly = true;
            textBoxTxtRes_SV.Size = new Size(159, 16);
            textBoxTxtRes_SV.TabIndex = 14;
            textBoxTxtRes_SV.Text = "Результат";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(groupBoxOutput_SV);
            Controls.Add(groupBoxInput_SV);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 Review  | Вариант 16 | Свайкин В.Е.";
            ((System.ComponentModel.ISupportInitialize)dataGridViewRes_SV).EndInit();
            groupBoxInput_SV.ResumeLayout(false);
            groupBoxInput_SV.PerformLayout();
            groupBoxOutput_SV.ResumeLayout(false);
            groupBoxOutput_SV.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridViewRes_SV;
        private GroupBox groupBoxInput_SV;
        private GroupBox groupBoxOutput_SV;
        private TextBox textBoxTxtRows_SV;
        private TextBox textBoxInputRows_SV;
        private TextBox textBoxInputC_SV;
        private TextBox textBoxTxtC_SV;
        private TextBox textBoxInputDiapEnd_SV;
        private TextBox textBoxTxtDiapEnd_SV;
        private TextBox textBoxInputDiapStart_SV;
        private TextBox textBoxTxtDiapStart_SV;
        private TextBox textBoxInputColumns_SV;
        private TextBox textBoxTxtColumns_SV;
        private TextBox textBoxInputL_SV;
        private TextBox textBoxTxtL_SV;
        private TextBox textBoxInputK_SV;
        private TextBox textBoxTxtK_SV;
        private Button buttonRes_SV;
        private Button button1;
        private TextBox textBoxOutputRes_SV;
        private TextBox textBoxTxtRes_SV;
    }
}
