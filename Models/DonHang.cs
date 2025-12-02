namespace Food_Delivery_Website.Models
{
    public class DonHang
    {
        public int Id { get; set; }
        public string TenNguoiNhan { get; set; }
        public string DiaChiGiao { get; set; }
        public string SoDienThoaiNguoiNhan { get; set; }
        public string GhiChu { get; set; }
        public string TrangThai { get; set; }
        public DateTime NgayTao { get; set; }
        public int SoLuong { get; set; }
        public decimal DonGia { get; set; }
        public string JsonChiTiet { get; set; }
        public decimal TienShip { get; set; }
        // FK
        public int? NguoiDungId { get; set; }
        public NguoiDung? NguoiDung { get; set; }
        public int? ShipperId { get; set; }  

        public NguoiDung? Shipper { get; set; } 
        public decimal TongTien { get; internal set; }
    }
}
