namespace Perusahaan.API.Models
{
    public class Pegawai
    {
        public string KodePegawai { get; set; }
        public string NamaPegawai { get; set; }
        public string KodeCabang { get; set; }
        public string KodeJabatan { get; set; }
        public DateTime? TanggalMulaiKontrak { get; set; }
        public DateTime? TanggalHabisKontrak { get; set; }
    }
}