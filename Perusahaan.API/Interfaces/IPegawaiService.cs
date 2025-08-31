using Perusahaan.API.Models;

namespace Perusahaan.API.Interfaces
{
    public interface IPegawaiService
    {
        // READ
        Task<IEnumerable<PegawaiDetail>> GetSemuaPegawaiAsync();
        Task<Pegawai> GetPegawaiByKodeAsync(string kodePegawai);

        // CREATE
        Task<int> CreatePegawaiAsync(Pegawai pegawai);

        // UPDATE
        Task<int> UpdatePegawaiAsync(Pegawai pegawai);

        // DELETE
        Task<int> DeletePegawaiAsync(string kodePegawai);
    }
}