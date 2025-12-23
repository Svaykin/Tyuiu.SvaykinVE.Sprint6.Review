namespace Tyuiu.SvaykinVE.Sprint6.Review.V16
{
    partial class FormAbout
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormAbout));
            buttonOk_SV = new Button();
            textBox_SV = new TextBox();
            SuspendLayout();
            // 
            // buttonOk_SV
            // 
            buttonOk_SV.Location = new Point(215, 211);
            buttonOk_SV.Name = "buttonOk_SV";
            buttonOk_SV.Size = new Size(75, 23);
            buttonOk_SV.TabIndex = 5;
            buttonOk_SV.Text = "Ок";
            buttonOk_SV.UseVisualStyleBackColor = true;
            buttonOk_SV.Click += buttonOk_SV_Click;
            // 
            // textBox_SV
            // 
            textBox_SV.BorderStyle = BorderStyle.None;
            textBox_SV.Location = new Point(131, 61);
            textBox_SV.Multiline = true;
            textBox_SV.Name = "textBox_SV";
            textBox_SV.ReadOnly = true;
            textBox_SV.Size = new Size(326, 218);
            textBox_SV.TabIndex = 4;
            textBox_SV.Text = resources.GetString("textBox_SV.Text");
            textBox_SV.TextChanged += textBox_SV_TextChanged;
            // 
            // FormAbout
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(552, 326);
            Controls.Add(buttonOk_SV);
            Controls.Add(textBox_SV);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormAbout";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "О программе";
            Load += FormAbout_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonOk_SV;
        private TextBox textBox_SV;
    }
}