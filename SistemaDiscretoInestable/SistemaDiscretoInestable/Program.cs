// See https://aka.ms/new-console-template for more information

Console.WriteLine("Bienvenido al sistema discreto de un elevador");
Console.WriteLine("Ingrese el número de pisos del edificio: ");
int numeroPisos = Convert.ToInt32(Console.ReadLine());
Console.WriteLine("Ingrese el número maximo de personas que pueden ingresar al elevador: ");
int numeroMaxPersonas = Convert.ToInt32(Console.ReadLine());

int personasDentro = 0;
int opcion = 0;
while (opcion != 3)
{
    Console.WriteLine("Seleccione una opción: ");
    Console.WriteLine("1. Utilizar elevador");
    Console.WriteLine("2. Salir del elevador");
    opcion = Convert.ToInt32(Console.ReadLine());
    switch (opcion)
    {
        case 1:
            Console.WriteLine("Iniciando elevador...");
            eligiendoPisos(personasDentro, numeroPisos);
            break;
        case 2:
            Console.WriteLine("Saliendo del elevador...");
            break;
        default:
            Console.WriteLine("Opción no válida, por favor seleccione una opción válida.");
            break;
    }
}

void eligiendoPisos(int personasDentro, int numeroPisos)
{
    int personasSalen = 0;
    
        int personasAux = 0;
        Console.WriteLine("Ingrese el numero de personas que subiran al elevador");
        personasAux = Convert.ToInt32(Console.ReadLine());

        personasDentro += personasAux;

    if (personasDentro != 0)
    {
        Console.WriteLine("El numero de personas dentro del elevador es de: " + personasDentro);

        Console.WriteLine("Ingrese que piso desea visitar");
        int pisoIngresados = Convert.ToInt32(Console.ReadLine());
        if (pisoIngresados <= numeroPisos)
        {
            Console.WriteLine("Utilizando elevador...");

            bool val = true;

            while (val == true)
            {
                Console.WriteLine("Ingrese el numero de personas que saldran en este piso: ");
                personasSalen = Convert.ToInt32(Console.ReadLine());



                if (personasSalen > personasDentro)
                {
                    Console.WriteLine("El numero ingresado no es valido, intentelo de nuevo");
                }
                else
                {
                    val = false;
                }
                personasDentro *= 2; //Cada vez que salen personas la cantidad dentro del elevador se duplica.
            }
            personasDentro -= personasSalen;

            if (personasDentro != 0)
            {
                eligiendoPisos(personasDentro, numeroPisos);
            }
        }
        else
        {
            Console.WriteLine("El piso ingresado no es válido, por favor ingrese un piso válido.");
        }
    }
}