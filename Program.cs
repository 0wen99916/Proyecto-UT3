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

            if (ConfirmarOperacion())
            {
                Console.WriteLine("Operacion confirmada.");
        
                Console.WriteLine();
                Console.WriteLine("-----------------------");
                Console.WriteLine("COBRO EXPEDIENTE");
                RegistrarPago(total, out dineroEntregado, out cambio);
                numeroExpediente++;
                informeActividad[opcionServicio - 1, opcionModalidad - 1]++;
                recaudacionTotal = recaudacionTotal + total;

                if (numeroExpediente == 1 || total > importeMaximo)
                {
                    importeMaximo = total;
                    clienteMayorImporte = nombreCliente;
                }

                Console.WriteLine("Pago realizado correctamente");
                Console.WriteLine($"Cambio a devolver: {cambio:F2} €");

                Console.WriteLine();
                string textoJustificante = GenerarJustificante
                    (
                    numeroExpediente,
                    nombreCliente,
                    nombreExpediente,
                    nombreServicio,
                    precioServicio,
                    extraInforme,
                    extraCronologico,
                    extraDocumental,
                    opcionModalidad,
                    subtotal,
                    descuento,
                    suplemento,
                    total,
                    dineroEntregado,
                    cambio
                    );
                justificantes.Add(numeroExpediente, textoJustificante);
                historial.Add($"{numeroExpediente} | {nombreCliente} | {total:F2} €");
                Console.WriteLine(textoJustificante);
                }
            }         
            else if (opcion == 2)
            {
                MostrarResumen(
                    numeroExpediente,
                    recaudacionTotal,
                    importeMaximo,
                    clienteMayorImporte
                );
            }
            else if (opcion == 3)
            {
                MostrarHistorial(historial);
                if (historial.Count > 0)
                {
                    ConsultarJustificante(justificantes);
                }
            }
            else if (opcion == 4)
            {
                MostrarInformeActividad(servicios, informeActividad);
            }
            else if (opcion == 0)
            {
                Console.WriteLine("Gracias por utilizar InvestiCore");
            }
            else
            {
                Console.WriteLine("Opcion invalida");
            }
    Console.WriteLine();
} while (opcion != 0);

