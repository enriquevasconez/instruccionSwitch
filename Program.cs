using static System.Runtime.InteropServices.JavaScript.JSType;

class Program
{
    private static void Main(string[] args)
    {



        /*var data = 2;
        //Expreción switch1 izquiera lo que evaluamos con swithc y derecha lo que retornamos
        var resultado = data switch
        {
            1 => "Alex",
            2 => "javier",
            3 => "PDH"
        };
        Console.Write(resultado);*/

        var (a,b, opcion) = (2,6,"+");
        //Expreción switch2 izquiera lo que evaluamos con swithc y derecha lo que retornamos, en esta caso multiples objetos
       //Las funciones deben retornar el mismo tipo de dato
        var resultado = opcion switch
        {
            "+" => a+b,
            "-" => a-b,
            "*" => a*b
        };
        Console.Write("Resultado {0}" ,resultado);
        Console.ReadLine();



        /* switch (data)
         {
             case 5:
                 Console.WriteLine("Case{0}", data);
                 break;
             case 6:
                 Console.WriteLine("Case{0}", data);
                 break;
             default:
                 Console.WriteLine("Case{0}", " default");
                 break;
         }*/
    }
}