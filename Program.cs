Console.WriteLine("EJERCICIO_1");                                    //Numero de la practica
Console.WriteLine("CÁLCULO DEL PROMEDIO DE TRES CALIFICACIONES");    //Nombre del ejercicio
Console.WriteLine();                                                 //Instruccion para dejar un espacio en blanco en la consola

Console.Write("Ingrese la primera calificación: ");
double calificacion1 = Convert.ToDouble(Console.ReadLine());

Console.Write("Ingrese la segunda calificación: ");
double calificacion2 = Convert.ToDouble(Console.ReadLine());

Console.Write("Ingrese la tercera calificación: ");
double calificacion3 = Convert.ToDouble(Console.ReadLine());

double promedio = (calificacion1 + calificacion2 + calificacion3) / 3.0;

Console.WriteLine();
Console.WriteLine($"El promedio de las tres calificaciones es: {promedio:F2}");

if (promedio >= 70)
{
    Console.WriteLine("Alumno Aprobado");
}
else
{
    Console.WriteLine("Alumno Reprobado");
}
if (promedio >= 0 && promedio <= 50)
{
    Console.WriteLine("alumno deficiente");
}
else if (promedio >= 51 && promedio < 69)
{
    Console.WriteLine("Requiere Apoyo");
}
else if (promedio >= 70 && promedio <= 80)
{
    Console.WriteLine("Alumno Regular");
}
else if (promedio >= 81 && promedio <= 90)
{
    Console.WriteLine("Alumno Bueno");
}
else if (promedio >= 91 && promedio <= 100)
{
    Console.WriteLine("Alumno Excelente");
}