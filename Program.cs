using System;
using System.Collections.Generic;

decimal recaudacionTotal = 0;
decimal importeMaximo = 0;
string clienteMayorImporte = "";
string nombreCliente = "";
string nombreExpediente = "";
int opcionServicio = 0;
string nombreServicio = "";
decimal precioServicio = 0;
bool extraInforme = false;
bool extraCronologico = false;
bool extraDocumental = false;
int opcionModalidad = 0;
decimal precioExtras = 0;
decimal subtotal = 0;
decimal descuento = 0;
decimal suplemento = 0;
decimal total = 0;
decimal dineroEntregado = 0;
decimal cambio = 0;

string[] servicios =
{
    "Investigacion documental",
    "Analisis de evidencias",
    "Investigacion empresarial"
};

decimal[] preciosServicios = { 80m, 120m, 180m };

List<string> historial = new List<string>();

Dictionary<int, string> justificantes = new Dictionary<int, string>();

int[,] informeActividad = new int[3, 2];

int opcion = 0;
int numeroExpediente = 0;

do
{
    MostrarMenu();

    opcion = LeerOpcion();
    
        if (opcion == 1)
        {
            extraInforme = false;
            extraCronologico = false;
            extraDocumental = false;
            Console.WriteLine("-------------------------------------");
            Console.WriteLine("InvestiCore >> Nuevo Expediente");
            Console.WriteLine("-------------------------------------");
            nombreCliente = LeerTextoObligatorio("Introduce el nombre del cliente: ");
            nombreExpediente = LeerTextoObligatorio("Introduce el nombre del expediente: ");
            Console.WriteLine();
            Console.WriteLine("Datos registrados correctamente");
            Console.WriteLine("-------------------------------------");
            Console.WriteLine($"Cliente: {nombreCliente}");
            Console.WriteLine($"Expediente: {nombreExpediente}");
            Console.WriteLine();
            opcionServicio = SeleccionarServicio(servicios, preciosServicios);
            nombreServicio = servicios[opcionServicio - 1];
            precioServicio = preciosServicios[opcionServicio - 1];
            Console.WriteLine();                                                     
            
            GestionarExtras(ref extraInforme, ref extraCronologico, ref extraDocumental);
            opcionModalidad = SeleccionarModalidad();
            
            CalcularImporte
            (
                precioServicio,
                extraInforme,
                extraCronologico,
                extraDocumental,
                opcionModalidad,
                out precioExtras,
                out subtotal,
                out descuento,
                out suplemento,
                out total
            );

            MostrarDeglose
            (
                nombreServicio,
                precioServicio,
                precioExtras,
                subtotal,
                descuento,
                suplemento,
                total,
                opcionModalidad
            );

            Console.WriteLine();
            Console.WriteLine("-----------------------");
            Console.WriteLine("COBRO EXPEDIENTE");

            do
            {
                Console.Write($"El importe total es {total:F2} euros. Introduce el dinero entregado: ");
                dineroEntregado = decimal.Parse(Console.ReadLine()!);

                if (dineroEntregado < total)
                {
                    Console.WriteLine("DInero insuficiente. Introduce una cantidad mayor o igual al total");
                }
            } while (dineroEntregado < total);

            cambio = dineroEntregado - total;
            numeroExpediente++;

            recaudacionTotal = recaudacionTotal + total;
            if (numeroExpediente == 1 || total > importeMaximo)
            {
                importeMaximo = total;
                clienteMayorImporte = nombreCliente;
            }

            Console.WriteLine("Pago realizado correctamente");
            Console.WriteLine($"Cambio a devolver: {cambio:F2} €");

            Console.WriteLine();
            Console.WriteLine("==========================");
            Console.WriteLine("InvestiCore - Justificante");
            Console.WriteLine("==========================");
            Console.WriteLine($"Cliente: {nombreCliente}");
            Console.WriteLine($"Expediente: {nombreExpediente}");
            Console.WriteLine("--------------------------------");
            Console.WriteLine($"Servicio contratado: {nombreServicio}");
            Console.WriteLine($"Precio servicio: {precioServicio:F2} €");
            Console.WriteLine("--------------------------------");
            Console.WriteLine("SERVICIOS ADICIONALES");

            if (extraInforme)
            {
                Console.WriteLine("Informe detallado: 25 euros");
            }
            if (extraCronologico)
            {
                Console.WriteLine("Clasificacion cronologica: 35 euros");
            }
            if (extraDocumental)
            {
                Console.WriteLine("Revision documental adicional: 20 euros");    
            }
            Console.WriteLine("--------------------------------");

            if (opcionModalidad == 1)
            {
                Console.WriteLine("Modalidad: Normal");
            }
            else
            {
                Console.WriteLine("Modalidad: Urgente");
            }

            Console.WriteLine($"Subtotal: {subtotal:F2} euros");
            Console.WriteLine($"Descuento: {descuento:F2} euros");
            Console.WriteLine($"Suplemento: {suplemento:F2} euros");
            Console.WriteLine("--------------------------------");
            Console.WriteLine($"TOTAL: {total:F2} euros");
            Console.WriteLine($"Dinero entregado: {dineroEntregado:F2} euros");
            Console.WriteLine($"Cambio: {cambio:F2} euros");
            Console.WriteLine("==============================================");
            Console.WriteLine("          GRACIAS POR SU CONFIANZA");
            Console.WriteLine("==============================================");
        }     
        else if (opcion == 2)
        {
            Console.WriteLine();
            Console.WriteLine("------------------------------");
            Console.WriteLine("InvestiCore - ESTADISTICAS");
            Console.WriteLine("=============================");
            if (numeroExpediente == 0)
            {
                Console.WriteLine("Todavia no hay expedientes cobrados");
            }
            else
            {
                decimal importeMedio = recaudacionTotal / numeroExpediente;
                Console.WriteLine($"Expedientes completados: {numeroExpediente}");
                Console.WriteLine($"Recaudacion total: {recaudacionTotal:F2} euros");
                Console.WriteLine($"Importe medio: {importeMedio:F2} euros");
                Console.WriteLine($"Expediente mas caro: {importeMaximo:F2} euros");
                Console.WriteLine($"Cliente: {clienteMayorImporte}");
            }
            Console.WriteLine("================================================");
        }
        else if (opcion == 3)
        {
            Console.WriteLine("Gracias por utilizar InvestiCore");
        } 
        else
        {
            Console.WriteLine("Opcion incorrecta");
        }
    

    Console.WriteLine();
} while (opcion != 3);

