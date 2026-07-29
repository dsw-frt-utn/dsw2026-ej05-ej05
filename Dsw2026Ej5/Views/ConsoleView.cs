namespace Dsw2026Ej5.Views;

public class ConsoleView
{
    private static List<VehiculoViewModel> _vehiculos = Controlador.GetVehiculos();
    public static void DibujarMenu()
    {
        string? opcion = null;
        do
        {
            _vehiculos = Controlador.GetVehiculos();
            LimpiarPantalla();
            DibujarLinea();
            CentrarTexto("Menú Principal - Empresa de Transporte", out int _);
            DibujarLinea();
            Console.WriteLine("Elija una opción: \n");
            Console.WriteLine("1. Listar vehículos");
            Console.WriteLine("2. Agregar vehículo");
            Console.WriteLine("3. Salir");
            Console.WriteLine("\n");
            Console.WriteLine("Ingrese su opción: ");
            opcion = Console.ReadLine();
            if (opcion == "1")
            {
                Console.WriteLine("Listando vehículos...");
                ListarVehiculos();
            }
            else if (opcion == "2")
            {
                AgregarVehiculo();
            }
        }
        while (opcion != "3");
    }
    public static void CentrarTexto(string? texto, out int usado, int? ancho = null, bool salto = true)
    {
        texto ??= string.Empty;
        ancho ??= Console.WindowWidth;
        int largo = texto.Length;
        if (largo > ancho)
        {
            largo = ancho.Value;
            texto = texto.Substring(0, ancho.Value);
        }
        int espacios = (ancho.Value - largo) / 2;
        espacios = espacios % 2 == 0 ? espacios : espacios + 1;
        string fin = salto ? "\n" : string.Empty;
        string final = new string(' ', espacios) + texto + fin;
        Console.Write(final);
        usado = final.Length;
    }
    public static void LimpiarPantalla()
    {
        Console.Clear();
    }

    public static void DibujarLinea()
    {
        var with = Console.WindowWidth;
        for (int i = 0; i < with; i++)
        {
            Console.Write("-");
        }
    }

    private static void AgregarVehiculo()
    {
        LimpiarPantalla();
        DibujarLinea();
        CentrarTexto("Agregar Vehículo", out int _);
        DibujarLinea();

        var sucursales = Controlador.GetSucursales();
        if (sucursales.Count == 0)
        {
            Console.WriteLine("No hay sucursales cargadas. No se puede agregar el vehículo.");
            Console.WriteLine("Presione una tecla para volver al menú...");
            Console.ReadLine();
            return;
        }

        Console.WriteLine("Tipo de vehículo:");
        Console.WriteLine("1. Eléctrico");
        Console.WriteLine("2. Combustible");
        int tipo = LeerEntero("Ingrese una opción (1 ó 2): ", op => op == 1 || op == 2);

        string patente = LeerTexto("Patente: ", texto => !Controlador.ExisteVehiculo(texto), "Ya existe un vehículo con esa patente.");
        string marca = LeerTexto("Marca: ");
        string modelo = LeerTexto("Modelo: ");
        int anio = LeerEntero("Año: ", a => a > 1950 && a <= 2026);
        double capacidadCarga = LeerDecimal("Capacidad de carga (kg): ", c => c > 0);

        Console.WriteLine("\nSucursales disponibles:");
        foreach (var sucursal in sucursales)
        {
            Console.WriteLine($"- {sucursal.GetCodigo()} ({sucursal.GetCiudad()})");
        }
        string codigoSucursal = LeerTexto("Código de sucursal: ", codigo => Controlador.GetSucursales().Exists(s => s.GetCodigo() == codigo), "No existe una sucursal con ese código.");

        bool agregado;
        if (tipo == 1)
        {
            double kwhBase = LeerDecimal("Consumo base (kWh cada 100 km): ", k => k > 0);
            agregado = Controlador.AgregarVehiculoElectrico(patente, marca, modelo, anio, capacidadCarga, codigoSucursal, kwhBase);
        }
        else
        {
            double kmPorLitro = LeerDecimal("Kilómetros por litro: ", k => k > 0);
            double litrosExtra = LeerDecimal("Litros extra (por cada 15 km, si el vehículo tiene más de 5 años de antigüedad): ", l => l >= 0);
            agregado = Controlador.AgregarVehiculoCombustible(patente, marca, modelo, anio, capacidadCarga, codigoSucursal, kmPorLitro, litrosExtra);
        }

        DibujarLinea();
        Console.WriteLine(agregado ? "Vehículo agregado correctamente." : "No se pudo agregar el vehículo.");
        Console.WriteLine("Presione una tecla para volver al menú...");
        Console.ReadLine();
    }

