namespace PeluqueriaElCojo.Modelos
{
    // CONCEPTO: Interfaz propia
    public interface IFacturable
    {
        decimal CalcularPrecio();
        string GenerarLineaRecibo();
    }
}