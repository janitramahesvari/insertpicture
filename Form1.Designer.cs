namespace insertpicture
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
            pictureBox1 = new PictureBox();
            btnupload = new Button();
            txttitle = new TextBox();
            lbltitle = new Label();
            btninsert = new Button();
            btnclose = new Button();
            btnclear = new Button();
            openFileDialog1 = new OpenFileDialog();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(71, 38);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(133, 129);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // btnupload
            // 
            btnupload.BackColor = Color.LightSkyBlue;
            btnupload.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnupload.Location = new Point(88, 184);
            btnupload.Name = "btnupload";
            btnupload.Size = new Size(94, 29);
            btnupload.TabIndex = 1;
            btnupload.Text = "Upload";
            btnupload.UseVisualStyleBackColor = false;
            btnupload.Click += btnupload_Click;
            // 
            // txttitle
            // 
            txttitle.Location = new Point(354, 57);
            txttitle.Name = "txttitle";
            txttitle.Size = new Size(125, 27);
            txttitle.TabIndex = 2;
            // 
            // lbltitle
            // 
            lbltitle.AutoSize = true;
            lbltitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbltitle.Location = new Point(281, 66);
            lbltitle.Name = "lbltitle";
            lbltitle.Size = new Size(40, 20);
            lbltitle.TabIndex = 3;
            lbltitle.Text = "Title";
            // 
            // btninsert
            // 
            btninsert.BackColor = Color.LightSalmon;
            btninsert.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btninsert.Location = new Point(88, 295);
            btninsert.Name = "btninsert";
            btninsert.Size = new Size(94, 29);
            btninsert.TabIndex = 4;
            btninsert.Text = " Insert";
            btninsert.UseVisualStyleBackColor = false;
            btninsert.Click += btninsert_Click;
            // 
            // btnclose
            // 
            btnclose.BackColor = Color.Yellow;
            btnclose.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnclose.Location = new Point(624, 295);
            btnclose.Name = "btnclose";
            btnclose.Size = new Size(94, 29);
            btnclose.TabIndex = 5;
            btnclose.Text = "Close";
            btnclose.UseVisualStyleBackColor = false;
            btnclose.Click += btnclose_Click;
            // 
            // btnclear
            // 
            btnclear.BackColor = Color.MediumPurple;
            btnclear.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnclear.Location = new Point(498, 295);
            btnclear.Name = "btnclear";
            btnclear.Size = new Size(94, 29);
            btnclear.TabIndex = 6;
            btnclear.Text = "Clear";
            btnclear.UseVisualStyleBackColor = false;
            btnclear.Click += btnclear_Click;
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlLight;
            ClientSize = new Size(762, 357);
            Controls.Add(btnclear);
            Controls.Add(btnclose);
            Controls.Add(btninsert);
            Controls.Add(lbltitle);
            Controls.Add(txttitle);
            Controls.Add(btnupload);
            Controls.Add(pictureBox1);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Button btnupload;
        private TextBox txttitle;
        private Label lbltitle;
        private Button btninsert;
        private Button btnclose;
        private Button btnclear;
        private OpenFileDialog openFileDialog1;
    }
}