static void MostrarMenu()
{
    Console.WriteLine("*==============================*");
    Console.WriteLine("          INVESTICORE");
    Console.WriteLine("    Gestor De Investigaciones");
    Console.WriteLine("*==============================*");
    Console.WriteLine();
    Console.WriteLine("1. Registrar nuevp expediente");
    Console.WriteLine("2. Consultar estadisticas de la agencia");
    Console.WriteLine("3. Salir");
    Console.WriteLine();
    Console.WriteLine("*==============================*");
    Console.WriteLine("Selecciona una opcion: ");
}

static int LeerOpcion()
{
    int opcionLeida;

    while (!int.TryParse(Console.ReadLine(), out opcionLeida)) 
    {
        Console.WriteLine("Introduce un numero valido: ");
    }
    return opcionLeida;
}

static string LeerTextoObligatorio(string mensaje)
{
    string texto;
    do
    {
        Console.Write(mensaje);
        texto = Console.ReadLine() ?? "";
        if (string.IsNullOrWhiteSpace(texto)) 
        {
            Console.WriteLine("Este campo no puede estar vacio.");

        }
    } while (string.IsNullOrWhiteSpace(texto));
    return texto;
}

static int SeleccionarServicio(string[] servicios, decimal[] precioServicios)
{
    Console.WriteLine("InvestiCore >> Seleccion De Servicio");
    for (int i = 0; i < servicios.Length; i++)
    {
        Console.WriteLine($"{i + 1}. {servicios[i]} - {precioServicios[i]:F2} euros");
    }
    int opcion;
    do
    {
        Console.Write("Selecciona un servicio: ");
        opcion = LeerOpcion();
        if (opcion < 1 || opcion > servicios.Length)
        {
            Console.WriteLine("Opcion incorrecta. Intentalo de nuevo");
        }
    } while (opcion < 1 || opcion > servicios.Length);
    return opcion;
}

