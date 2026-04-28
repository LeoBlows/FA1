namespace HomeAffairSystem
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            lblName = new Label();
            lblID = new Label();
            lblStatus = new Label();
            textName = new TextBox();
            textID = new TextBox();
            cmbStatus = new ComboBox();
            btnValidate = new Button();
            btnGenerate = new Button();
            textResult = new TextBox();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(16, 46);
            lblName.Name = "lblName";
            lblName.Size = new Size(91, 15);
            lblName.TabIndex = 0;
            lblName.Text = "Enter Full Name";
            // 
            // lblID
            // 
            lblID.AutoSize = true;
            lblID.Location = new Point(16, 80);
            lblID.Name = "lblID";
            lblID.Size = new Size(95, 15);
            lblID.TabIndex = 1;
            lblID.Text = "Enter ID Number";
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(16, 114);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(78, 15);
            lblStatus.TabIndex = 2;
            lblStatus.Text = "Citizen Status";
            // 
            // textName
            // 
            textName.Location = new Point(136, 43);
            textName.Name = "textName";
            textName.Size = new Size(368, 23);
            textName.TabIndex = 3;
            // 
            // textID
            // 
            textID.Location = new Point(136, 77);
            textID.Name = "textID";
            textID.Size = new Size(368, 23);
            textID.TabIndex = 4;
            // 
            // cmbStatus
            // 
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Items.AddRange(new object[] { "Citizen", "Permanent Resident", "Visitor" });
            cmbStatus.Location = new Point(136, 111);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(368, 23);
            cmbStatus.TabIndex = 5;
            // 
            // btnValidate
            // 
            btnValidate.Location = new Point(20, 153);
            btnValidate.Name = "btnValidate";
            btnValidate.Size = new Size(91, 38);
            btnValidate.TabIndex = 6;
            btnValidate.Text = "Validate";
            btnValidate.UseVisualStyleBackColor = true;
            btnValidate.Click += btnValidate_Click;
            // 
            // btnGenerate
            // 
            btnGenerate.Location = new Point(151, 153);
            btnGenerate.Name = "btnGenerate";
            btnGenerate.Size = new Size(85, 38);
            btnGenerate.TabIndex = 7;
            btnGenerate.Text = "Generate";
            btnGenerate.UseVisualStyleBackColor = true;
            btnGenerate.Click += btnGenerate_Click;
            // 
            // textResult
            // 
            textResult.Location = new Point(20, 197);
            textResult.Multiline = true;
            textResult.Name = "textResult";
            textResult.ReadOnly = true;
            textResult.ScrollBars = ScrollBars.Vertical;
            textResult.Size = new Size(484, 241);
            textResult.TabIndex = 8;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(590, 21);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(186, 158);
            pictureBox1.TabIndex = 9;
            pictureBox1.TabStop = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(pictureBox1);
            Controls.Add(textResult);
            Controls.Add(btnGenerate);
            Controls.Add(btnValidate);
            Controls.Add(cmbStatus);
            Controls.Add(textID);
            Controls.Add(textName);
            Controls.Add(lblStatus);
            Controls.Add(lblID);
            Controls.Add(lblName);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblName;
        private Label lblID;
        private Label lblStatus;
        private TextBox textName;
        private TextBox textID;
        private ComboBox cmbStatus;
        private Button btnValidate;
        private Button btnGenerate;
        private TextBox textResult;
        private PictureBox pictureBox1;
    }
}
