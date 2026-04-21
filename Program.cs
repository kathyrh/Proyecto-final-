
//sumatoria de dos numeros


int a = 5; //valor numerico entero
float b = 3.15f; //valor numerico decimal
double numeroDecimal = 5.64578; // valor numerico decimal con mayor precision
string nombre = "curso de introduccion d "; //valor de texto
char letra = 'b'; // valor de un solo caracter 
bool boleano = true; //valor booleano (verdadero o falso)

//Declaracion de variables para la sumatoria de dos numeros 
int num1, num2, total;

//inicializar variables 
num1 = 0;
num2 = 0;
total = 0;

//Entrada de datos por parte del usuario
Console.WriteLine("Digite un numero");
num1 = Convert.ToInt32(Console.ReadLine()); //convertir el valor ingresando a un numero entero
Console.WriteLine("Digite otro numero");
num2 = Convert.ToInt32(Console.ReadLine()); // convertir el valor ingresando un numero entero

//Proceso de la sumatoria

total = num1 + num2;
//Salida de datos
//Console.WriteLine(num1 + "Sumatoria es de" + total);

//

//Condiciones 
int x = 10;
int y = 5;
if (x > y)
{
    Console.WriteLine(x +" es mayor que y");
}
else if (y > x)
{
    Console.WriteLine(x + " es menor que y");
}
else if(x==y)
{
    Console.WriteLine(x + " es igual a y");
}
else
{
    
}
