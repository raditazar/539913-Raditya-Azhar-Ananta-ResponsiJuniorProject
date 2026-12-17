namespace _539913_responsi_junpro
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
            groupBox1 = new GroupBox();
            chkKontrak = new ComboBox();
            cbProyek = new ComboBox();
            label4 = new Label();
            label3 = new Label();
            txtNama = new TextBox();
            label2 = new Label();
            groupBox2 = new GroupBox();
            numBug = new TextBox();
            label5 = new Label();
            label6 = new Label();
            numFitur = new TextBox();
            label7 = new Label();
            btnTambah = new Button();
            btnUbah = new Button();
            btnHapus = new Button();
            groupBox3 = new GroupBox();
            dataGridView1 = new DataGridView();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(337, 42);
            label1.Name = "label1";
            label1.Size = new Size(63, 15);
            label1.TabIndex = 0;
            label1.Text = "[App Title]";
            label1.Click += label1_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(chkKontrak);
            groupBox1.Controls.Add(cbProyek);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(txtNama);
            groupBox1.Controls.Add(label2);
            groupBox1.Location = new Point(12, 93);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(764, 108);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "DATA DEVELOPER";
            groupBox1.Enter += groupBox1_Enter;
            // 
            // chkKontrak
            // 
            chkKontrak.FormattingEnabled = true;
            chkKontrak.Location = new Point(119, 78);
            chkKontrak.Name = "chkKontrak";
            chkKontrak.Size = new Size(233, 23);
            chkKontrak.TabIndex = 5;
            // 
            // cbProyek
            // 
            cbProyek.FormattingEnabled = true;
            cbProyek.Location = new Point(119, 50);
            cbProyek.Name = "cbProyek";
            cbProyek.Size = new Size(233, 23);
            cbProyek.TabIndex = 4;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(9, 78);
            label4.Name = "label4";
            label4.Size = new Size(89, 15);
            label4.TabIndex = 3;
            label4.Text = "Status Kontrak: ";
            label4.Click += label4_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(9, 50);
            label3.Name = "label3";
            label3.Size = new Size(75, 15);
            label3.TabIndex = 2;
            label3.Text = "Pilih Proyek: ";
            // 
            // txtNama
            // 
            txtNama.Location = new Point(119, 21);
            txtNama.Name = "txtNama";
            txtNama.Size = new Size(233, 23);
            txtNama.TabIndex = 1;
            txtNama.TextChanged += txtNama_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(9, 24);
            label2.Name = "label2";
            label2.Size = new Size(104, 15);
            label2.TabIndex = 0;
            label2.Text = "Nama Developer  :";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(numBug);
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(numFitur);
            groupBox2.Controls.Add(label7);
            groupBox2.Location = new Point(12, 219);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(764, 75);
            groupBox2.TabIndex = 4;
            groupBox2.TabStop = false;
            groupBox2.Text = "DATA KINERJA";
            // 
            // numBug
            // 
            numBug.Location = new Point(119, 47);
            numBug.Name = "numBug";
            numBug.Size = new Size(233, 23);
            numBug.TabIndex = 4;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(9, 78);
            label5.Name = "label5";
            label5.Size = new Size(0, 15);
            label5.TabIndex = 3;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(9, 50);
            label6.Name = "label6";
            label6.Size = new Size(72, 15);
            label6.TabIndex = 2;
            label6.Text = "Jumlah Bug:";
            // 
            // numFitur
            // 
            numFitur.Location = new Point(119, 21);
            numFitur.Name = "numFitur";
            numFitur.Size = new Size(233, 23);
            numFitur.TabIndex = 1;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(9, 24);
            label7.Name = "label7";
            label7.Size = new Size(75, 15);
            label7.TabIndex = 0;
            label7.Text = "Fitur Selesai: ";
            label7.Click += label7_Click;
            // 
            // btnTambah
            // 
            btnTambah.Location = new Point(12, 300);
            btnTambah.Name = "btnTambah";
            btnTambah.Size = new Size(200, 23);
            btnTambah.TabIndex = 5;
            btnTambah.Text = "INSERT";
            btnTambah.UseVisualStyleBackColor = true;
            // 
            // btnUbah
            // 
            btnUbah.Location = new Point(276, 300);
            btnUbah.Name = "btnUbah";
            btnUbah.Size = new Size(200, 23);
            btnUbah.TabIndex = 6;
            btnUbah.Text = "UPDATE";
            btnUbah.UseVisualStyleBackColor = true;
            btnUbah.Click += btnUbah_Click;
            // 
            // btnHapus
            // 
            btnHapus.Location = new Point(576, 300);
            btnHapus.Name = "btnHapus";
            btnHapus.Size = new Size(200, 23);
            btnHapus.TabIndex = 7;
            btnHapus.Text = "DELETE";
            btnHapus.UseVisualStyleBackColor = true;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(dataGridView1);
            groupBox3.Controls.Add(label8);
            groupBox3.Controls.Add(label9);
            groupBox3.Controls.Add(label10);
            groupBox3.Location = new Point(12, 329);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(764, 109);
            groupBox3.TabIndex = 5;
            groupBox3.TabStop = false;
            groupBox3.Text = "DATA PERFORMA TIM";
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(0, 22);
            dataGridView1.MultiSelect = false;
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(764, 87);
            dataGridView1.TabIndex = 4;
            dataGridView1.CellClick += dataGridView1_CellContentClick;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(9, 78);
            label8.Name = "label8";
            label8.Size = new Size(0, 15);
            label8.TabIndex = 3;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(9, 50);
            label9.Name = "label9";
            label9.Size = new Size(0, 15);
            label9.TabIndex = 2;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(9, 24);
            label10.Name = "label10";
            label10.Size = new Size(0, 15);
            label10.TabIndex = 0;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(groupBox3);
            Controls.Add(btnHapus);
            Controls.Add(btnUbah);
            Controls.Add(btnTambah);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private GroupBox groupBox1;
        private Label label4;
        private Label label3;
        private TextBox txtNama;
        private Label label2;
        private GroupBox groupBox2;
        private Label label5;
        private Label label6;
        private TextBox numFitur;
        private Label label7;
        private Button btnTambah;
        private Button btnUbah;
        private Button btnHapus;
        private GroupBox groupBox3;
        private DataGridView dataGridView1;
        private Label label8;
        private Label label9;
        private Label label10;
        private TextBox numBug;
        private ComboBox chkKontrak;
        private ComboBox cbProyek;
    }
}