static int SeleccionarModalidad()
{
    int opcion;

    Console.WriteLine("\nSeleccion De Modalidad");
    Console.WriteLine("1. Normal");
    Console.WriteLine("2. Urgente (+%20)");

    do
    {
        Console.Write("Selecciona una modalidad: ");
        opcion = LeerOpcion();
        if (opcion < 1 || opcion > 2)
        {
            Console.WriteLine("Opcion incorrecta. Intentalo de nuevo");
        }
    } while (opcion < 1 || opcion > 2);
    return opcion;
}

static void GestionarExtras(ref bool extraInforme, ref bool extraCronologico, ref bool extraDocumental)
{
    int opcion;
    do
    {
        Console.WriteLine("\nGestion De Extras:");
        Console.WriteLine($"1. Informe detallado (25 €) - {(extraInforme ? "Añadido" : "No añadido")}");
        Console.WriteLine($"2. Clasificacion cronlogica (35 €) - {(extraCronologico ? "Añadido" : "No añadido")}");
        Console.WriteLine($"3. Revision documental (20 €) - {(extraDocumental ? "Añadido" : "No añadido")}");
        Console.WriteLine("0. Terminar eleccion");

        Console.Write("Elige un extra para añadir o quitar: ");
        opcion = LeerOpcion();
        switch (opcion)
        {
            case 1:
                extraInforme = !extraInforme;
                break;
            case 2:
                extraCronologico = !extraCronologico;
                break;
            case 3:
                extraDocumental = !extraDocumental;
                break;
            case 0:
                break;
            default: 
                Console.WriteLine("Opcion Incorrecta");
                break;
        }
        decimal totalExtras = 0;
        if (extraInforme) totalExtras += 25m;
        if (extraCronologico) totalExtras += 35m;
        if (extraDocumental) totalExtras += 20m;
        Console.WriteLine($"Total provisional de extras: {totalExtras:F2} euros");
    } while (opcion != 0);
}

static void CalcularImporte
    (
    decimal precioServicio,
    bool extraInforme,
    bool extraCronologico,
    bool extraDocumental,
    int opcionModalidad,
    out decimal precioExtras,
    out decimal subtotal,
    out decimal descuento,
    out decimal suplemento,
    out decimal total
    )
{
    precioExtras = 0;
    if (extraInforme) precioExtras += 25m;
    if (extraCronologico) precioExtras += 35m;
    if (extraDocumental) precioExtras += 20m;
    subtotal = precioServicio + precioExtras;
    descuento = 0;
    if (subtotal > 200m)
    {
        descuento = subtotal * 0.10m;
    }
    suplemento = 0;
    if (opcionModalidad == 2)
    {
        suplemento = subtotal * 0.20m;
    }
    total = subtotal - descuento + suplemento;
}

static void MostrarDeglose
    (
        string nombreServicio,
        decimal precioServicio,
        decimal precioExtras,
        decimal subtotal,
        decimal descuento,
        decimal suplemento,
        decimal total,
        int opcionModalidad
    )
{
    Console.WriteLine("\n*=-=-=-=-=-=-=-=-=-=-=-=-=-=-=*");
    Console.WriteLine("       DEGLOSE DE OPERACION");
    Console.WriteLine("*=-=-=-=-=-=-=-=-=-=-=-=-=-=-=*");
    Console.WriteLine($"Servicio: {nombreServicio}");   
    Console.WriteLine($"Preico de servicio: {precioServicio:F2} €");
    Console.WriteLine($"Precio de extras: {precioExtras:F2} €");
    Console.WriteLine("-------------------------------");
    Console.WriteLine($"Subtotal: {subtotal:F2} €");
    Console.WriteLine($"Descuento: -{descuento:F2} €");
    if (opcionModalidad == 2)
    {
        Console.WriteLine($"Suplemento urgente: +{suplemento:F2} €");
    }
    else
    {
        Console.WriteLine("Suplemento urgente: 0,00 €");
    }
    Console.WriteLine($"\n--------------------------------");
    Console.WriteLine($"TOTAL: {total:F2} €");
    Console.WriteLine("\n*=-=-=-=-=-=-=-=-=-=-=-=-=-=-=*");
}

Console.WriteLine();
Console.WriteLine("====================================");
Console.WriteLine("       CIERRE DE INVESTICORE");
Console.WriteLine("====================================");
Console.WriteLine($"Expedientes completados: {numeroExpediente}");
Console.WriteLine($"Recaudacion total: {recaudacionTotal:F2} euros");
Console.WriteLine("Gracias por utilizar InvestiCore");
Console.WriteLine("Hasta pronto");
