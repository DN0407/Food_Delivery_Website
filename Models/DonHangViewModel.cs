namespace Food_Delivery_Website.Models
{
    public class MonDaChon
    {
        public int Id { get; set; }
        public string TenMon { get; set; }
        public string Ten { get; set; }
        public decimal Gia { get; set; }
        public int SoLuong { get; set; }
        public string? HinhAnh { get; set; }

        public decimal TongTien;
    }

    public class DonHangViewModel
    {
        public List<MonDaChon> ChiTietMons { get; set; }
        public string GhiChu { get; set; }
        public string DiaChiGiao { get; set; }
        public decimal TongTien => ChiTietMons.Sum(x => x.Gia * x.SoLuong);
        public decimal PhiGiao => 20000;
        public string JsonHoaDon { get; set; } = "";
    }
}
