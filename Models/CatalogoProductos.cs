namespace PideYa.Models;

public sealed class CatalogoProductos
{
    private readonly object _sincronizacion = new();
    private readonly List<Producto> _productos =
    [
        new(1, "Café americano", 10m, true),
        new(2, "Sándwich de pollo", 25m, true),
        new(3, "Jugo de naranja", 12m, false),
        new(4, "Galleta de avena", 7m, true)
    ];

    public IReadOnlyList<Producto> Listar(bool soloActivos = false)
    {
        lock (_sincronizacion)
        {
            return _productos
                .Where(producto => !soloActivos || producto.Activo)
                .ToArray();
        }
    }

    public bool CambiarEstado(int id)
    {
        lock (_sincronizacion)
        {
            int indice = _productos.FindIndex(producto => producto.Id == id);
            if (indice < 0)
                return false;

            var producto = _productos[indice];
            _productos[indice] = producto with { Activo = !producto.Activo };
            return true;
        }
    }
}
