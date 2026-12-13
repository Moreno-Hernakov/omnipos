using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Windows.Forms;
using OmniPos.Forms;
using OmniPos.Models;
using OmniPos.Services;

namespace OmniPos.Controls
{
    // Satu halaman dua tab: data cabang dan data pengguna (khusus Super Admin).
    public partial class UcPengaturanPengguna : UserControl
    {
        private readonly CabangService cabangService = new CabangService();
        private readonly PenggunaService penggunaService = new PenggunaService();
        private readonly PengaturanService pengaturanService = new PengaturanService();

        private List<Cabang> daftarCabang = new List<Cabang>();
        private List<User> daftarPengguna = new List<User>();
        private bool multiBranch;
        private int cabangTerpilihId;
        private bool cabangTerpilihPusat;
        private int penggunaTerpilihId;
        private bool sedangMemuat;

        public User PenggunaLogin { get; set; }

        public UcPengaturanPengguna()
        {
            InitializeComponent();
        }

        // Dipanggil shell setelah kontrol ditambahkan.
        public void MuatData()
        {
            try
            {
                PengaturanToko toko = pengaturanService.AmbilProfilToko();
                multiBranch = toko.EnableMultiBranch;
                daftarCabang = cabangService.AmbilSemua();
                daftarPengguna = penggunaService.AmbilSemua();
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Muat pengaturan pengguna gagal: " + ex.Message);
                labelPesanCabang.Text = "Data cabang tidak dapat dimuat. Periksa koneksi database.";
                labelPesanPengguna.Text = "Data pengguna tidak dapat dimuat. Periksa koneksi database.";
                return;
            }

            sedangMemuat = true;
            comboCabangPengguna.DataSource = null;
            comboCabangPengguna.DisplayMember = "NamaCabang";
            comboCabangPengguna.ValueMember = "Id";
            comboCabangPengguna.DataSource = daftarCabang;
            sedangMemuat = false;

            MuatGridCabang();
            MuatGridPengguna();

            if (!multiBranch)
            {
                labelInfoCabang.Text =
                    "Multi-cabang sedang dimatikan. Cabang baru tidak dapat ditambahkan; "
                    + "aktifkan kembali lewat menu Profil Toko.";
            }

            AturCabangBaru();
            AturPenggunaBaru();
        }

        private void MuatGridCabang()
        {
            sedangMemuat = true;
            gridCabang.Rows.Clear();

            for (int i = 0; i < daftarCabang.Count; i++)
            {
                Cabang cabang = daftarCabang[i];
                int indeks = gridCabang.Rows.Add(
                    cabang.NamaCabang,
                    cabang.Alamat,
                    cabang.NoTelp,
                    cabang.IsPusat ? "Ya" : "Tidak");

                gridCabang.Rows[indeks].Tag = cabang;
            }

            gridCabang.ClearSelection();
            sedangMemuat = false;
            AturTombolCabang();
        }

        private void MuatGridPengguna()
        {
            sedangMemuat = true;
            gridPengguna.Rows.Clear();

            for (int i = 0; i < daftarPengguna.Count; i++)
            {
                User pengguna = daftarPengguna[i];
                int indeks = gridPengguna.Rows.Add(
                    pengguna.Username,
                    pengguna.NamaLengkap,
                    pengguna.Role,
                    pengguna.NamaCabang,
                    pengguna.IsActive ? "Ya" : "Tidak");

                gridPengguna.Rows[indeks].Tag = pengguna;
            }

            gridPengguna.ClearSelection();
            sedangMemuat = false;
        }

        private void gridCabang_SelectionChanged(object sender, EventArgs e)
        {
            if (sedangMemuat || gridCabang.SelectedRows.Count == 0)
            {
                return;
            }

            Cabang cabang = gridCabang.SelectedRows[0].Tag as Cabang;

            if (cabang == null)
            {
                return;
            }

            cabangTerpilihId = cabang.Id;
            cabangTerpilihPusat = cabang.IsPusat;
            textBoxNamaCabang.Text = cabang.NamaCabang;
            textBoxAlamatCabang.Text = cabang.Alamat;
            textBoxTeleponCabang.Text = cabang.NoTelp;
            checkBoxPusat.Checked = cabang.IsPusat;
            labelPesanCabang.Text = "";
            AturTombolCabang();
        }

        private void gridPengguna_SelectionChanged(object sender, EventArgs e)
        {
            if (sedangMemuat || gridPengguna.SelectedRows.Count == 0)
            {
                return;
            }

            User pengguna = gridPengguna.SelectedRows[0].Tag as User;

            if (pengguna == null)
            {
                return;
            }

            penggunaTerpilihId = pengguna.Id;
            textBoxUsername.Text = pengguna.Username;
            textBoxUsername.ReadOnly = true;
            textBoxNamaLengkap.Text = pengguna.NamaLengkap;
            textBoxPassword.Clear();
            textBoxKonfirmasi.Clear();
            comboPeran.SelectedItem = pengguna.Role;
            comboCabangPengguna.SelectedValue = pengguna.BranchId.HasValue
                ? pengguna.BranchId.Value
                : 0;
            checkBoxAktif.Checked = pengguna.IsActive;
            buttonNonaktifkan.Enabled = pengguna.IsActive;
            labelPesanPengguna.Text = "";
        }

