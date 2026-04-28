namespace ProgrammingLanguageForm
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
            textLanguage = new TextBox();
            btnAdd = new Button();
            btnRemove = new Button();
            lstLanguages = new ListBox();
            lblDateTime = new Label();
            SuspendLayout();
            // 
            // textLanguage
            // 
            textLanguage.Location = new Point(34, 250);
            textLanguage.Name = "textLanguage";
            textLanguage.Size = new Size(688, 23);
            textLanguage.TabIndex = 0;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(34, 279);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(75, 38);
            btnAdd.TabIndex = 1;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnRemove
            // 
            btnRemove.Location = new Point(148, 279);
            btnRemove.Name = "btnRemove";
            btnRemove.Size = new Size(75, 38);
            btnRemove.TabIndex = 2;
            btnRemove.Text = "Remove";
            btnRemove.UseVisualStyleBackColor = true;
            btnRemove.Click += btnRemove_Click;
            // 
            // lstLanguages
            // 
            lstLanguages.FormattingEnabled = true;
            lstLanguages.ItemHeight = 15;
            lstLanguages.Location = new Point(31, 20);
            lstLanguages.Name = "lstLanguages";
            lstLanguages.Size = new Size(691, 184);
            lstLanguages.TabIndex = 3;
            // 
            // lblDateTime
            // 
            lblDateTime.AutoSize = true;
            lblDateTime.Location = new Point(35, 215);
            lblDateTime.Name = "lblDateTime";
            lblDateTime.Size = new Size(151, 15);
            lblDateTime.TabIndex = 4;
            lblDateTime.Text = "Date Time Will Display here";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(764, 336);
            Controls.Add(lblDateTime);
            Controls.Add(lstLanguages);
            Controls.Add(btnRemove);
            Controls.Add(btnAdd);
            Controls.Add(textLanguage);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textLanguage;
        private Button btnAdd;
        private Button btnRemove;
        private ListBox lstLanguages;
        private Label lblDateTime;
    }
}
