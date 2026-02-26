using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DbContext_directo.Model;
using DbContext_directo.Data;
using DbContext_directo.Model;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace DbContext_directo.ViewModels;

public partial class ProductoViewModel : ObservableObject
{
    private readonly DbContext _context = new DbContext();

    [ObservableProperty]
    private string nombre;

    [ObservableProperty]
    private decimal precio;

    public ObservableCollection<Producto> Productos { get; set; }

    public ProductoViewModel()
    {
        _context.Database.EnsureCreated();
        Productos = new ObservableCollection<Producto>(_context.Productos.ToList());
    }

    [RelayCommand]
    private void Agregar()
    {
        var producto = new Producto
        {
            Nombre = Nombre,
            Precio = Precio
        };

        Productos.Add(producto);
    }
}