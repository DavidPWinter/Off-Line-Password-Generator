namespace Password_Generator
{
    partial class PasswordGenerator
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PasswordGenerator));
            passwordLengthlabel = new Label();
            passwordLengthComboBox = new ComboBox();
            optionsLabel = new Label();
            generatePasswordButton = new Button();
            generatedPasswordLabel = new Label();
            generatedPasswordRichTextBox = new RichTextBox();
            optionsCheckedListBox = new CheckedListBox();
            SuspendLayout();
            // 
            // passwordLengthlabel
            // 
            passwordLengthlabel.AutoSize = true;
            passwordLengthlabel.Location = new Point(12, 9);
            passwordLengthlabel.Name = "passwordLengthlabel";
            passwordLengthlabel.Size = new Size(100, 15);
            passwordLengthlabel.TabIndex = 0;
            passwordLengthlabel.Text = "Password Length:";
            // 
            // passwordLengthComboBox
            // 
            passwordLengthComboBox.FormattingEnabled = true;
            passwordLengthComboBox.Items.AddRange(new object[] { "8", "16", "32", "64", "128", "256", "512", "1024", "2048", "4096", "8192", "16384", "32768", "65536", "131072" });
            passwordLengthComboBox.Location = new Point(150, 6);
            passwordLengthComboBox.Name = "passwordLengthComboBox";
            passwordLengthComboBox.Size = new Size(137, 23);
            passwordLengthComboBox.TabIndex = 1;
            passwordLengthComboBox.SelectedIndexChanged += PasswordLengthCComboBox_SelectedIndexChanged;
            // 
            // optionsLabel
            // 
            optionsLabel.AutoSize = true;
            optionsLabel.Location = new Point(12, 38);
            optionsLabel.Name = "optionsLabel";
            optionsLabel.Size = new Size(52, 15);
            optionsLabel.TabIndex = 3;
            optionsLabel.Text = "Options:";
            // 
            // generatePasswordButton
            // 
            generatePasswordButton.Location = new Point(150, 183);
            generatePasswordButton.Name = "generatePasswordButton";
            generatePasswordButton.Size = new Size(137, 23);
            generatePasswordButton.TabIndex = 4;
            generatePasswordButton.Text = "Generate Password";
            generatePasswordButton.UseVisualStyleBackColor = true;
            generatePasswordButton.Click += GeneratePasswordButton_Click;
            // 
            // generatedPasswordLabel
            // 
            generatedPasswordLabel.AutoSize = true;
            generatedPasswordLabel.Location = new Point(12, 209);
            generatedPasswordLabel.Name = "generatedPasswordLabel";
            generatedPasswordLabel.Size = new Size(117, 15);
            generatedPasswordLabel.TabIndex = 5;
            generatedPasswordLabel.Text = "Generated Password:";
            // 
            // generatedPasswordRichTextBox
            // 
            generatedPasswordRichTextBox.Location = new Point(12, 227);
            generatedPasswordRichTextBox.Name = "generatedPasswordRichTextBox";
            generatedPasswordRichTextBox.Size = new Size(400, 211);
            generatedPasswordRichTextBox.TabIndex = 6;
            generatedPasswordRichTextBox.Text = "";
            // 
            // optionsCheckedListBox
            // 
            optionsCheckedListBox.CheckOnClick = true;
            optionsCheckedListBox.FormattingEnabled = true;
            optionsCheckedListBox.Items.AddRange(new object[] { "Include Lowercase Characters: abcdefghijklmnopqrstuvwxyz", "Include Uppercase Characters: ABCDEFGHIJKLMNOPQRSTUVWXYZ", "Include Symbols: ! @ # $ % ^ & * ( ) - + * ? / \\", "Include Numbers: 0123456789", "Include Ambiguous Characters: { } | [ ] ( ) ' \" ` ~ , ; : . < >", "Exclude Similar Characters; example: i l 1 L o 0 O" });
            optionsCheckedListBox.Location = new Point(12, 56);
            optionsCheckedListBox.Name = "optionsCheckedListBox";
            optionsCheckedListBox.Size = new Size(400, 112);
            optionsCheckedListBox.TabIndex = 7;
            // 
            // PasswordGenerator
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(424, 450);
            Controls.Add(optionsCheckedListBox);
            Controls.Add(generatedPasswordRichTextBox);
            Controls.Add(generatedPasswordLabel);
            Controls.Add(generatePasswordButton);
            Controls.Add(optionsLabel);
            Controls.Add(passwordLengthComboBox);
            Controls.Add(passwordLengthlabel);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "PasswordGenerator";
            Text = "Password Generator";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label passwordLengthlabel;
        private ComboBox passwordLengthComboBox;
        private Label optionsLabel;
        private Button generatePasswordButton;
        private Label generatedPasswordLabel;
        private RichTextBox generatedPasswordRichTextBox;
        private CheckedListBox optionsCheckedListBox;
    }
}