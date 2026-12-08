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
    public partial class Form5 : Form
    {
        public Form5()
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

                txtisbn.Text = row.Cells["isbn"].Value.ToString();
                txtjudul.Text = row.Cells["judul"].Value.ToString();
                txtpenerbit.Text = row.Cells["penerbit"].Value.ToString();
                txtpengarang.Text = row.Cells["pengarang"].Value.ToString();
                txtthnterbit.Text = row.Cells["tahun_terbit"].Value.ToString();
                txtstok.Text = row.Cells["stok"].Value.ToString();
                txtid.Text = row.Cells["id_buku"].Value.ToString();
            }
        }
        private void TampilkanData()
        {
            try
            {
                using (MySqlConnection conn = Database.GetConnection())
                {
                    conn.Open();

                    string query = "SELECT * FROM buku";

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

        private void BersihkanForm()
        {
            txtid.Clear();
            txtisbn.Clear();
            txtjudul.Clear();
            txtpenerbit.Clear();
            txtpengarang.Clear();
            txtstok.Clear();
            txtthnterbit.Clear();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click_1(object sender, EventArgs e)
        {
            Form7 form7 = new Form7();
            form7.Show();
            this.Hide();
        }

        private void TambahData()
        {
            using (MySqlConnection conn = Database.GetConnection())
            {
                conn.Open();

                string query = @"INSERT INTO buku (isbn,judul,pengarang,penerbit,tahun_terbit,stok) 
                VALUES (@isbn,@judul,@pengarang,@penerbit,@tahun,@stok)";

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@isbn", txtisbn.Text);
                    cmd.Parameters.AddWithValue("@judul", txtjudul.Text);
                    cmd.Parameters.AddWithValue("@pengarang", txtpengarang.Text);
                    cmd.Parameters.AddWithValue("@penerbit", txtpenerbit.Text);
                    cmd.Parameters.AddWithValue("@tahun", txtthnterbit.Text);
                    cmd.Parameters.AddWithValue("@stok", txtstok.Text);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show(
                        "Data kategori berhasil ditambahkan!",
                        "Informasi",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
            }
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void btntambah_Click(object sender, EventArgs e)
        {
            TambahData();
        }

        private void btnedit_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtid.Text))
            {
                MessageBox.Show("Pilih data buku terlebih dahulu!");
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

                        string query = @"UPDATE buku SET
                                isbn = @isbn,
                                judul = @judul,
                                pengarang = @pengarang,
                                penerbit = @penerbit,
                                tahun_terbit = @tahun,
                                stok = @stok
                                WHERE id_kategori = @id";

                        using (MySqlCommand cmd = new MySqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@isbn", txtisbn.Text);
                            cmd.Parameters.AddWithValue("@judul", txtjudul.Text);
                            cmd.Parameters.AddWithValue("@pengarang", txtpengarang.Text);
                            cmd.Parameters.AddWithValue("@penerbit", txtpenerbit.Text);
                            cmd.Parameters.AddWithValue("@tahun", txtthnterbit.Text);
                            cmd.Parameters.AddWithValue("@stok", txtstok.Text);
                            cmd.Parameters.AddWithValue("@id", txtid.Text);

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

        private void btnhapus_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtid.Text))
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

                        string query = "DELETE FROM buku WHERE id_buku = @id";

                        using (MySqlCommand cmd = new MySqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@id", txtid.Text);

                            int affectedRows = cmd.ExecuteNonQuery();

                            if (affectedRows > 0)
                            {
                                MessageBox.Show("Data kategori berhasil dihapus!");
                            }
                            else
                            {
                                MessageBox.Show("Data kategori tidak ditemukan!");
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
}
