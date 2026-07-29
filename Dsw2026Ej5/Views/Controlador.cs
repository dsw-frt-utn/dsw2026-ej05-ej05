using Dsw2026Ej5.Data;
using Dsw2026Ej5.Domain;

namespace Dsw2026Ej5.Views;

public class Controlador
{
    public static List<VehiculoViewModel> GetVehiculos()
    {
        List<VehiculoViewModel> vehiculos = new List<VehiculoViewModel>();
        foreach (Vehiculo vehiculo in Persistencia.GetVehiculos())
        {
            vehiculos.Add(new VehiculoViewModel(vehiculo));
        }
        return vehiculos;
    }

    public static List<Sucursal> GetSucursales()
    {
        return Persistencia.GetSucursales();
    }

    public static bool ExisteVehiculo(string patente)
    {
        return Persistencia.GetVehiculo(patente) != null;
    }

    public static bool AgregarVehiculoElectrico(string patente, string marca, string modelo, int anio,
        double capacidadCarga, string codigoSucursal, double kwhBase)
    {
        Sucursal? sucursal = Persistencia.GetSucursal(codigoSucursal);
        if (sucursal == null || ExisteVehiculo(patente))
        {
            return false;
        }

        VehiculoElectrico vehiculo = new VehiculoElectrico(patente, marca, modelo, anio, capacidadCarga, sucursal, kwhBase);
        Persistencia.AgregarVehiculo(vehiculo);
        return true;
    }

    public static bool AgregarVehiculoCombustible(string patente, string marca, string modelo, int anio,
        double capacidadCarga, string codigoSucursal, double kilometrosPorLitro, double litrosExtra)
    {
        Sucursal? sucursal = Persistencia.GetSucursal(codigoSucursal);
        if (sucursal == null || ExisteVehiculo(patente))
        {
            return false;
        }

        VehiculoCombustible vehiculo = new VehiculoCombustible(patente, marca, modelo, anio, capacidadCarga, sucursal, kilometrosPorLitro, litrosExtra);
        Persistencia.AgregarVehiculo(vehiculo);
        return true;
    }

    public static (double, double) CalcularConsumos(Dictionary<string, double> vehiculos)
    {
        double consumoElectricos = 0;
        double consumoCombustible = 0;
        foreach (KeyValuePair<string, double> entry in vehiculos)
        {
            double consumo = 0;
            Vehiculo? vehiculo = Persistencia.GetVehiculo(entry.Key);
            if (vehiculo != null)
            {
                consumo = vehiculo.CalcularConsumo(entry.Value);
                consumoElectricos += vehiculo.EsDe(VehiculoTipo.Electrico) ? consumo : 0;
                consumoCombustible += vehiculo.EsDe(VehiculoTipo.Combustible) ? consumo : 0;
            }
        }
        return (consumoElectricos, consumoCombustible);
    }
}