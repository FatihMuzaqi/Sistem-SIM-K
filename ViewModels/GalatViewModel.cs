namespace SimKlinik.ViewModels
{
    /// <summary>
    /// Model tampilan untuk penanganan galat / exception sistem
    /// </summary>
    public class GalatViewModel
    {
        public string? PermintaanId { get; set; }
        public bool TampilkanPermintaanId => !string.IsNullOrEmpty(PermintaanId);
    }
}
