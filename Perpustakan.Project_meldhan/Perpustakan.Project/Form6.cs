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
    public partial class Form6 : Form
    {
        public Form6()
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

                txtidanggota.Text =
                    row.Cells["id_anggota"].Value == DBNull.Value
                    ? ""
                    : row.Cells["id_anggota"].Value.ToString();

                txtstatus.Text =
                    row.Cells["status"].Value == DBNull.Value
                    ? ""
                    : row.Cells["status"].Value.ToString();

                txtidpeminjaman.Text =
                    row.Cells["id_peminjaman"].Value == DBNull.Value
                    ? ""
                    : row.Cells["id_peminjaman"].Value.ToString();

                if (row.Cells["tanggal_pinjam"].Value != DBNull.Value)
                {
                    datepinjam.Value = Convert.ToDateTime(
                        row.Cells["tanggal_pinjam"].Value);
                }

                if (row.Cells["tanggal_jatuh_tempo"].Value != DBNull.Value)
                {
                    datejthtempo.Value = Convert.ToDateTime(
                        row.Cells["tanggal_jatuh_tempo"].Value);
                }
            }
        }

        private void TampilkanData()
        {
            try
            {
                using (MySqlConnection conn = Database.GetConnection())
                {
                    conn.Open();

                    string query = "SELECT * FROM peminjaman";

                    MySqlDataAdapter adapter =
                        new MySqlDataAdapter(query, conn);

                    DataTable dt = new DataTable();

                    adapter.Fill(dt);

                    dgvData.DataSource = dt;
                    dgvData.Columns["tanggal_pinjam"].DefaultCellStyle.Format = "dd-MM-yyyy";
                    dgvData.Columns["tanggal_jatuh_tempo"].DefaultCellStyle.Format = "dd-MM-yyyy";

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
            Form7 form7 = new Form7();
            form7.Show();
            this.Hide();
        }

        private void txtidanggota_TextChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void btnhapus_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtidanggota.Text))
            {
                MessageBox.Show("Pilih data buku yang ingin dihapus!");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Apakah Anda yakin ingin menghapus data buku ini?",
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

                        string query = "DELETE FROM peminjaman WHERE id_peminjaman = @id";

                        using (MySqlCommand cmd = new MySqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@id", txtidpeminjaman.Text);

                            int affectedRows = cmd.ExecuteNonQuery();

                            if (affectedRows > 0)
                            {
                                MessageBox.Show("Data peminjaman berhasil dihapus!");
                            }
                            else
                            {
                                MessageBox.Show("Data peminjaman tidak ditemukan!");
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

        private void BersihkanForm()
        {
            txtidanggota.Clear();
            txtidpeminjaman.Clear();
            txtstatus.Clear();
            datejthtempo.ResetText();
            datepinjam.ResetText();
        }

        private void btnedit_Click(object sender, EventArgs e)
        {

        }

        private void btnedit_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtidpeminjaman.Text))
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

                        string query = @"UPDATE peminjaman SET
                        id_anggota = @idanggota,
                        tanggal_pinjam = @tglpinjam,
                        tanggal_jatuh_tempo = @tgljatuh,
                        status = @status
                        WHERE id_peminjaman = @id";

                        using (MySqlCommand cmd = new MySqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@idanggota", txtidanggota.Text);

                            cmd.Parameters.Add("@tglpinjam", MySqlDbType.Date)
                                .Value = datepinjam.Value.Date;

                            cmd.Parameters.Add("@tgljatuh", MySqlDbType.Date)
                                .Value = datejthtempo.Value.Date;

                            cmd.Parameters.AddWithValue("@status", txtstatus.Text);
                            cmd.Parameters.AddWithValue("@id", txtidpeminjaman.Text);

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


        private void TambahData()
        {
            using (MySqlConnection conn = Database.GetConnection())
            {
                conn.Open();

                string query = @"INSERT INTO peminjaman
            (id_anggota, tanggal_pinjam, tanggal_jatuh_tempo, status)
            VALUES
            (@idanggota, @tglpinjam, @tgljatuh, @status)";

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@idanggota", txtidanggota.Text);

                    cmd.Parameters.Add("@tglpinjam", MySqlDbType.Date)
                        .Value = datepinjam.Value.Date;

                    cmd.Parameters.Add("@tgljatuh", MySqlDbType.Date)
                        .Value = datejthtempo.Value.Date;

                    cmd.Parameters.AddWithValue("@status", txtstatus.Text);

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