static void MostrarMenu()
{
    Console.WriteLine("\n*==============================*");
    Console.WriteLine("          INVESTICORE");
    Console.WriteLine("    Gestor De Investigaciones");
    Console.WriteLine("*==============================*");
    Console.WriteLine();
    Console.WriteLine("1. Registrar nueva operacion");
    Console.WriteLine("2. Resumen de sesion");
    Console.WriteLine("3. Consulatr historial");
    Console.WriteLine("4. Informe de actividad");
    Console.WriteLine("0. Salir");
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

static bool ConfirmarOperacion()
{
    int opcion;
    Console.WriteLine("\nDesea confirmar esta operacion?");
    Console.WriteLine("1. Confirmar y continuaral pago");
    Console.WriteLine("2. Cancelar operacion");
    do
    {
        Console.Write("Selecciona una opcion: ");
        opcion = LeerOpcion();
        if (opcion < 1 || opcion > 2)
        {
            Console.WriteLine("Opcion incorrecta. Introduce 1 o 2");
        } 
    } while (opcion < 1 || opcion > 2);
    return opcion == 1;
}

static void RegistrarPago(decimal total, out decimal dineroEntregado, out decimal cambio)
{
    dineroEntregado = 0;
    do
    {
        Console.Write($"El importe total es {total:F2} €. Introduce el dinero entregado: ");
        if (!decimal.TryParse(Console.ReadLine(), out dineroEntregado))
        {
            Console.WriteLine("Introduce una cantidad valida");
            dineroEntregado = 0;
        }
        else if (dineroEntregado < total)
        {
            Console.WriteLine("Dinero insuficiente. Introduce una cantidad mayor o igual al total");
        }
    } while (dineroEntregado < total);
    cambio = dineroEntregado - total;
}

static string GenerarJustificante
    (
    int numeroExpediente,
    string nombreCliente,
    string nombreExpediente,
    string nombreServicio,
    decimal precioServicio,
    bool extraInforme,
    bool extraCronologico,
    bool extraDocumental,
    int opcionModalidad,
    decimal subtotal,
    decimal descuento,
    decimal suplemento,
    decimal total,
    decimal dineroEntregado,
    decimal cambio
    )
{
    string justificante = "";
    justificante += "\n====================================\n";
    justificante += "       INVESTICORE | Justificante     ";
    justificante += "\n====================================\n";
    justificante += $"Numero: {numeroExpediente}\n";
    justificante += $"Cliente: {nombreCliente}\n";
    justificante += $"Expediente: {nombreExpediente}\n";
    justificante += "-----------------------------------\n";
    justificante += $"Servicios: {nombreServicio}\n";
    justificante += $"Precio: {precioServicio:F2} €\n";
    justificante += $"SERVICIOS ADICIONALES\n";
    if (extraInforme)
        justificante += "Informe detallado: 25,00 €\n";
    if (extraCronologico)
        justificante += "Clasificacion cronologica: 35,00 €\n";
    if (extraDocumental)
        justificante += "Revision documental: 20,00 €\n";
    justificante += "-----------------------------------\n";
    justificante += opcionModalidad == 1
        ? "Modalidad: Normal\n"
        : "Modalidad: Urgente\n";
    justificante += $"Subtotal: {subtotal:F2} €\n";
    justificante += $"Descuento: {descuento:F2} €\n";
    justificante += $"Suplemento: {suplemento:F2} €\n";
    justificante += $"TOTAL: {total:F2} €\n";
    justificante += $"Dinero entregado: {dineroEntregado:F2} €\n";
    justificante += $"Cambio: {cambio:F2} €\n";
    justificante += "====================================\n";
    return justificante;
}

static void MostrarHistorial(List<string> historial)
{
    Console.WriteLine("\n====================================");
    Console.WriteLine("       HISTORIAL DE OPERACIONES");
    Console.WriteLine("====================================");
    if (historial.Count == 0)
    {
        Console.WriteLine("Todavia no hay operaciones registradas");
    }
    else
    {
        for (int i = 0; i < historial.Count; i++)
        {
            Console.WriteLine(historial[i]);
        }
    }
    Console.WriteLine("====================================");
}

static void ConsultarJustificante(Dictionary<int, string> justificantes)
{
    Console.WriteLine("\n====================================");
    Console.WriteLine("        CONSULTAR JUSTIFICANTE");
    Console.WriteLine("====================================");
    Console.WriteLine("Introduce el numero de expediente: ");
    int numero = LeerOpcion();
    if (justificantes.ContainsKey(numero))
    {
        Console.WriteLine(justificantes[numero]);
    }
    else
    {
        Console.WriteLine("No existe justificante con ese numero.");
    }   
}

static void MostrarResumen
(
    int numeroExpediente,
    decimal recaudacionTotal,
    decimal importeMaximo,
    string clienteMayorImporte
)
{
    Console.WriteLine("\n====================================");
    Console.WriteLine("          RESUMEN DE SESION");
    Console.WriteLine("====================================");
    if (numeroExpediente == 0)
    {
        Console.WriteLine("Todavia no hay operaciones registradas");
    }
    else
    {
        decimal importeMedio = recaudacionTotal /numeroExpediente;
        Console.WriteLine($"Operaciones confirmadas: {numeroExpediente}");
        Console.WriteLine($"Recaudacaion total: {recaudacionTotal:F2} €");
        Console.WriteLine($"Importe: {importeMedio:F2} €");
        Console.WriteLine($"Mayor Importe: {importeMaximo:F2} €");
        Console.WriteLine($"Cliente: {clienteMayorImporte}");
    }
    Console.WriteLine("====================================");

}

static void MostrarInformeActividad(string[] servicios, int[,] informeActividad)
{
    int totalGeneral = 0;
    Console.WriteLine("\n====================================");
    Console.WriteLine("        INFORME DE ACTIVIDAD");
    Console.WriteLine("====================================");
    Console.WriteLine("\nOPERACIONES POR SERVICIO:");
    for (int i = 0; i < servicios.Length; i++)
    {
        int totalServicio = 0;
        for (int j = 0; j < 2; j++)
        {
            totalServicio += informeActividad[i, j];
        }
        Console.WriteLine($"{servicios[i]}: {totalServicio}");
        totalGeneral += totalServicio;
    }
    Console.WriteLine("OPERACIONES POR MODALIDAD: ");
    for (int j = 0; j < 2; j++)
    {
        int totalModalidad = 0;
        for (int i = 0; i < servicios.Length; i++)
        {
            totalModalidad += informeActividad [i,j];
        }

        if (j == 0)
        {
            Console.WriteLine($"Modalidad normal: {totalModalidad}");
        }
        else
        {
            Console.WriteLine($"Modalidad urgente: {totalModalidad}");
        }
    }
    Console.WriteLine("\n====================================");
    Console.WriteLine($"TOTAL OPERACIONES: {totalGeneral}");
    Console.WriteLine("====================================");

}

Console.WriteLine();
Console.WriteLine("====================================");
Console.WriteLine("       CERRANDO INVESTICORE");
Console.WriteLine("====================================");
Console.WriteLine($"Expedientes completados: {numeroExpediente}");
Console.WriteLine($"Recaudacion total: {recaudacionTotal:F2} euros");
Console.WriteLine("Gracias por utilizar InvestiCore");
Console.WriteLine("Hasta pronto");

