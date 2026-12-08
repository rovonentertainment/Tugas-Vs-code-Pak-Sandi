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
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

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

        }
        private void TampilkanData()
        {
            try
            {
                using (MySqlConnection conn = Database.GetConnection())
                {
                    conn.Open();

                    string query = "SELECT * FROM anggota";

                    MySqlDataAdapter adapter =
                        new MySqlDataAdapter(query, conn);

                    DataTable dt = new DataTable();

                    adapter.Fill(dt);

                    dgvData.DataSource = dt;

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

        private void button5_Click(object sender, EventArgs e)
        {
            Form7 form7 = new Form7();
            form7.Show();
            this.Hide();
        }

        private void btntambah_Click(object sender, EventArgs e)
        {
            labeljudul labeljudul = new labeljudul();
            labeljudul.Show();
            this.Hide();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void dgvData_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvData.Rows[e.RowIndex];

                txtidanggota.Text = row.Cells["id_anggota"].Value.ToString();
                txtnama.Text = row.Cells["nama"].Value.ToString();
                txtalamat.Text = row.Cells["alamat"].Value.ToString();
            }
        }


        private void btnedit_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtidanggota.Text))
            {
                MessageBox.Show("Pilih data anggota terlebih dahulu!");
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

                        string query = @"UPDATE anggota SET
                                nama = @nama,
                                alamat = @alamat
                                WHERE id_anggota = @id";

                        using (MySqlCommand cmd = new MySqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@id", txtidanggota.Text);
                            cmd.Parameters.AddWithValue("@nama", txtnama.Text);
                            cmd.Parameters.AddWithValue("@alamat", txtalamat.Text);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show("Data anggota berhasil diperbarui!");

                    TampilkanData();
                    BersihkanForm();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Gagal memperbarui data: " + ex.Message);
                }
            }
        }

        private void txtnNama_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnhapus_Click(object sender, EventArgs e)
        {
            {
                if (string.IsNullOrWhiteSpace(txtidanggota.Text))
                {
                    MessageBox.Show("Pilih data anggota yang ingin dihapus!");
                    return;
                }

                DialogResult result = MessageBox.Show(
                    "Apakah Anda yakin ingin menghapus data anggota ini?",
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

                            string query = "DELETE FROM anggota WHERE id_anggota = @id";

                            using (MySqlCommand cmd = new MySqlCommand(query, conn))
                            {
                                cmd.Parameters.AddWithValue("@id", txtidanggota.Text);

                                int affectedRows = cmd.ExecuteNonQuery();

                                if (affectedRows > 0)
                                {
                                    MessageBox.Show("Data anggota berhasil dihapus!");
                                }
                                else
                                {
                                    MessageBox.Show("Data anggota tidak ditemukan!");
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
        }
        private void BersihkanForm()
        {
            txtidanggota.Clear();
            txtnama.Clear();
            txtalamat.Clear();
        }
    }
}
