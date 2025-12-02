namespace Food_Delivery_Website.Models
{
    public class MonAn
    {
        public int Id { get; set; }
        public string Ten { get; set; }
        public decimal Gia { get; set; }
        public string? HinhAnh { get; set; }
        public int? NguoiDungId { get; set; }

        // Điều hướng
        public NguoiDung? NguoiDung { get; set; }
    }
}
