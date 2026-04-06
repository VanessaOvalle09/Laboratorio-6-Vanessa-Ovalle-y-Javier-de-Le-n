int numero = 0;
bool correcto;
string opcion;
int contadornumeros = 0;
int contadorespeciales = 0;
int contadoresnoespeciales = 0;
int digitos = 0;
int suma = 0;
int sumas = 0;


do
{
    Console.WriteLine("Ingrese un numero entero");
    correcto = int.TryParse(Console.ReadLine(), out numero);

    if (!correcto || numero < 0)
    {
        Console.WriteLine("Su numero no es valido intentelo de nuevo....");
    }

    if (numero % 2 ==0 && numero < 100)
    {
        contardigitos(numero);
        especial(digitos);
        SumarDigitos(numero);
        contadorespeciales++;
    }
    else
    {
        Console.WriteLine("Su numero no es especial");
        contadoresnoespeciales++;
    }
    contadornumeros++;

    Console.WriteLine("Desea continuar (s/n)?");
    opcion= Console.ReadLine();

    if (opcion == "s")
    {
        contardigitos(numero);
        especial(digitos);
        SumarDigitos(numero);
        contadorespeciales++;

    }
    if (opcion =="n")
    {
        break;
    }
    else
    {
        Console.WriteLine("Su respuesta no es valida.");
    }


} while (!correcto || numero < 0);

void contardigitos (int numero)
{
    if (numero % 2 == 0 && numero < 100)
    {
        digitos = 2;
    }
}

void SumarDigitos(int numero)
{
   int suma = 0;

    while (numero > 0)
      {
            suma = suma + (numero % 10);
            numero = numero / 10;
      }

    return;
}

void especial (int numero)
{
    if (digitos == 2)
    {
        Console.WriteLine("Su numero es especial");
    }
    else
    {
        Console.WriteLine("Su numero no es especial");
    }
}

void resultadosfinales ()
{
    Console.WriteLine("Total de numeros ingresados: " + contadornumeros);
    Console.WriteLine("Cantidad de numeros " + contadoresnoespeciales);
    Console.WriteLine("Cantidad de no especiales" + contadoresnoespeciales);
}
