using ProveedoresApp.Models;

public interface IDataBaseService
{
    public Task<List<Proveedores>> GetAllProveedores();
    public Task<int> Create(Proveedores proveedor);
    public Task<int> Update(Proveedores proveedor);
    public Task<int> Delete(Proveedores proveedor);
    
}