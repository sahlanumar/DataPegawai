namespace Perusahaan.Web.Models
{
    public class PegawaiDetail
    {
        public string? KodePegawai { get; set; }
        public string? NamaPegawai { get; set; }
        public string? NamaCabang { get; set; }
        public string? NamaJabatan { get; set; }
        public DateTime TanggalMulaiKontrak { get; set; }
        public DateTime TanggalHabisKontrak { get; set; }
    }
}
