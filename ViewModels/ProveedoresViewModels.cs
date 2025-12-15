namespace ProveedoresApp.ViewModels;

using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ProveedoresApp.Models;
using ProveedoresApp.Services;

public partial class ProveedoresViewModel : ObservableObject
{
    private IDataBaseService _dbService;

    [ObservableProperty]
    private Proveedores _selectedProveedor;

    [ObservableProperty]
    private ObservableCollection<Proveedores> _proveedoresCollection = new();

    public ProveedoresViewModel()
    {
        var dbPath = Path.Combine(FileSystem.AppDataDirectory, "proveedores.db3");
        _dbService = new DataBaseService(dbPath);

        ProveedoresCollection = new ObservableCollection<Proveedores>();
        SelectedProveedor = new Proveedores();

        CargarProveedoresCommand.ExecuteAsync(null);
    }

    private void Alerta(string mensaje)
    {
        Application.Current!.MainPage?.DisplayAlert("", mensaje, "Aceptar");
    }

    [RelayCommand]
    private async Task CargarProveedores()
    {
        try
        {
            var lista = await _dbService.GetAllProveedores();
            ProveedoresCollection.Clear();

            foreach (var p in lista)
            {
                ProveedoresCollection.Add(p);
            }
        }
        catch (Exception ex)
        {
            Alerta($"Error al cargar proveedores: {ex.Message}");
        }
    }

    [RelayCommand]
    private async Task GuardarProveedor()
    {
        try
        {
            if (SelectedProveedor.Nombre is null || SelectedProveedor.Nombre == "")
            {
                Alerta("Escriba el nombre del proveedor");
                return;
            }

            if (SelectedProveedor.Id == 0)
                await _dbService.Create(SelectedProveedor);
            else
                await _dbService.Update(SelectedProveedor);

            await CargarProveedores();
            SelectedProveedor = new Proveedores();
        }
        catch (Exception ex)
        {
            Alerta($"Error al guardar proveedor: {ex.Message}");
        }
    }

    [RelayCommand]
    private async Task EliminarProveedor()
    {
        try
        {
            if (SelectedProveedor == null || SelectedProveedor.Id == 0)
            {
                Alerta("Seleccione un proveedor válido");
                return;
            }

            bool respuesta = await Application.Current!.MainPage!.DisplayAlert(
                "ELIMINAR PROVEEDOR",
                "¿Desea eliminar este proveedor?",
                "Si", "No"
            );

            if (respuesta)
            {
                await _dbService.Delete(SelectedProveedor);
                await CargarProveedores();
                SelectedProveedor = new Proveedores();
            }
        }
        catch (Exception ex)
        {
            Alerta($"Error al eliminar proveedor: {ex.Message}");
        }
    }
}
