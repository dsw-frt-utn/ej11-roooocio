using Dsw2026Ej11.Domain;
using Dsw2026Ej11.Collections;
namespace Dsw2026Ej11.Tests;


internal class Ejemplos
{
    //Agregar 3 alumnos a la lista
    //Listar por consola los alumnos
    //Buscar por nombre un alumno que exista y mostrar por consola
    //Buscar por nombre un alumno que no exista y mostrar por consola el texto "No existe"
    //Eliminar un alumno y listar por consola los alumnos
    //Eliminar el primer elemento de la lista y listar por consola los alumnos
    public static void EjemploList()
    {
        CasoList casoList = new CasoList();
        Alumno alumno1 = new Alumno(11111, "Maria", 9.5);
        Alumno alumno2 = new Alumno(22222, "Pedro", 7.2);
        Alumno alumno3 = new Alumno(33333, "Juan", 8.4);

        casoList.AgregarAlumno(alumno1);
        casoList.AgregarAlumno(alumno2);
        casoList.AgregarAlumno(alumno3);

        foreach(var alu in casoList.ObtenerAlumnos())
        {
            Console.WriteLine(alu);
        }

        Console.WriteLine("Buscando a 'Maria':");
        Alumno? encontrado = casoList.BuscarPorNombre("Maria");
        Console.WriteLine(encontrado != null ? encontrado : "No existe");

        Console.WriteLine("Buscando a 'Pedro':");
        Alumno? noEncontrado = casoList.BuscarPorNombre("Pedro");
        Console.WriteLine(noEncontrado != null ? noEncontrado : "No existe");

        Console.WriteLine("Eliminando a Pedro");
        casoList.EliminarAlumno(alumno2);
        Console.WriteLine("Lista luego de eliminar a pedro:");
        foreach(var alu in casoList.ObtenerAlumnos())
        {
            Console.WriteLine(alu);
        }

        Console.WriteLine("Eliminando el primer elemento (posicion 0)");
        casoList.EliminarEnPosicion(0);
        Console.WriteLine("Lista final:");
        foreach (var alu in casoList.ObtenerAlumnos())
        {
            Console.WriteLine(alu);
        }
    }


    //Agregar 3 alumnos al diccionario
    //Listar por consola los alumnos
    //Buscar un alumno por clave y mostrar por consola
    //Buscar un alumno por clave, pero que no exista, y mostrar por consola el texto "No existe"
    //Eliminar un alumno por clave y listar por consola los alumnos
    public static void EjemploDictionary()
    {
        CasoDictionary casoDict = new CasoDictionary();

        Alumno alu1 = new Alumno(44444, "Lourdes", 6.8);
        Alumno alu2 = new Alumno(55555, "Blas", 9.0);
        Alumno alu3 = new Alumno(88888, "Joaquin", 7.5);

        casoDict.AgregarAlumno(alu1);
        casoDict.AgregarAlumno(alu2);
        casoDict.AgregarAlumno(alu3);

        Console.WriteLine("Alumnos en el diccionario:");
        foreach (KeyValuePair<int,Alumno> par in casoDict.ObtenerDiccionario())
        {
            Console.WriteLine($"Clave [Legajo: {par.Key}] -> {par.Value}");
        }

        Console.WriteLine("Buscando legajo 55555:");
        Alumno? encontrado = casoDict.BuscarPorLegajo(55555);
        Console.WriteLine(encontrado != null ? encontrado : "No existe");

        Console.WriteLine("Buscando legajo 44444:");
        Alumno? noEncontrado = casoDict.BuscarPorLegajo(44444);
        Console.WriteLine(noEncontrado != null ? noEncontrado : "No existe");

        Console.WriteLine("Eliminando legajo 88888");
        casoDict.EliminarPorLegajo(88888);
        Console.WriteLine("Diccionario despues de eliminar:");
        foreach (KeyValuePair<int, Alumno> par in casoDict.ObtenerDiccionario())
        {
            Console.WriteLine($"Clave [Legajo: {par.Key}] -> {par.Value}"); ;
        }

    }



   

    //Realizar una llamada a cada método definido en CasoLinq y mostar por consola según corresponda
    public static void EjemploLinq()
    {
        CasoLinq casoLinq = new CasoLinq();
        var primero = casoLinq.GetPrimero();
        Console.WriteLine($"1. Primer libro: {(primero != null ? primero.Titulo : "No hay libros")}");
        var ultimo = casoLinq.GetUltimo();
        Console.WriteLine($"2. Ultimo libro: {(ultimo != null ? ultimo.Titulo : "No hay libros")}");
        Console.WriteLine($"3. Suma total de precios: {casoLinq.GetTotalPrecios():C}");

        decimal promedio = casoLinq.GetPromedioPrecios();
        Console.WriteLine($"4. Promedio de precios: {promedio:C}");


        Console.WriteLine("\n5. Libros con ID mayor a 15:");
        foreach (var libro in casoLinq.GetListById())
        {
            Console.WriteLine($"     ID:{libro.Id} - {libro.Titulo}");
        }

        Console.WriteLine("\n6. Lista formateada de libros:");
        var listaStrings = casoLinq.GetLibros();
        for(int i=0; i< Math.Min(3, listaStrings.Count); i++)
        {
            Console.WriteLine($"      {listaStrings[i]}");
        }
        var caro = casoLinq.GetMayorPrecio();
        Console.WriteLine($"\n7. Libro mas caro: {(caro != null ? $"{caro.Titulo} ({ caro.Precio:C})" :"No hay")}");
        var barato = casoLinq.GetMenorPrecio();
        Console.WriteLine($"8. Libro mas barato: {(barato != null ? $"{barato.Titulo} ({barato.Precio:C})" :"No hay")}");

        Console.WriteLine($"\n9. Libros que superan el promedio de {promedio:C}:");
        foreach(var libro in casoLinq.GetMayorPromedio())
        {
            Console.WriteLine($"     {libro.Titulo} ({libro.Precio:C})");

        }
        Console.WriteLine("\n10. Primeros 3 libros ordenados alfabeticamente de Z-A");
        var ordenados = casoLinq.GetLibrosOrdenadosPorTituloDesc();
        for(int i=0; i< Math.Min(3, ordenados.Count); i++)
        {
            Console.WriteLine($"     {ordenados[i].Titulo}");
        }
    }
}
