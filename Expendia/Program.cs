namespace Expendia
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Creacion de productos
            Producto producto1 = new Producto("Papas", 20f, 10);
            Producto producto2 = new Producto("Coca-cola", 18.5f, 10);
            Producto producto3 = new Producto("Gansito", 15f, 10);
            Producto producto4 = new Producto("Galletas", 12.5f, 10);

            bool bandera = true;

            while (bandera)
            {
                Console.WriteLine("=== MAQUINA EXPENDEDORA ===");
                Console.WriteLine("1. Ver productos");
                Console.WriteLine("2. Comprar");
                Console.WriteLine("3. Surtir");
                Console.WriteLine("4. Salir");
                Console.Write("Selecciona una opcion: ");
                int opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1:

                        Console.WriteLine("== PRODUCTOS DISPONIBLES ==");
                        Console.WriteLine("1. " + producto1.MostrarProducto());
                        Console.WriteLine("2. " + producto2.MostrarProducto());
                        Console.WriteLine("3. " + producto3.MostrarProducto());
                        Console.WriteLine("4. " + producto4.MostrarProducto());
                        break;
                    case 2:

                        Console.WriteLine("¿Que producto deseas comprar?");
                        Console.WriteLine("1. Papas");
                        Console.WriteLine("2. Coca-cola");
                        Console.WriteLine("3. Gansito");
                        Console.WriteLine("4. Galletas");
                        int compra = int.Parse(Console.ReadLine());
                        Console.Write("Cantidad: ");
                        int cantidadCompra = int.Parse(Console.ReadLine());

                        switch (compra)
                        {
                            case 1:
                                Console.WriteLine(producto1.Comprar(cantidadCompra));
                                break;
                            case 2:
                                Console.WriteLine(producto2.Comprar(cantidadCompra));
                                break;

                            case 3:
                                Console.WriteLine(producto3.Comprar(cantidadCompra));
                                break;
                            case 4:
                                Console.WriteLine(producto4.Comprar(cantidadCompra));
                                break;
                            default:
                                Console.WriteLine("Producto invalido.");
                                break;
                        }
                        break;
                    case 3:
                        Console.WriteLine("¿Que producto deseas surtir?");
                        Console.WriteLine("1. Papas");
                        Console.WriteLine("2. Coca-cola");
                        Console.WriteLine("3. Gansito");
                        Console.WriteLine("4. Galletas");

                        int surtir = int.Parse(Console.ReadLine());

                        Console.Write("Cantidad a agregar: ");

                        int agregar = int.Parse(Console.ReadLine());

                        switch (surtir)
                        {
                            case 1:
                                Console.WriteLine(producto1.Surtir(agregar));
                                break;
                            case 2:
                                Console.WriteLine(producto2.Surtir(agregar));
                                break;
                            case 3:
                                Console.WriteLine(producto3.Surtir(agregar));
                                break;
                            case 4:
                                Console.WriteLine(producto4.Surtir(agregar));
                                break;
                            default:
                                Console.WriteLine("Producto invalido.");
                                break;
                        }
                        break;
                    case 4:

                        bandera = false;
                        Console.WriteLine("Sistema finalizado.");
                        break;

                    default:
                        Console.WriteLine("Opcion incorrecta.");
                        break;
                }
            }
        }
    }
}
    

