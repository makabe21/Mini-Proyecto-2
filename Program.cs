using System;
using System.Collections.Generic;
using System.Linq;

class Producto
{
    public int Id { get; set; }
    public string Nombre { get; set; }
    public string Categoria { get; set; }
    public double Precio { get; set; }
    public int Cantidad { get; set; }
}

class Program
{
    static List<Producto> inventario = new List<Producto>();
    static int contadorId = 1;

    static void Main()
    {
        int opcion;

        do
        {
            Console.WriteLine("\n=== SISTEMA DE GESTIÓN DE INVENTARIO ===");
            Console.WriteLine("1. Registrar producto");
            Console.WriteLine("2. Consultar productos");
            Console.WriteLine("3. Actualizar producto");
            Console.WriteLine("4. Eliminar producto");
            Console.WriteLine("5. Mostrar estadísticas");
            Console.WriteLine("6. Salir");
            Console.Write("Seleccione una opción: ");
            opcion = int.Parse(Console.ReadLine());

            switch (opcion)
            {
                case 1: RegistrarProducto(); break;
                case 2: ConsultarProductos(); break;
                case 3: ActualizarProducto(); break;
                case 4: EliminarProducto(); break;
                case 5: MostrarEstadisticas(); break;
                case 6: Console.WriteLine("Saliendo del sistema..."); break;
                default: Console.WriteLine("Opción inválida."); break;
            }
        } while (opcion != 6);
    }

    static void RegistrarProducto()
    {
        Console.Write("Nombre del producto: ");
        string nombre = Console.ReadLine();
        Console.Write("Categoría: ");
        string categoria = Console.ReadLine();
        Console.Write("Precio: ");
        double precio = double.Parse(Console.ReadLine());
        Console.Write("Cantidad: ");
        int cantidad = int.Parse(Console.ReadLine());

        inventario.Add(new Producto
        {
            Id = contadorId++,
            Nombre = nombre,
            Categoria = categoria,
            Precio = precio,
            Cantidad = cantidad
        });

        Console.WriteLine("Producto registrado con éxito.");
    }

    static void ConsultarProductos()
    {
        Console.Write("Buscar por nombre o categoría: ");
        string filtro = Console.ReadLine().ToLower();

        var resultados = inventario
            .Where(p => p.Nombre.ToLower().Contains(filtro) || p.Categoria.ToLower().Contains(filtro))
            .ToList();

        if (resultados.Count > 0)
        {
            Console.WriteLine("\nProductos encontrados:");
            foreach (var p in resultados)
            {
                Console.WriteLine($"ID: {p.Id} | {p.Nombre} | Categoría: {p.Categoria} | Precio: {p.Precio} | Cantidad: {p.Cantidad}");
            }
        }
        else
        {
            Console.WriteLine("No se encontraron productos con ese criterio.");
        }
    }

    static void ActualizarProducto()
    {
        Console.Write("Ingrese el ID del producto a actualizar: ");
        int id = int.Parse(Console.ReadLine());
        var producto = inventario.FirstOrDefault(p => p.Id == id);

        if (producto != null)
        {
            Console.Write("Nuevo precio: ");
            producto.Precio = double.Parse(Console.ReadLine());
            Console.Write("Nueva cantidad: ");
            producto.Cantidad = int.Parse(Console.ReadLine());
            Console.WriteLine("Producto actualizado con éxito.");
        }
        else
        {
            Console.WriteLine("Producto no encontrado.");
        }
    }

    static void EliminarProducto()
    {
        Console.Write("Ingrese el ID del producto a eliminar: ");
        int id = int.Parse(Console.ReadLine());
        var producto = inventario.FirstOrDefault(p => p.Id == id);

        if (producto != null)
        {
            inventario.Remove(producto);
            Console.WriteLine("Producto eliminado con éxito.");
        }
        else
        {
            Console.WriteLine("Producto no encontrado.");
        }
    }

    static void MostrarEstadisticas()
    {
        if (inventario.Count == 0)
        {
            Console.WriteLine("No hay productos registrados.");
            return;
        }

        double precioPromedio = inventario.Average(p => p.Precio);
        int totalProductos = inventario.Sum(p => p.Cantidad);
        var productoMasCaro = inventario.OrderByDescending(p => p.Precio).First();

        Console.WriteLine("\n=== ESTADÍSTICAS ===");
        Console.WriteLine($"Cantidad total de productos (sumados): {totalProductos}");
        Console.WriteLine($"Precio promedio: {precioPromedio:F2}");
        Console.WriteLine($"Producto más caro: {productoMasCaro.Nombre} (Q{productoMasCaro.Precio})");
    }
}
