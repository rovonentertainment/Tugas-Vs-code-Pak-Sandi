using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using SistemInformasiPerpustakaan.Config;

namespace Perpustakan.Project
{
    public partial class Form7 : Form
    {
        public Form7()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form3 form3 = new Form3();
            form3.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form4 form4 = new Form4();
            form4.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form5 form5 = new Form5();
            form5.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form6 form6 = new Form6();
            form6.Show();
            this.Hide();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            TampilkanData();
        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvData.Rows[e.RowIndex];

                txtidpeminjaman.Text = row.Cells["id_peminjaman"].Value.ToString();

                datetglkembali.Value = Convert.ToDateTime(
                    row.Cells["tanggal_kembali"].Value
                );

                txtdenda.Text = row.Cells["denda"].Value.ToString();

            }
        }
        private void TampilkanData()
        {
            try
            {
                using (MySqlConnection conn = Database.GetConnection())
                {
                    conn.Open();

                    string query = "SELECT * FROM pengembalian";

                    MySqlDataAdapter adapter =
                        new MySqlDataAdapter(query, conn);

                    DataTable dt = new DataTable();

                    adapter.Fill(dt);

                    dgvData.DataSource = dt;
                    dgvData.Columns["tanggal_kembali"]
                        .DefaultCellStyle.Format = "dd-MM-yyyy";

                    MessageBox.Show("Data berhasil ditampilkan!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Gagal menampilkan data: " + ex.Message
                );
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {

        }

        private void btnedit_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtdenda.Text))
            {
                MessageBox.Show("Pilih data peminjaman terlebih dahulu!");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Apakah Anda yakin ingin memperbarui data ini?",
                "Konfirmasi Update",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                try
                {
                    using (MySqlConnection conn = Database.GetConnection())
                    {
                        conn.Open();

                        string query = @"UPDATE pengembalian SET
                        id_peminjaman = @idpeminjaman,
                        tanggal_kembali = @tglkembali,
                        denda = @denda
                        WHERE id_pengembalian = @id";

                        using (MySqlCommand cmd = new MySqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@idpeminjaman", txtidpeminjaman.Text);

                            cmd.Parameters.Add("@tglkembali", MySqlDbType.Date)
                                .Value = datetglkembali.Value.Date;
                            cmd.Parameters.AddWithValue("@denda", txtdenda.Text);
                            cmd.Parameters.AddWithValue("@id", txtidpengembalian.Text);

                            int affectedRows = cmd.ExecuteNonQuery();

                            if (affectedRows > 0)
                            {
                                MessageBox.Show("Data peminjaman berhasil diperbarui!");
                            }
                            else
                            {
                                MessageBox.Show("Tidak ada data yang diperbarui!");
                            }
                        }
                    }

                    TampilkanData();
                    BersihkanForm();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Gagal memperbarui data: " + ex.Message);
                }
            }
        }

        private void BersihkanForm()
        {
            txtidpengembalian.Clear();
            txtidpeminjaman.Clear();
            txtdenda.Clear();
            datetglkembali.ResetText();

        }

        private void btnhapus_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtidpengembalian.Text))
            {
                MessageBox.Show("Pilih data pengembalian yang ingin dihapus!");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Apakah Anda yakin ingin menghapus data pengembalian ini?",
                "Konfirmasi Hapus",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result == DialogResult.Yes)
            {
                try
                {
                    using (MySqlConnection conn = Database.GetConnection())
                    {
                        conn.Open();

                        string query = "DELETE FROM pengembalian WHERE id_pengembalian = @id";

                        using (MySqlCommand cmd = new MySqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@id", txtidpengembalian.Text);

                            int affectedRows = cmd.ExecuteNonQuery();

                            if (affectedRows > 0)
                            {
                                MessageBox.Show("Data pengembalian berhasil dihapus!");
                            }
                            else
                            {
                                MessageBox.Show("Data pengembalian tidak ditemukan!");
                            }
                        }
                    }

                    TampilkanData();
                    BersihkanForm();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Gagal menghapus data: " + ex.Message);
                }
            }
        }

        private void TambahData()
        {
            using (MySqlConnection conn = Database.GetConnection())
            {
                conn.Open();

                string query = @"INSERT INTO pengembalian
            (id_peminjaman, tanggal_kembali, denda)
            VALUES
            (@idpeminjaman, @tglkembali, @denda)";

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@idpeminjaman", txtidpeminjaman.Text);

                    cmd.Parameters.Add("@tglkembali", MySqlDbType.Date)
                        .Value = datetglkembali.Value.Date;

                    cmd.Parameters.AddWithValue("@denda", txtdenda.Text);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show(
                        "Data peminjaman berhasil ditambahkan!",
                        "Informasi",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
            }
        }

        private void btntambah_Click(object sender, EventArgs e)
        {
            try
            {
                TambahData();
                TampilkanData();
                BersihkanForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal menambahkan data: " + ex.Message);
            }
        }
    }
}
