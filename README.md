# <h1 align="center">🔎 InvestiCore</h1>

<p align="center">
  <strong>Sistema de gestión para una agencia de investigación privada</strong>
</p>

---

## Descripción del proyecto

InvestiCore es una aplicación de consola desarrollada en **C#** para gestionar los servicios de una agencia de investigación privada.

El programa permite registrar expedientes de clientes, contratar servicios de investigación, añadir servicios adicionales, calcular importes y gestionar pagos. Además, incorpora un sistema de historial, consulta de justificantes e informes estadísticos sobre la actividad de la agencia.

---

## Funcionalidades principales

La aplicación cuenta con un menú principal que ofrece cinco opciones:

1. **Registrar nueva operación:** permite introducir los datos del cliente y del expediente, seleccionar un servicio principal, contratar servicios adicionales, elegir una modalidad y realizar el pago.
2. **Resumen de sesión:** muestra información sobre las operaciones confirmadas, la recaudación total, el importe medio y el expediente de mayor importe.
3. **Consultar historial:** permite visualizar las operaciones registradas y consultar sus justificantes mediante el número de expediente.
4. **Informe de actividad:** muestra el número de operaciones realizadas por servicio y modalidad.
5. **Salir:** finaliza la aplicación.

---

## Servicios disponibles

### Servicios principales

| Servicio | Precio |
|---|---:|
| Investigación documental | 80 € |
| Análisis de evidencias | 120 € |
| Investigación empresarial | 180 € |

### Servicios adicionales

| Servicio adicional | Precio |
|---|---:|
| Informe detallado | 25 € |
| Clasificación cronológica de evidencias | 35 € |
| Revisión documental adicional | 20 € |

Cada servicio adicional puede añadirse o quitarse durante la selección, pero solo puede contratarse una vez por expediente.

---

## Sistema de precios

InvestiCore aplica las siguientes condiciones económicas:

- **Modalidad normal:** no añade ningún suplemento.
- **Modalidad urgente:** incrementa el importe un 20 %.
- **Descuento:** se aplica un 10 % cuando el subtotal supera los 200 €.

El suplemento por urgencia se calcula sobre el subtotal, mientras que el descuento se aplica cuando se cumple la condición establecida.

Una vez calculado el importe final, el programa muestra el desglose de la operación, solicita el dinero entregado por el cliente y calcula el cambio correspondiente. Si el importe entregado es insuficiente, vuelve a solicitar el pago.

---

## Gestión de operaciones y estadísticas

El programa permite consultar y almacenar información de las operaciones confirmadas:

- Número de operaciones registradas.
- Historial de operaciones en orden de registro.
- Generación y consulta de justificantes individuales.
- Recaudación total de la agencia.
- Importe medio por operación.
- Operación de mayor importe y cliente correspondiente.
- Número de operaciones por servicio.
- Número de operaciones por modalidad.

La información se mantiene durante la ejecución del programa mediante diferentes estructuras de datos.

---

## Estructuras de datos utilizadas

Para organizar y almacenar la información se utilizan las siguientes estructuras:

- **Arrays:** almacenan los nombres de los servicios y sus precios.
- **List:** guarda el historial de las operaciones confirmadas.
- **Dictionary:** almacena los justificantes asociados a su número de expediente.
- **Matriz:** registra las operaciones realizadas según el servicio y la modalidad seleccionada.

---

## Tecnologías utilizadas

- **Lenguaje de programación:** C#.
- **Entorno de ejecución:** aplicación de consola.
- **Plataforma:** .NET.
- **Control de versiones:** Git y GitHub.
- **Entorno de desarrollo:** Visual Studio Code.

---

## ▶ Ejecución del programa

Para ejecutar el proyecto:

1. Abrir la carpeta del proyecto en Visual Studio Code o en otro entorno compatible con .NET.
2. Abrir una terminal en la carpeta donde se encuentra el archivo `.csproj`.
3. Ejecutar el siguiente comando:

```bash
dotnet run
```

4. Seguir las instrucciones que aparecen en la consola.

---

## Objetivo del proyecto

El objetivo de InvestiCore es poner en práctica y ampliar los conocimientos de programación en C#, trabajando con:

- Variables y tipos de datos.
- Estructuras condicionales.
- Bucles.
- Métodos y modularización.
- Arrays y matrices.
- Listas y diccionarios.
- Validación de datos.
- Operaciones matemáticas.
- Entrada y salida de datos por consola.
- Gestión de información durante la ejecución.

---

<p align="center">
  <strong>InvestiCore</strong><br>
  Gestión, investigación y precisión.
</p>
