using System;

class Empleados
{
    public string primerNombre { get; set; }
    public string apellidoPaterno { get; set; }
    public int numeroSeguroSocial { get; set; }
    public int salarioSemanal { get; set; }
    public int sueldoPorHora { get; set; }
    public int horasTrabajadas { get; set; }
    public int ventasBrutas { get; set; }
    public double tarifaComision { get; set; }
    public int salarioBase { get; set; }
    public double pagoSemanal { get; set; } 

    static void Main()

    {
        List<Empleados> empleados = new List<Empleados>();
        int opciones;

        do

        {
            Console.WriteLine("Sistema de pago");
            Console.WriteLine("1- Empleado asalariado");
            Console.WriteLine("2- Empleado por horas");
            Console.WriteLine("3- Empleado por comisión");
            Console.WriteLine("4- Empleado asalariado por comisión");
            Console.WriteLine("5- Salir");
            Console.Write("Seleccione una opción: ");

            opciones = int.Parse(Console.ReadLine());
            Empleados emplead = new Empleados();

            switch (opciones)

            {
                case 1:

                    Console.Write("Escriba su primer nombre: ");
                    emplead.primerNombre = Console.ReadLine();
                    Console.Write("Escriba su apellido paterno: ");
                    emplead.apellidoPaterno = Console.ReadLine();
                    Console.Write("Escriba su número de seguro social: ");
                    emplead.numeroSeguroSocial = int.Parse(Console.ReadLine());
                    Console.Write("Escriba su salario semanal: ");
                    emplead.salarioSemanal = int.Parse(Console.ReadLine());

                    emplead.pagoSemanal = emplead.salarioSemanal;
                    Console.WriteLine("Su pago semanal es: " + emplead.salarioSemanal);

                    empleados.Add(emplead);

                    break;

                case 2:

                    Console.Write("Escriba su primer nombre: ");
                    emplead.primerNombre = Console.ReadLine();
                    Console.Write("Escriba su apellido paterno: ");
                    emplead.apellidoPaterno = Console.ReadLine();
                    Console.Write("Escriba su número de seguro social: ");
                    emplead.numeroSeguroSocial = int.Parse(Console.ReadLine());
                    Console.Write("Escriba su sueldo por hora: ");
                    emplead.sueldoPorHora = int.Parse(Console.ReadLine());
                    Console.Write("Escriba las horas trabajadas: ");
                    emplead.horasTrabajadas = int.Parse(Console.ReadLine());

                    if (emplead.horasTrabajadas <= 40)

                    {
                         emplead.pagoSemanal = emplead.sueldoPorHora * emplead.horasTrabajadas;
                    }

                    else

                    {
                         emplead.pagoSemanal = ((emplead.sueldoPorHora * 40) + (emplead.sueldoPorHora * 1.5 * (emplead.horasTrabajadas - 40)));
                    }

                    Console.WriteLine("Su pago semanal es: " + emplead.pagoSemanal);

                    empleados.Add(emplead);

                    break;

                case 3:

                    Console.Write("Escriba su primer nombre: ");
                    emplead.primerNombre = Console.ReadLine();
                    Console.Write("Escriba su apellido paterno: ");
                    emplead.apellidoPaterno = Console.ReadLine();
                    Console.Write("Escriba su número de seguro social: ");
                    emplead.numeroSeguroSocial = int.Parse(Console.ReadLine());
                    Console.Write("Escriba las ventas brutas: ");
                    emplead.ventasBrutas = int.Parse(Console.ReadLine());
                    Console.Write("Escriba la tarifa de comisión (0.10, 0.15, etc): ");
                    emplead.tarifaComision = double.Parse(Console.ReadLine());

                    emplead.pagoSemanal = emplead.ventasBrutas * emplead.tarifaComision;

                    Console.WriteLine("Su pago semanal es: " + emplead.pagoSemanal);

                    empleados.Add(emplead);

                    break;

                case 4:

                    Console.Write("Escriba su primer nombre: ");
                    emplead.primerNombre = Console.ReadLine();
                    Console.Write("Escriba su apellido paterno: ");
                    emplead.apellidoPaterno = Console.ReadLine();
                    Console.Write("Escriba su número de seguro social: ");
                    emplead.numeroSeguroSocial = int.Parse(Console.ReadLine());
                    Console.Write("Escriba las ventas brutas: ");
                    emplead.ventasBrutas = int.Parse(Console.ReadLine());
                    Console.Write("Escriba la tarifa de comisión (0.10, 0.15, etc): ");
                    emplead.tarifaComision = double.Parse(Console.ReadLine());
                    Console.Write("Escriba su salario base: ");
                    emplead.salarioBase = int.Parse(Console.ReadLine());

                    emplead.pagoSemanal = ((emplead.ventasBrutas * emplead.tarifaComision) + emplead.salarioBase + (emplead.salarioBase * 0.10));

                    Console.WriteLine("Su pago semanal es: " + emplead.pagoSemanal);

                    empleados.Add(emplead);

                    break;

                case 5:

                    Console.WriteLine("Ha terminado");

                    break;

                default:

                    Console.WriteLine("Opción no válida.");

                    break;
            }

        } while (opciones != 5);

        MostrarReporte(empleados);
    }

    static void MostrarReporte(List<Empleados> empleados)

    {
        Console.WriteLine("Reporte Semanal");
        foreach (var emp in empleados)
        {
            Console.WriteLine($"Empleado: {emp.primerNombre} {emp.apellidoPaterno} | NSS: {emp.numeroSeguroSocial} | Pago: {emp.pagoSemanal}");
        }
    }
}