    private static int LeerEntero(string mensaje, Func<int, bool>? esValido = null)
    {
        int valor;
        while (true)
        {
            Console.Write(mensaje);
            string? entrada = Console.ReadLine();
            if (int.TryParse(entrada, out valor) && (esValido == null || esValido(valor)))
            {
                return valor;
            }
            Console.WriteLine("Valor inválido, intente nuevamente.");
        }
    }

    private static double LeerDecimal(string mensaje, Func<double, bool>? esValido = null)
    {
        double valor;
        while (true)
        {
            Console.Write(mensaje);
            string? entrada = Console.ReadLine();
            if (double.TryParse(entrada, out valor) && (esValido == null || esValido(valor)))
            {
                return valor;
            }
            Console.WriteLine("Valor inválido, intente nuevamente.");
        }
    }

    private static string LeerTexto(string mensaje, Func<string, bool>? esValido = null, string mensajeError = "Valor inválido, intente nuevamente.")
    {
        string? valor;
        while (true)
        {
            Console.Write(mensaje);
            valor = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(valor) && (esValido == null || esValido(valor)))
            {
                return valor;
            }
            Console.WriteLine(mensajeError);
        }
    }

    private static void ListarVehiculos()
    {
        LimpiarPantalla();
        string[] columnas = { "Patente", "Vehículo", "Tipo", "Cap. Carga", "Km/l", "Año", "L.Extra", "Kms a recorrer" };
        DibujarEncabezado(columnas);
        DibjuarDatos(columnas.Length);
        DibujarLinea();
        Console.Write("\n");
        Console.Write("\n");
        Console.WriteLine("Presione una tecla para calcular el total de consumos...");
        Console.ReadLine();
        Dictionary<string, double> vehiculos = new Dictionary<string, double>();
        foreach (VehiculoViewModel vehiculo in _vehiculos)
        {
            vehiculos.Add(vehiculo.GetPatente(), vehiculo.GetKmARecorrer());
        }
        (double, double) totalConsumos = Controlador.CalcularConsumos(vehiculos);
        DibujarLinea();
        Console.WriteLine($"Total consumo Vehículos Eléctricos: {totalConsumos.Item1} kWh");
        Console.WriteLine($"Total consumo Vehículos Combustible: {totalConsumos.Item2} Litros");
        DibujarLinea();
        Console.Write("\n");
        Console.Write("\n");
        Console.WriteLine("Presione una tecla para salir...");
        Console.ReadLine();
    }
    private static void DibujarEncabezado(params string[] columnas)
    {
        DibujarLinea();
        int ancho = Console.WindowWidth / columnas.Length;

        foreach (var columna in columnas)
        {
            Console.Write("|");
            CentrarTexto(columna, out int l, ancho - 1, false);
            Console.Write("".PadRight(ancho - 1 - l));
        }
        Console.Write("\n");
        DibujarLinea();
    }
    private static void DibjuarDatos(int columnas)
    {
        int ancho = Console.WindowWidth / columnas;
        foreach (var vehiculo in _vehiculos)
        {
            Console.Write("|");
            CentrarTexto(vehiculo.GetPatente(), out int l, ancho - 1, false);
            Console.Write("".PadRight(ancho - 1 - l));
            Console.Write("|");
            CentrarTexto(vehiculo.GetVehiculo(), out l, ancho - 1, false);
            Console.Write("".PadRight(ancho - 1 - l));
            Console.Write("|");
            CentrarTexto(vehiculo.GetTipo(), out l, ancho - 1, false);
            Console.Write("".PadRight(ancho - 1 - l));
            Console.Write("|");
            CentrarTexto(vehiculo.GetCapacidadCarga().ToString(), out l, ancho - 1, false);
            Console.Write("".PadRight(ancho - 1 - l));
            Console.Write("|");
            CentrarTexto(vehiculo.GetKmPorLitro().ToString(), out l, ancho - 1, false);
            Console.Write("".PadRight(ancho - 1 - l));
            Console.Write("|");
            CentrarTexto(vehiculo.GetAnio().ToString(), out l, ancho - 1, false);
            Console.Write("".PadRight(ancho - 1 - l));
            Console.Write("|");
            CentrarTexto(vehiculo.GetLitrosExtra().ToString(), out l, ancho - 1, false);
            Console.Write("".PadRight(ancho - 1 - l));
            Console.Write("|");
            CentrarTexto(vehiculo.GetKmARecorrer().ToString(), out l, ancho - 1, false);
            Console.Write("".PadRight(ancho - 1 - l));
        }
    }
}