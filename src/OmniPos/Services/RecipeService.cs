using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using OmniPos.Repositories;

namespace OmniPos.Services
{
    // Integrasi HPP minimal untuk restock harga bahan. Satu-satunya implementasi kalkulasi
    // resep; pemanggil wajib menyediakan koneksi/transaksi yang sama.
    public class RecipeService
    {
        private const decimal BatasHpp = 9999999999.99m;
        private readonly RecipeRepository recipeRepository;

        public RecipeService()
        {
            recipeRepository = new RecipeRepository();
        }

        // Menghitung ulang HPP seluruh produk F&B di semua cabang yang memakai bahan ini.
        // Biaya dijumlahkan presisi penuh dari seluruh komponen resep, lalu dibulatkan
        // sekali AwayFromZero ke 2 desimal. Tidak membuka koneksi sendiri dan tidak commit.
        public void HitungUlangHppBahan(MySqlConnection koneksi, MySqlTransaction transaksi,
            int rawMaterialId)
        {
            if (koneksi == null || transaksi == null)
            {
                throw new InvalidOperationException(
                    "Rekalkulasi HPP membutuhkan koneksi dan transaksi aktif.");
            }

            if (rawMaterialId <= 0)
            {
                throw new InvalidOperationException("Bahan baku untuk rekalkulasi HPP tidak valid.");
            }

            List<int> produk = recipeRepository.AmbilProdukMemakaiBahan(koneksi, transaksi, rawMaterialId);

            foreach (int produkId in produk)
            {
                recipeRepository.KunciProduk(koneksi, transaksi, produkId);
                decimal jumlah = recipeRepository.HitungHppProduk(koneksi, transaksi, produkId);
                decimal hpp = decimal.Round(jumlah, 2, MidpointRounding.AwayFromZero);

                if (hpp < 0m || hpp > BatasHpp)
                {
                    throw new InvalidOperationException(
                        "HPP produk " + produkId + " melampaui batas yang dapat disimpan.");
                }

                recipeRepository.SimpanHppProduk(koneksi, transaksi, produkId, hpp);
            }
        }
    }
}
