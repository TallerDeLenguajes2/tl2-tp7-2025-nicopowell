public class Presupuesto
{
    private int idPresupuesto;
    private string nombreDestinatario;
    private DateOnly fechaCreacion;
    private List<PresupuestoDetalle> detalle;

    // Metodos
    public int montoPresupuesto()
    {
        return detalle.Sum(det => det.Producto.Precio * det.Cantidad);
    }

    public int montoPresupuestoConIva()
    {
        return (int)(detalle.Sum(det => det.Producto.Precio * det.Cantidad) * 1.21);
    }
    
    public int CantidadProductos()
    {
        return detalle.Sum(det => det.Cantidad);
    }
}