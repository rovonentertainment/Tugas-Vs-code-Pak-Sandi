using MySql.Data.MySqlClient;
using SistemInformasiPerpustakaan.Config;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Perpustakan.Project
{
    public partial class labeljudul : Form
    {
        public labeljudul()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click_1(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void label2_Click_4(object sender, EventArgs e)
        {

        }

        private void buttonSubmit_Click(object sender, EventArgs e)
        {
            TambahData();
        }

        private void richalamat_TextChanged(object sender, EventArgs e)
        {

        }

        private void rtbhasil_TextChanged(object sender, EventArgs e)
        {

        }

        private void cmbJurusan_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged_2(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
        private void TambahData()
        {
            using (MySqlConnection conn = Database.GetConnection())
            {
                conn.Open();

                string query = @"INSERT INTO anggota
        (kode_anggota, nama, alamat, no_telepon, tanggal_daftar)
        VALUES
        (@kode, @nama, @alamat, @nohp, @tgldaftar)";

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@kode", txtkode.Text);
                    cmd.Parameters.AddWithValue("@nama", TextNama.Text);
                    cmd.Parameters.AddWithValue("@alamat", richalamat.Text);
                    cmd.Parameters.AddWithValue("@nohp", txtnohp.Text);

                    cmd.Parameters.Add("@tgldaftar", MySqlDbType.Date)
                        .Value = date.Value.Date;

                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Data berhasil ditambahkan!");
            HapusData();
        }

        private void HapusData()
        {
            TextNama.Text = "";
            txtkode.Text = "";
            txtnohp.Text = "";
            richalamat.Text = "";
            date.Text = "";
        }

        private void TextNama_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form3 form3 = new Form3();
            form3.Show();
            this.Hide();

        }

        private void date_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}
