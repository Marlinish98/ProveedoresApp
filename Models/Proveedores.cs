namespace ProveedoresApp.Models;
using SQLite;

[Table("GestionLista")]
public class Proveedores
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public string? Nombre { get; set; }

    public string? Telefono { get; set; }

    public string? Email { get; set; }

    public string? Direccion { get; set; }

    public string? Producto { get; set; }
}