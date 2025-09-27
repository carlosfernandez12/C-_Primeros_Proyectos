using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic;

class Program
{
    static void Main()
    {
        Console.WriteLine("hola soy Axel y estoy en c#");

        //esto es un comentario

        /*
        esto es
        un comentario 
        :)       
       */
        string axel = "estoy aprendendiendo c#";
        int numero = 22;

        numero = numero + 10;

        float numerof = 24.92f;
        double numerod = 24.20;
        dynamic numerody = 76.43;
        dynamic numerody2 = "los se :D";

        bool mybool = true;
        Console.WriteLine(mybool);

        var myvar = "mi variable de tipo inferido";
        Console.WriteLine(myvar);


        Console.WriteLine(numerody + numerody2);
        Console.WriteLine(numerod);
        Console.WriteLine(numerof);
        Console.WriteLine(numero);
        Console.WriteLine(numero - 2);
        Console.WriteLine(axel);

        Console.WriteLine($"hola soy axel y tengo {numero} y {axel}");


        const String variable = "axelitoblue";

        Console.WriteLine(variable);

        // Estructuras

        var miarray = new string[] { "Fernandez", "Axel", "Axelitoblue" };

        var midiccionario = new Dictionary<string, int>
        {
            {"Axel", 22},
            {"Luis", 32},
            {"Kevin", 25}
        };

        Console.WriteLine(midiccionario["Luis"]);

        var mituple = ("Axel", "Luis", "Kevin");

        Console.WriteLine(mituple);

        Console.WriteLine(miarray[1]);

        //bucles

        for (int index = 3; index < 10; index++)
        {
            Console.WriteLine(index);
        }

        foreach (var myItem in midiccionario)
        {
            Console.WriteLine(myItem);
        }


        //Flujos 

        if (numero == 32)
        {
            Console.WriteLine("efectivamente chato!!");
        }
        else if (numero == 32 || mybool == true)
        {
            Console.WriteLine("talvez mijo, talvez ;D");
        }
        else
        {
            Console.WriteLine("estas wey!!");
        }

        //Funciones

        mifuncion();
        Console.WriteLine(mifuncionreturn(5));

        var myClass = new myClass("que tal mis nenes");
        myClass.minombre = "AXELITOBLUE";
        Console.WriteLine(myClass.minombre);
    }
    //clases
        
    static void mifuncion()
    {
        Console.WriteLine("mis lentes lesly chao");
    }

    static int mifuncionreturn(int param)
    {
        return 22 + param;
    }

    class myClass
    {
        public string minombre { get; set; }

        public myClass(string micurrentnombre)
        {
            minombre = micurrentnombre; 
        }
    }


}