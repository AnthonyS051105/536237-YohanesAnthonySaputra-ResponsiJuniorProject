using System;
using System.Data;
using System.Windows.Forms;
using Npgsql;

namespace Responsi2
{
    public partial class Form1 : Form
    {
        private string cs = "Host=localhost;Port=5432;Username=postgres;Password=informatika;Database=responsi2";
        private NpgsqlConnection conn;
        private NpgsqlCommand cmd;
        private string sql;
        private int idDipilih = 0;

        public Form1()
        {
            InitializeComponent();
            Load += Form1_Load;
            btnInsert.Click += btnInsert_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            dgvData.CellClick += dgvData_CellClick;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            conn = new NpgsqlConnection(cs);
            try
            {
                conn.Open();
                sql = "select id_proyek, nama_proyek from proyek order by id_proyek";
                cmd = new NpgsqlCommand(sql, conn);
                var dt = new DataTable();
                using (var rd = cmd.ExecuteReader()) dt.Load(rd);
                conn.Close();

                cbProyek.DisplayMember = "nama_proyek";
                cbProyek.ValueMember = "id_proyek";
                cbProyek.DataSource = dt;
                Tampil();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
            finally { conn.Close(); }
        }

        private void Tampil()
        {
            var dt = new DataTable();
            try
            {
                conn.Open();
                sql = "select * from st_select()";
                cmd = new NpgsqlCommand(sql, conn);
                using (var rd = cmd.ExecuteReader()) dt.Load(rd);
            }
            finally { conn.Close(); }

            dgvData.DataSource = dt;
            dgvData.ClearSelection();
            idDipilih = 0;
            txtNama.Clear(); txtFitur.Clear(); txtBug.Clear();
            cbProyek.SelectedIndex = -1;
            cbProyek.SelectedIndex = -1;
            cbStatus.SelectedIndex = -1;
        }

        private Developer BacaInput()
        {
            if (cbProyek.SelectedIndex < 0 || cbStatus.SelectedIndex < 0)
                throw new ArgumentException("Pilih proyek dan status kontrak");

            return new Developer
            {
                Nama = txtNama.Text,
                IdProyek = (int)cbProyek.SelectedValue,
                Status = cbStatus.Text,
                Fitur = int.Parse(txtFitur.Text),
                Bug = int.Parse(txtBug.Text)
            };
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            try
            {
                Developer d = BacaInput();
                conn.Open();
                sql = "select st_insert(@nama, @proyek, @status, @fitur, @bug)";
                cmd = new NpgsqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("nama", d.Nama);
                cmd.Parameters.AddWithValue("proyek", d.IdProyek);
                cmd.Parameters.AddWithValue("status", d.Status);
                cmd.Parameters.AddWithValue("fitur", d.Fitur);
                cmd.Parameters.AddWithValue("bug", d.Bug);
                if (Convert.ToInt32(cmd.ExecuteScalar()) == 1) MessageBox.Show("Berhasil");
                else MessageBox.Show("Gagal");
                conn.Close();
                Tampil();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
            finally { conn.Close(); }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (idDipilih == 0) { MessageBox.Show("Pilih baris dulu"); return; }
            try
            {
                Developer d = BacaInput();
                conn.Open();
                sql = "select st_update(@id, @nama, @proyek, @status, @fitur, @bug)";
                cmd = new NpgsqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("id", idDipilih);
                cmd.Parameters.AddWithValue("nama", d.Nama);
                cmd.Parameters.AddWithValue("proyek", d.IdProyek);
                cmd.Parameters.AddWithValue("status", d.Status);
                cmd.Parameters.AddWithValue("fitur", d.Fitur);
                cmd.Parameters.AddWithValue("bug", d.Bug);
                if (Convert.ToInt32(cmd.ExecuteScalar()) == 1) MessageBox.Show("Berhasil");
                else MessageBox.Show("Gagal");
                conn.Close();
                Tampil();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
            finally { conn.Close(); }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (idDipilih == 0) { MessageBox.Show("Pilih baris dulu"); return; }
            if (MessageBox.Show("Hapus data?", "Konfirmasi", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            try
            {
                conn.Open();
                sql = "select st_delete(@id)";
                cmd = new NpgsqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("id", idDipilih);
                if (Convert.ToInt32(cmd.ExecuteScalar()) == 1) MessageBox.Show("Berhasil");
                else MessageBox.Show("Gagal");
                conn.Close();
                Tampil();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
            finally { conn.Close(); }
        }

        private void dgvData_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var r = dgvData.Rows[e.RowIndex];
            idDipilih = (int)r.Cells["id_dev"].Value;
            txtNama.Text = r.Cells["nama_dev"].Value.ToString();
            cbProyek.SelectedValue = r.Cells["id_proyek"].Value;
            cbStatus.SelectedItem = r.Cells["status_kontrak"].Value.ToString();
            txtFitur.Text = r.Cells["fitur_selesai"].Value.ToString();
            txtBug.Text = r.Cells["jumlah_bug"].Value.ToString();
        }
    }

    public class Person
    {
        private string _nama = "";
        public string Nama
        {
            get => _nama;
            set
            {
                if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Nama wajib diisi");
                _nama = value;
            }
        }
    }

    public class Developer : Person
    {
        private int _fitur, _bug;
        public int IdProyek { get; set; }
        public string Status { get; set; }
        public int Fitur
        {
            get => _fitur;
            set { if (value < 0) throw new ArgumentException("Fitur tidak boleh negatif"); _fitur = value; }
        }
        public int Bug
        {
            get => _bug;
            set { if (value < 0) throw new ArgumentException("Bug tidak boleh negatif"); _bug = value; }
        }
    }
}