namespace Entidades.ClasesPersonalizadas
{
    public class ProductoVista
    {
        public int IDProducto { get; set; }
        public int IDCategoria { get; set; }
        public string NombreProducto { get; set; }
        public string NombreCategoria { get; set; }
        public decimal PrecioCosto { get; set; }
        public decimal PrecioVenta { get; set; }
        public int StockActual { get; set; }
        public int StockMinimo { get; set; }
        public bool AplicaIva { get; set; }
        public string EstadoStock { get; set; }
        public string ImagenUrl { get; set; }
        public string TarifaIva => AplicaIva ? "15%" : "0%";
    }
}
