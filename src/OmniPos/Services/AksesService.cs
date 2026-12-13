using MySql.Data.MySqlClient;
using OmniPos.Models;
using OmniPos.Repositories;

namespace OmniPos.Services
{
    public class AksesService
    {
        private readonly UserRepository userRepository = new UserRepository();

        // Caller memegang gate konfigurasi dan cabang yang akan ditulis sebelum akun.
        public bool PastikanSuperAdminAktif(
            MySqlConnection koneksi,
            MySqlTransaction transaksi,
            User penggunaLogin,
            out string pesan)
        {
            pesan = "";
            if (penggunaLogin == null)
            {
                pesan = PesanAkses.SesiTidakValid;
                return false;
            }

            User aktual = userRepository.CariBerdasarkanIdUntukKunci(koneksi, transaksi, penggunaLogin.Id);
            if (aktual == null || !aktual.IsActive || aktual.Role != "super_admin")
            {
                pesan = PesanAkses.SesiTidakValid;
                return false;
            }

            penggunaLogin.Username = aktual.Username;
            penggunaLogin.NamaLengkap = aktual.NamaLengkap;
            penggunaLogin.BranchId = aktual.BranchId;
            penggunaLogin.Role = aktual.Role;
            penggunaLogin.IsActive = aktual.IsActive;
            return true;
        }
    }
}
