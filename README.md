# PideYa · HU-04

Como encargado, quiero activar o desactivar productos del menú según su disponibilidad.

Proyecto ASP.NET Core MVC en .NET 10, creado con `dotnet new mvc`. 

```powershell
dotnet run --no-launch-profile --urls http://localhost:5054
```

Se requiere el SDK de .NET 10. La lista se conserva en memoria mientras el proceso siga abierto. El ejercicio se ejecuta en localhost y el panel de administración se abre directamente para la demostración.

## Trazabilidad

| Historia | Acción | Vista | Comportamiento |
|---|---|---|---|
| HU-04 | GET /MenuAdmin/Index | Views/MenuAdmin/Index.cshtml | Lista todos los productos y muestra su estado. |
| HU-04 | POST /MenuAdmin/CambiarEstado/{id} | Redirige a Views/MenuAdmin/Index.cshtml mediante GET | Alterna el estado del producto y vuelve al listado. |
| HU-04 | GET /Menu/Index | Views/Menu/Index.cshtml | Muestra únicamente los productos activos. |
