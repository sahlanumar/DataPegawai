using Dapper;
using Microsoft.Data.SqlClient;
using Perusahaan.API.Interfaces;
using Perusahaan.API.Models;
using System.Data;

namespace Perusahaan.API.Services
{
    public class PegawaiService : IPegawaiService
    {
        private readonly IConfiguration _configuration;
        private readonly string _connectionString;

        public PegawaiService(IConfiguration configuration)
        {
            _configuration = configuration;
            _connectionString = _configuration.GetConnectionString("DefaultConnection");
        }

        private IDbConnection CreateConnection() => new SqlConnection(_connectionString);

        // CREATE
        public async Task<int> CreatePegawaiAsync(Pegawai pegawai)
        {
            var sql = @"INSERT INTO Pegawai (KodePegawai, NamaPegawai, KodeCabang, KodeJabatan, TanggalMulaiKontrak, TanggalHabisKontrak)
                        VALUES (@KodePegawai, @NamaPegawai, @KodeCabang, @KodeJabatan, @TanggalMulaiKontrak, @TanggalHabisKontrak);";
            using (var connection = CreateConnection())
            {
                return await connection.ExecuteAsync(sql, pegawai);
            }
        }

        // READ (All Joined)
        public async Task<IEnumerable<PegawaiDetail>> GetSemuaPegawaiAsync()
        {
            using (var connection = CreateConnection())
            {
                return await connection.QueryAsync<PegawaiDetail>(
                    "sp_GetPegawaiDetails",
                    commandType: CommandType.StoredProcedure
                );
            }
        }

        // READ (By Kode)
        public async Task<Pegawai> GetPegawaiByKodeAsync(string kodePegawai)
        {
            var sql = "SELECT * FROM Pegawai WHERE KodePegawai = @KodePegawai;";
            using (var connection = CreateConnection())
            {
                return await connection.QuerySingleOrDefaultAsync<Pegawai>(sql, new { KodePegawai = kodePegawai });
            }
        }

        // UPDATE
        public async Task<int> UpdatePegawaiAsync(Pegawai pegawai)
        {
            var sql = @"UPDATE Pegawai
                        SET NamaPegawai = @NamaPegawai,
                            KodeCabang = @KodeCabang,
                            KodeJabatan = @KodeJabatan,
                            TanggalMulaiKontrak = @TanggalMulaiKontrak,
                            TanggalHabisKontrak = @TanggalHabisKontrak
                        WHERE KodePegawai = @KodePegawai;";
            using (var connection = CreateConnection())
            {
                return await connection.ExecuteAsync(sql, pegawai);
            }
        }

        // DELETE
        public async Task<int> DeletePegawaiAsync(string kodePegawai)
        {
            var sql = "DELETE FROM Pegawai WHERE KodePegawai = @KodePegawai;";
            using (var connection = CreateConnection())
            {
                return await connection.ExecuteAsync(sql, new { KodePegawai = kodePegawai });
            }
        }
    }
}