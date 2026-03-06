int numero;
int suma = 0;
int contador = 0;
double promedio;
do
{
    Console.Write("Ingrese un número: ");
    numero = int.Parse(Console.ReadLine());
    if (numero != 0)
    {
        suma = suma + numero;
        contador++;
    }
} while (numero != 0);

if (contador > 0)
{
    promedio = suma / contador;
}
else
{
    promedio = 0;
}
Console.WriteLine("RESULTADOS");
Console.WriteLine($"Suma total: {suma}");
Console.WriteLine($"Cantidad de números: {contador}");
Console.WriteLine($"Promedio: {promedio}");