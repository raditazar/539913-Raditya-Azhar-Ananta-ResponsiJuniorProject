using Npgsql;
using System;
using System.Data;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;
namespace _539913_responsi_junpro
{

    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            conn = new NpgsqlConnection(connstring);
        }
        private NpgsqlConnection conn;
        string connstring = "Host=localhost;Port=5432;Username=postgres;Password=informatika;Database=responsi-junpro";
        public DataTable dt;
        public static NpgsqlCommand cmd;
        private string sql = null;
        private DataGridViewRow r;

        int? pilihan;
        private object grid;

        NpgsqlConnection Buka()
        {
            var c = new NpgsqlConnection(Environment.GetEnvironmentVariable("JP_DB")
                ?? throw new InvalidOperationException("JP_DB belum diatur"));
            try { c.Open(); return c; }
            catch { c.Dispose(); throw; }
        }

        void Coba(Action aksi)
        {
            try { aksi(); }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        Developer Input()
        {
            if (cbProyek.SelectedValue is not int p)
                throw new ArgumentException("Pilih proyek");
            return new Developer
            {
                Id = pilihan ?? 0,
                Nama = txtNama.Text,
                Fitur = (int)numFitur.Value,
                Bug = (int)numBug.Value,
                IdProyek = p
            };
        }

        DataTable Baca(string sql)
        {
            using var c = Buka();
            using var a = new NpgsqlDataAdapter(sql, c);
            var t = new DataTable();
            a.Fill(t);
            return t;
        }

        void Form1_Load(object? sender, EventArgs e) => Coba(() =>
        {
            cbProyek.DisplayMember = "nama_proyek";
            cbProyek.ValueMember = "id_proyek";
            cbProyek.DataSource = Baca("SELECT id_proyek, nama_proyek FROM proyek ORDER BY nama_proyek");
            Muat();
        });

        void Muat()
        {
            pilihan = null;
            grid.DataSource = Baca(@"SELECT d.*, p.nama_proyek FROM developer d
        JOIN proyek p ON p.id_proyek=d.id_proyek ORDER BY d.id_dev");
            grid.ClearSelection();
            txtNama.Clear();
            numFitur.Value = numBug.Value = 0;
            cbProyek.SelectedIndex = -1;
            lblSkor.Text = "";
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void txtNama_TextChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnUbah_Click(object sender, EventArgs e)
        {
           
        }

        void Simpan(string sql, Developer d)
        {
            using var c = Buka();
            using var cmd = new NpgsqlCommand(sql, c);
            cmd.Parameters.AddWithValue("n", d.Nama);
            cmd.Parameters.AddWithValue("k", d.Kontrak);
            cmd.Parameters.AddWithValue("f", d.Fitur);
            cmd.Parameters.AddWithValue("b", d.Bug);
            cmd.Parameters.AddWithValue("p", d.IdProyek);
            if (d.Id != 0) cmd.Parameters.AddWithValue("id_dev", d.Id);
            if (cmd.ExecuteNonQuery() != 1)
                throw new InvalidOperationException("Baris berubah, muat ulang");
        }

        void Tambah(object? sender, EventArgs e) => Coba(() => {
            var d = Input();
            d.Id = 0;
            Simpan(@"INSERT INTO developer(nama_dev,status_kontrak,fitur_selesai,jumlah_bug,id_proyek)
             VALUES (@n,@k,@f,@b,@p)", d);
            Muat();
        });

        void Pilih(object? sender, DataGridViewCellEventArgs e) => Coba(() => {
            if (e.RowIndex < 0) return;
            var r = grid.Rows[e.RowIndex].Cells;
            pilihan = null;
            txtNama.Text = (string)r["nama"].Value;
            numFitur = (int)r["fitur"].Value;
            numBug = (int)r["bug"].Value;
            cbProyek.SelectedValue = (int)r["id_proyek"].Value;
            pilihan = (int)r["id"].Value;
            Tambahkan TampilSkor(Input()); pada langkah 13
        });

        void Ubah(object? sender, EventArgs e) => Coba(() => {
            if (pilihan == null) { MessageBox.Show("Pilih baris"); return; }
            Simpan(@"UPDATE developer SET nama_dev=@n, status_kontrak=@k, fitur_selesai=@f,
             jumlah_bug=@b, id_proyek=@p WHERE id_dev=@id", Input());
            Muat();
        });

        void Hapus(object? sender, EventArgs e) => Coba(() => {
            if (pilihan is not int id) { MessageBox.Show("Pilih baris"); return; }
            if (MessageBox.Show($"Hapus ID {id}?", "Konfirmasi",
                MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            using var c = Buka();
            using var cmd = new NpgsqlCommand("DELETE FROM developer WHERE id_dev=@id", c);
            cmd.Parameters.AddWithValue("id_dev", id);
            if (cmd.ExecuteNonQuery() != 1) MessageBox.Show("Data sudah berubah");
            Muat();
        });




    }
}
