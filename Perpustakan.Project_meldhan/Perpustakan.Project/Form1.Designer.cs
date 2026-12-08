namespace Perpustakan.Project
{
    partial class labeljudul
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
            panel1 = new Panel();
            LabelNama = new Label();
            TextNama = new TextBox();
            buttonSubmit = new Button();
            buttonHapus = new Button();
            labelHp = new Label();
            labelalamat = new Label();
            richalamat = new RichTextBox();
            txtnohp = new TextBox();
            txtkode = new TextBox();
            label2 = new Label();
            date = new DateTimePicker();
            label3 = new Label();
            button1 = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.ActiveCaption;
            label1.Font = new Font("Showcard Gothic", 26F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(64, 18);
            label1.Name = "label1";
            label1.Size = new Size(600, 59);
            label1.TabIndex = 0;
            label1.Text = "APLIKASI PERPUSTAKAAN";
            label1.Click += label1_Click;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ActiveCaption;
            panel1.Location = new Point(-3, -4);
            panel1.Name = "panel1";
            panel1.Size = new Size(730, 96);
            panel1.TabIndex = 1;
            panel1.Paint += panel1_Paint;
            // 
            // LabelNama
            // 
            LabelNama.AutoSize = true;
            LabelNama.Location = new Point(118, 209);
            LabelNama.Name = "LabelNama";
            LabelNama.Size = new Size(52, 21);
            LabelNama.TabIndex = 2;
            LabelNama.Text = "Nama";
            // 
            // TextNama
            // 
            TextNama.Location = new Point(183, 209);
            TextNama.Name = "TextNama";
            TextNama.Size = new Size(352, 29);
            TextNama.TabIndex = 3;
            TextNama.TextChanged += TextNama_TextChanged;
            // 
            // buttonSubmit
            // 
            buttonSubmit.Location = new Point(183, 472);
            buttonSubmit.Name = "buttonSubmit";
            buttonSubmit.Size = new Size(105, 39);
            buttonSubmit.TabIndex = 10;
            buttonSubmit.Text = "Submit";
            buttonSubmit.UseVisualStyleBackColor = true;
            buttonSubmit.Click += buttonSubmit_Click;
            // 
            // buttonHapus
            // 
            buttonHapus.Location = new Point(430, 472);
            buttonHapus.Name = "buttonHapus";
            buttonHapus.Size = new Size(105, 39);
            buttonHapus.TabIndex = 11;
            buttonHapus.Text = "Hapus";
            buttonHapus.UseVisualStyleBackColor = true;
            // 
            // labelHp
            // 
            labelHp.AutoSize = true;
            labelHp.Location = new Point(77, 254);
            labelHp.Name = "labelHp";
            labelHp.Size = new Size(84, 21);
            labelHp.TabIndex = 12;
            labelHp.Text = "Nomor Hp";
            // 
            // labelalamat
            // 
            labelalamat.AutoSize = true;
            labelalamat.Location = new Point(104, 315);
            labelalamat.Name = "labelalamat";
            labelalamat.Size = new Size(59, 21);
            labelalamat.TabIndex = 14;
            labelalamat.Text = "Alamat";
            // 
            // richalamat
            // 
            richalamat.Location = new Point(183, 315);
            richalamat.Name = "richalamat";
            richalamat.Size = new Size(352, 75);
            richalamat.TabIndex = 15;
            richalamat.Text = "";
            richalamat.TextChanged += richalamat_TextChanged;
            // 
            // txtnohp
            // 
            txtnohp.Location = new Point(183, 254);
            txtnohp.Name = "txtnohp";
            txtnohp.Size = new Size(352, 29);
            txtnohp.TabIndex = 18;
            // 
            // txtkode
            // 
            txtkode.Location = new Point(183, 158);
            txtkode.Name = "txtkode";
            txtkode.Size = new Size(352, 29);
            txtkode.TabIndex = 20;
            txtkode.TextChanged += textBox1_TextChanged_2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(56, 158);
            label2.Name = "label2";
            label2.Size = new Size(108, 21);
            label2.TabIndex = 19;
            label2.Text = "Kode Anggota";
            // 
            // date
            // 
            date.Format = DateTimePickerFormat.Custom;
            date.Location = new Point(183, 420);
            date.Name = "date";
            date.Size = new Size(352, 29);
            date.TabIndex = 21;
            date.ValueChanged += date_ValueChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(65, 425);
            label3.Name = "label3";
            label3.Size = new Size(108, 21);
            label3.TabIndex = 22;
            label3.Text = "Tanggal daftar";
            label3.Click += label3_Click;
            // 
            // button1
            // 
            button1.Location = new Point(12, 98);
            button1.Name = "button1";
            button1.Size = new Size(105, 39);
            button1.TabIndex = 23;
            button1.Text = "Kembali";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // labeljudul
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(720, 793);
            Controls.Add(button1);
            Controls.Add(label3);
            Controls.Add(date);
            Controls.Add(txtkode);
            Controls.Add(label2);
            Controls.Add(txtnohp);
            Controls.Add(richalamat);
            Controls.Add(labelalamat);
            Controls.Add(labelHp);
            Controls.Add(buttonHapus);
            Controls.Add(buttonSubmit);
            Controls.Add(TextNama);
            Controls.Add(LabelNama);
            Controls.Add(label1);
            Controls.Add(panel1);
            Name = "labeljudul";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Panel panel1;
        private Label LabelNama;
        private TextBox TextNama;
        private Button buttonSubmit;
        private Button buttonHapus;
        private TextBox txtkode;
        private Label labelHp;
        private Label labelalamat;
        private RichTextBox richalamat;
        private TextBox txtnohp;
        private Label label2;
        private DateTimePicker date;
        private Label label3;
        private Button button1;
    }
}
