using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using MySql.Data.MySqlClient;
using OmniPos.Models;
using OmniPos.Repositories;

namespace OmniPos.Services
{
    public class StrukService
    {
        private readonly PengaturanRepository pengaturanRepository;
        private readonly TransactionService transactionService;

        public StrukService()
        {
            pengaturanRepository = new PengaturanRepository();
            transactionService = new TransactionService();
        }

        public DataStruk SiapkanDataStruk(Transaksi transaksi, bool isCetakUlang)
        {
            DataStruk data = new DataStruk();
            data.Transaksi = transaksi;
            data.IsCetakUlang = isCetakUlang;

            try
            {
                Dictionary<string, string> konfigurasi = pengaturanRepository.AmbilSemua();
                data.NamaToko = AmbilNilai(konfigurasi, "business_name", data.NamaToko);
                data.AlamatToko = AmbilNilai(konfigurasi, "business_address", string.Empty);
                data.TeleponToko = AmbilNilai(konfigurasi, "business_phone", string.Empty);
            }
            catch (MySqlException ex)
            {
                Debug.WriteLine("StrukService.SiapkanDataStruk gagal memuat pengaturan: " + ex.Message);
            }
            catch (ConfigurationErrorsException ex)
            {
                Debug.WriteLine("StrukService.SiapkanDataStruk gagal memuat pengaturan: " + ex.Message);
            }
            catch (ArgumentException ex)
            {
                Debug.WriteLine("StrukService.SiapkanDataStruk gagal memuat pengaturan: " + ex.Message);
            }

            return data;
        }

        public DataStruk SiapkanDataCetakUlang(User pengguna, int transactionId, out string pesanError)
        {
            Transaksi transaksi = transactionService.AmbilDetailTransaksi(pengguna, transactionId, out pesanError);

            if (transaksi == null)
            {
                return null;
            }

            return SiapkanDataStruk(transaksi, true);
        }

        private string AmbilNilai(Dictionary<string, string> data, string kunci, string nilaiDefault)
        {
            string nilai;

            if (data != null && data.TryGetValue(kunci, out nilai) && !string.IsNullOrWhiteSpace(nilai))
            {
                return nilai.Trim();
            }

            return nilaiDefault;
        }
    }
}
