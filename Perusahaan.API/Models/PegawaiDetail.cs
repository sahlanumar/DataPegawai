namespace Perusahaan.API.Models
{
    public class PegawaiDetail
    {
        public string KodePegawai { get; set; }
        public string NamaPegawai { get; set; }
        public string KodeCabang { get; set; }
        public string NamaCabang { get; set; }
        public string KodeJabatan { get; set; }
        public string NamaJabatan { get; set; }
        public DateTime TanggalMulaiKontrak { get; set; }
        public DateTime TanggalHabisKontrak { get; set; }
    }
}
