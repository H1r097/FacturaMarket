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
        public decimal StockActual { get; set; }
        public decimal StockMinimo { get; set; }
        public bool AplicaIva { get; set; }
        public string EstadoStock { get; set; }
        public string TarifaIva => AplicaIva ? "15%" : "0%";
    }
}
