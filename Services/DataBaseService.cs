using SQLite;
using ProveedoresApp.Models;

namespace ProveedoresApp.Services;

public class DataBaseService : IDataBaseService
{
    private SQLiteAsyncConnection _database;

    public DataBaseService(string dbPath)
    {
        string databasePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Listado.db3");
        _database = new SQLiteAsyncConnection(dbPath);
        _database.CreateTableAsync<Proveedores>().Wait();
    }

    public async Task<List<Proveedores>> GetAllProveedores()
    {
        return await _database.Table<Proveedores>().ToListAsync();
    }

    public async Task<int> Create(Proveedores proveedor)
    {
        return await _database.InsertAsync(proveedor);
    }

    public async Task<int> Update(Proveedores proveedor)
    {
        return await _database.UpdateAsync(proveedor);
    }

    public async Task<int> Delete(Proveedores proveedor)
    {
        return await _database.DeleteAsync(proveedor);
    }
}
