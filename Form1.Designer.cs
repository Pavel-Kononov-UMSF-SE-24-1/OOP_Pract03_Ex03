namespace OOP_Pract03_Ex03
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
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            lbl_result = new Label();
            btn_add = new Button();
            btn_diff = new Button();
            lbl_equal = new Label();
            lbl_sign = new Label();
            SuspendLayout();
            // 
            // textBox1
            // 
            textBox1.Font = new Font("Segoe UI", 12F);
            textBox1.Location = new Point(12, 29);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(114, 29);
            textBox1.TabIndex = 0;
            textBox1.Text = "Перше число";
            // 
            // textBox2
            // 
            textBox2.Font = new Font("Segoe UI", 12F);
            textBox2.Location = new Point(172, 29);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(114, 29);
            textBox2.TabIndex = 1;
            textBox2.Text = "Друге число";
            // 
            // lbl_result
            // 
            lbl_result.AutoSize = true;
            lbl_result.Font = new Font("Segoe UI", 12F);
            lbl_result.Location = new Point(330, 34);
            lbl_result.Name = "lbl_result";
            lbl_result.Size = new Size(151, 21);
            lbl_result.TabIndex = 2;
            lbl_result.Text = "Результат стратегії: ";
            // 
            // btn_add
            // 
            btn_add.Font = new Font("Segoe UI", 12F);
            btn_add.Location = new Point(12, 74);
            btn_add.Name = "btn_add";
            btn_add.Size = new Size(114, 36);
            btn_add.TabIndex = 3;
            btn_add.Text = "Додати";
            btn_add.UseVisualStyleBackColor = true;
            btn_add.Click += btn_add_Click_1;
            // 
            // btn_diff
            // 
            btn_diff.Font = new Font("Segoe UI", 12F);
            btn_diff.Location = new Point(172, 74);
            btn_diff.Name = "btn_diff";
            btn_diff.Size = new Size(114, 36);
            btn_diff.TabIndex = 4;
            btn_diff.Text = "Відняти";
            btn_diff.UseVisualStyleBackColor = true;
            btn_diff.Click += btn_diff_Click_1;
            // 
            // lbl_equal
            // 
            lbl_equal.AutoSize = true;
            lbl_equal.Font = new Font("Segoe UI", 12F);
            lbl_equal.Location = new Point(303, 33);
            lbl_equal.Name = "lbl_equal";
            lbl_equal.Size = new Size(21, 21);
            lbl_equal.TabIndex = 6;
            lbl_equal.Text = "=";
            // 
            // lbl_sign
            // 
            lbl_sign.AutoSize = true;
            lbl_sign.Font = new Font("Segoe UI", 12F);
            lbl_sign.Location = new Point(141, 33);
            lbl_sign.Name = "lbl_sign";
            lbl_sign.Size = new Size(17, 21);
            lbl_sign.TabIndex = 7;
            lbl_sign.Text = "?";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(523, 144);
            Controls.Add(lbl_sign);
            Controls.Add(lbl_equal);
            Controls.Add(btn_diff);
            Controls.Add(btn_add);
            Controls.Add(lbl_result);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox1;
        private TextBox textBox2;
        private Label lbl_result;
        private Button btn_add;
        private Button btn_diff;
        private Label lbl_equal;
        private Label lbl_sign;
    }
}