        private void AturCabangBaru()
        {
            cabangTerpilihId = 0;
            cabangTerpilihPusat = false;
            textBoxNamaCabang.Clear();
            textBoxAlamatCabang.Clear();
            textBoxTeleponCabang.Clear();
            checkBoxPusat.Checked = false;
            labelPesanCabang.Text = "";
            sedangMemuat = true;
            gridCabang.ClearSelection();
            sedangMemuat = false;
            textBoxNamaCabang.Focus();
            AturTombolCabang();
        }

        private void AturPenggunaBaru()
        {
            penggunaTerpilihId = 0;
            textBoxUsername.Clear();
            textBoxUsername.ReadOnly = false;
            textBoxNamaLengkap.Clear();
            textBoxPassword.Clear();
            textBoxKonfirmasi.Clear();
            comboPeran.SelectedIndex = 2;
            comboCabangPengguna.SelectedIndex = daftarCabang.Count > 0 ? 0 : -1;
            checkBoxAktif.Checked = true;
            buttonNonaktifkan.Enabled = false;
            labelPesanPengguna.Text = "";
            sedangMemuat = true;
            gridPengguna.ClearSelection();
            sedangMemuat = false;
            textBoxUsername.Focus();
        }

        private void AturTombolCabang()
        {
            buttonBaruCabang.Enabled = multiBranch;

            // Saat multi-cabang mati, cabang pusat tetap boleh diperbaiki; cabang tambahan tidak.
            if (cabangTerpilihId == 0)
            {
                buttonSimpanCabang.Enabled = multiBranch;
            }
            else
            {
                buttonSimpanCabang.Enabled = multiBranch || cabangTerpilihPusat;
            }
        }

        private void buttonBaruCabang_Click(object sender, EventArgs e)
        {
            AturCabangBaru();
        }

        private void buttonSimpanCabang_Click(object sender, EventArgs e)
        {
            labelPesanCabang.Text = "";

            Cabang cabang = new Cabang();
            cabang.Id = cabangTerpilihId;
            cabang.NamaCabang = textBoxNamaCabang.Text;
            cabang.Alamat = textBoxAlamatCabang.Text;
            cabang.NoTelp = textBoxTeleponCabang.Text;
            cabang.IsPusat = cabangTerpilihPusat;

            string pesan;

            if (!cabangService.Simpan(cabang, PenggunaLogin, multiBranch, out pesan))
            {
                labelPesanCabang.Text = pesan;

                if (pesan == PesanAkses.SesiTidakValid)
                {
                    TanganiSesiTidakValid(pesan);
                    return;
                }

                MessageBox.Show(pesan, "Data Cabang", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show(
                "Data cabang berhasil disimpan.",
                "Data Cabang",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            MuatData();
        }

        private void buttonBaruPengguna_Click(object sender, EventArgs e)
        {
            AturPenggunaBaru();
        }

        private void buttonSimpanPengguna_Click(object sender, EventArgs e)
        {
            labelPesanPengguna.Text = "";

            User calon = new User();
            calon.Id = penggunaTerpilihId;
            calon.Username = textBoxUsername.Text;
            calon.NamaLengkap = textBoxNamaLengkap.Text;
            calon.Role = comboPeran.SelectedItem == null ? "" : comboPeran.SelectedItem.ToString();
            calon.IsActive = checkBoxAktif.Checked;

            if (comboCabangPengguna.SelectedValue is int)
            {
                calon.BranchId = (int)comboCabangPengguna.SelectedValue;
            }
            else
            {
                calon.BranchId = null;
            }

            string pesan;

            if (!penggunaService.Simpan(
                calon,
                textBoxPassword.Text,
                textBoxKonfirmasi.Text,
                PenggunaLogin,
                out pesan))
            {
                labelPesanPengguna.Text = pesan;

                if (pesan == PesanAkses.SesiTidakValid)
                {
                    TanganiSesiTidakValid(pesan);
                    return;
                }

                MessageBox.Show(pesan, "Data Pengguna", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show(
                "Data pengguna berhasil disimpan.",
                "Data Pengguna",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            MuatData();
        }

        private void buttonNonaktifkan_Click(object sender, EventArgs e)
        {
            if (penggunaTerpilihId == 0)
            {
                return;
            }

            DialogResult jawaban = MessageBox.Show(
                "Nonaktifkan pengguna ini? Akun tidak bisa login, tetapi riwayat transaksinya tetap tersimpan.",
                "Nonaktifkan Pengguna",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (jawaban != DialogResult.Yes)
            {
                return;
            }

            labelPesanPengguna.Text = "";
            string pesan;

            if (!penggunaService.Nonaktifkan(penggunaTerpilihId, PenggunaLogin, out pesan))
            {
                labelPesanPengguna.Text = pesan;

                if (pesan == PesanAkses.SesiTidakValid)
                {
                    TanganiSesiTidakValid(pesan);
                    return;
                }

                MessageBox.Show(pesan, "Data Pengguna", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MuatData();
        }

        private void TanganiSesiTidakValid(string pesan)
        {
            MainForm main = FindForm() as MainForm;

            if (main != null)
            {
                main.PaksaKeluarKarenaSesi(pesan);
                return;
            }

            MessageBox.Show(pesan, "Sesi Berakhir", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
