namespace wfaPasswordGenerator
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
            numericUpDown1 = new NumericUpDown();
            ckLower = new CheckBox();
            ckUpper = new CheckBox();
            ckDecimal = new CheckBox();
            ckSpecial = new CheckBox();
            buPasswordGenerator = new Button();
            label2 = new Label();
            numericPasswordCount = new NumericUpDown();
            buPasswordGeneratorMany = new Button();
            passwordTextBox = new TextBox();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericPasswordCount).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(28, 43);
            label1.Name = "label1";
            label1.RightToLeft = RightToLeft.No;
            label1.Size = new Size(85, 15);
            label1.TabIndex = 0;
            label1.Text = "Длина пароля";
            label1.Click += label1_Click;
            // 
            // numericUpDown1
            // 
            numericUpDown1.Location = new Point(28, 61);
            numericUpDown1.Minimum = new decimal(new int[] { 8, 0, 0, 0 });
            numericUpDown1.Name = "numericUpDown1";
            numericUpDown1.Size = new Size(120, 23);
            numericUpDown1.TabIndex = 1;
            numericUpDown1.Value = new decimal(new int[] { 12, 0, 0, 0 });
            // 
            // ckLower
            // 
            ckLower.AutoSize = true;
            ckLower.Location = new Point(28, 99);
            ckLower.Name = "ckLower";
            ckLower.Size = new Size(197, 19);
            ckLower.TabIndex = 2;
            ckLower.Text = "Использовать строчные буквы";
            ckLower.UseVisualStyleBackColor = true;
            // 
            // ckUpper
            // 
            ckUpper.AutoSize = true;
            ckUpper.Location = new Point(28, 124);
            ckUpper.Name = "ckUpper";
            ckUpper.Size = new Size(200, 19);
            ckUpper.TabIndex = 3;
            ckUpper.Text = "Использовать заглавные буквы";
            ckUpper.UseVisualStyleBackColor = true;
            // 
            // ckDecimal
            // 
            ckDecimal.AutoSize = true;
            ckDecimal.Location = new Point(28, 149);
            ckDecimal.Name = "ckDecimal";
            ckDecimal.Size = new Size(145, 19);
            ckDecimal.TabIndex = 4;
            ckDecimal.Text = "Использовать цифры";
            ckDecimal.UseVisualStyleBackColor = true;
            // 
            // ckSpecial
            // 
            ckSpecial.AutoSize = true;
            ckSpecial.Location = new Point(28, 174);
            ckSpecial.Name = "ckSpecial";
            ckSpecial.Size = new Size(234, 19);
            ckSpecial.TabIndex = 5;
            ckSpecial.Text = "Использовать специальные символы";
            ckSpecial.UseVisualStyleBackColor = true;
            // 
            // buPasswordGenerator
            // 
            buPasswordGenerator.Location = new Point(28, 214);
            buPasswordGenerator.Name = "buPasswordGenerator";
            buPasswordGenerator.Size = new Size(190, 49);
            buPasswordGenerator.TabIndex = 6;
            buPasswordGenerator.Text = "Генерировать пароль";
            buPasswordGenerator.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(28, 286);
            label2.Name = "label2";
            label2.Size = new Size(122, 15);
            label2.TabIndex = 7;
            label2.Text = "Количество паролей";
            // 
            // numericPasswordCount
            // 
            numericPasswordCount.Location = new Point(156, 284);
            numericPasswordCount.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericPasswordCount.Name = "numericPasswordCount";
            numericPasswordCount.Size = new Size(120, 23);
            numericPasswordCount.TabIndex = 8;
            numericPasswordCount.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // buPasswordGeneratorMany
            // 
            buPasswordGeneratorMany.Location = new Point(28, 322);
            buPasswordGeneratorMany.Name = "buPasswordGeneratorMany";
            buPasswordGeneratorMany.RightToLeft = RightToLeft.Yes;
            buPasswordGeneratorMany.Size = new Size(190, 49);
            buPasswordGeneratorMany.TabIndex = 9;
            buPasswordGeneratorMany.Text = "Генерировать пароль";
            buPasswordGeneratorMany.UseVisualStyleBackColor = true;
            // 
            // passwordTextBox
            // 
            passwordTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            passwordTextBox.Location = new Point(348, 26);
            passwordTextBox.Multiline = true;
            passwordTextBox.Name = "passwordTextBox";
            passwordTextBox.Size = new Size(392, 406);
            passwordTextBox.TabIndex = 10;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(784, 461);
            Controls.Add(passwordTextBox);
            Controls.Add(buPasswordGeneratorMany);
            Controls.Add(numericPasswordCount);
            Controls.Add(label2);
            Controls.Add(buPasswordGenerator);
            Controls.Add(ckSpecial);
            Controls.Add(ckDecimal);
            Controls.Add(ckUpper);
            Controls.Add(ckLower);
            Controls.Add(numericUpDown1);
            Controls.Add(label1);
            MinimumSize = new Size(800, 500);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericPasswordCount).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private NumericUpDown numericUpDown1;
        private CheckBox ckLower;
        private CheckBox ckUpper;
        private CheckBox ckDecimal;
        private CheckBox ckSpecial;
        private Button buPasswordGenerator;
        private Label label2;
        private NumericUpDown numericPasswordCount;
        private Button buPasswordGeneratorMany;
        private TextBox passwordTextBox;
    }
}
