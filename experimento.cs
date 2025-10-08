using System;

class Program
{
    static void Main()
    {
        // Crear una instancia de Random
        Random rand = new Random();

        // Definir las cantidades de cada color
        int rojas = 10;
        int azules = 20;
        int naranjas = 15;

        // Calcular el total de esferas
        int total = rojas + azules + naranjas;

        // Crear un array que represente todas las esferas
        int[] caja = new int[total];

        // Llenar el array con los valores de cada color
        int index = 0;
        for (int i = 0; i < rojas; i++)
        {
            caja[index++] = 1; // 1 para rojo
        }
        for (int i = 0; i < azules; i++)
        {
            caja[index++] = 2; // 2 para azul
        }
        for (int i = 0; i < naranjas; i++)
        {
            caja[index++] = 3; // 3 para naranja
        }

        // Realizar la extracción aleatoria
        int resultado = caja[rand.Next(total)];

        // Mostrar el resultado
        string colorResultado = "";
        switch (resultado)
        {
            case 1:
                colorResultado = "Roja";
                break;
            case 2:
                colorResultado = "Azul";
                break;
            case 3:
                colorResultado = "Naranja";
                break;
        }

        Console.WriteLine($"Se extrajo una esfera de color: {colorResultado}");
    }
}
