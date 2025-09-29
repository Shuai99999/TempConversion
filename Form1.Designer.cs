namespace TempConversion
{
    partial class Form1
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            txt_fahrenheit = new TextBox();
            txt_celsius = new TextBox();
            txt_kelvin = new TextBox();
            btn_fahrenheit = new Button();
            btn_celsius = new Button();
            btn_kelvin = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14F);
            label1.ForeColor = SystemColors.HotTrack;
            label1.Location = new Point(28, 44);
            label1.Margin = new Padding(5, 0, 5, 0);
            label1.Name = "label1";
            label1.Size = new Size(101, 25);
            label1.TabIndex = 0;
            label1.Text = "Fahrenheit";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 14F);
            label2.ForeColor = SystemColors.HotTrack;
            label2.Location = new Point(58, 118);
            label2.Margin = new Padding(5, 0, 5, 0);
            label2.Name = "label2";
            label2.Size = new Size(71, 25);
            label2.TabIndex = 1;
            label2.Text = "Celsius";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = SystemColors.HotTrack;
            label3.Location = new Point(66, 192);
            label3.Margin = new Padding(5, 0, 5, 0);
            label3.Name = "label3";
            label3.Size = new Size(63, 25);
            label3.TabIndex = 2;
            label3.Text = "Kelvin";
            // 
            // txt_fahrenheit
            // 
            txt_fahrenheit.Location = new Point(155, 39);
            txt_fahrenheit.Name = "txt_fahrenheit";
            txt_fahrenheit.Size = new Size(156, 32);
            txt_fahrenheit.TabIndex = 3;
            txt_fahrenheit.TextChanged += onTextChangeF;
            // 
            // txt_celsius
            // 
            txt_celsius.Location = new Point(155, 114);
            txt_celsius.Name = "txt_celsius";
            txt_celsius.Size = new Size(156, 32);
            txt_celsius.TabIndex = 3;
            txt_celsius.TextChanged += onTextChangeC;
            // 
            // txt_kelvin
            // 
            txt_kelvin.Location = new Point(155, 189);
            txt_kelvin.Name = "txt_kelvin";
            txt_kelvin.Size = new Size(156, 32);
            txt_kelvin.TabIndex = 3;
            txt_kelvin.TextChanged += onTextChangeK;
            // 
            // btn_fahrenheit
            // 
            btn_fahrenheit.Location = new Point(360, 36);
            btn_fahrenheit.Name = "btn_fahrenheit";
            btn_fahrenheit.Size = new Size(97, 36);
            btn_fahrenheit.TabIndex = 4;
            btn_fahrenheit.Text = "Convert";
            btn_fahrenheit.UseVisualStyleBackColor = true;
            btn_fahrenheit.Click += btn_fahrenheit_Click;
            // 
            // btn_celsius
            // 
            btn_celsius.Location = new Point(360, 111);
            btn_celsius.Name = "btn_celsius";
            btn_celsius.Size = new Size(97, 36);
            btn_celsius.TabIndex = 4;
            btn_celsius.Text = "Convert";
            btn_celsius.UseVisualStyleBackColor = true;
            btn_celsius.Click += btn_celsius_Click;
            // 
            // btn_kelvin
            // 
            btn_kelvin.Location = new Point(360, 186);
            btn_kelvin.Name = "btn_kelvin";
            btn_kelvin.Size = new Size(97, 36);
            btn_kelvin.TabIndex = 4;
            btn_kelvin.Text = "Convert";
            btn_kelvin.UseVisualStyleBackColor = true;
            btn_kelvin.Click += btn_kelvin_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(11F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(503, 319);
            Controls.Add(btn_kelvin);
            Controls.Add(btn_celsius);
            Controls.Add(btn_fahrenheit);
            Controls.Add(txt_kelvin);
            Controls.Add(txt_celsius);
            Controls.Add(txt_fahrenheit);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Font = new Font("Segoe UI", 14F);
            Margin = new Padding(5);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txt_fahrenheit;
        private TextBox txt_celsius;
        private TextBox txt_kelvin;
        private Button btn_fahrenheit;
        private Button btn_celsius;
        private Button btn_kelvin;
    }
}
