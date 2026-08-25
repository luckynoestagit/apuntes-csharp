/*string Libro = "El programador pragmatico";

//estas listas ocupan espacio en memoria Array = fijo.
int [] numeros = {23, 45, 16, 37, 3, 99, 22};

Console.WriteLine(numeros[0]);
Console.WriteLine(Libro);


//lista dinamicas  permite anadir mas elementos, borrar y todo eso

List<int> numeros2 = new List<int> {1, 2, 9, 5, 6};

Console.WriteLine(numeros2[0]);

// si quiero ver todos los elemtos

Console.WriteLine(string.Join(",",numeros2));

// para elementos mixtos uso la palabra dynamic

dynamic[] datosMixtos = {"mi nombre", 12 , true, numeros[3]}; 

Console.WriteLine(string.Join(",", datosMixtos)); // numeros si no defino la posicion, dentro de datosmixtos solo se imprimira su tipo.

//diccionarios

Dictionary<int, string> jugadores = new Dictionary<int, string>();
// addicionar jugadores al diccionario

jugadores.Add(1,"Roberto");

Console.WriteLine(jugadores[1]); // aqui pongo la clave que defini para poder acceder al valor

//diccionarios que mapeen texto a texto

Dictionary<string, string> palabras = new Dictionary<string, string>();

palabras.Add("BR","Brasil");
palabras.Add("SP", "Sao Paulo");
palabras.Add("BH", "Beagá");

Console.WriteLine(palabras["BH"]);

//texto a una lista de texto

Dictionary<string, string[]> emails = new Dictionary<string, String []>();

string[] emailsJuan = { "juan@gmail.com"};
string [] emailsRicardo = {"ricardo@gmail.com","ricardo@hotmail.com"};

emails.Add("Juan", emailsJuan); // aqui creo la clave para emails y agrego la lista de otra variable lista
emails.Add("Ricardo", emailsRicardo);

Console.WriteLine(string.Join(",", emails["Juan"]));
Console.WriteLine(string.Join(", ", emails["Ricardo"]));

//constantes

const float pi = 3.14159265359F;

Console.WriteLine(pi);

//operadores 

Console.WriteLine(1+1);
Console.WriteLine(1-1);
Console.WriteLine(10*2);
Console.WriteLine(10/2);

//operadores compativos
Console.WriteLine(4 == 4);
Console.WriteLine( 4 != 4);
Console.WriteLine(4 < 5);
Console.WriteLine(4 >= 5);

//operadores Logicos
Console.WriteLine(true && true); //true
Console.WriteLine(true &&  false); // si hay uno falso es falso
Console.WriteLine(false && true );
Console.WriteLine(false && false);//false

Console.WriteLine(true || true); //true
Console.WriteLine(true || false); // si hay uno verdadero es verdadero
Console.WriteLine(false || true );
Console.WriteLine(false || false);//false

//condicionales

bool autorizado = true;

if(autorizado)
{
    Console.WriteLine("Puede ingresar");
}
else
{
    Console.WriteLine("No Puede ingresar");
}


// switch

string color = "amarillo";

switch (color)
{
    case "verde":
        Console.WriteLine("Exito");
        break;
    case "amarillo":
        Console.WriteLine("Advertencia");
        break;
    default:
        Console.WriteLine("Error");
        break;        
}

//funciones

int sumar (int primero, int segundo)
{
    return primero + segundo;
}

int resultado = sumar (5, 5);

Console.WriteLine(resultado);


// funciones con void

void multiplica (int primero, int segundo) // no devuelve nada, solo realiza la multiplicacion
{
    Console.WriteLine(primero * segundo);
}

multiplica(3, 2);

// revisar quicksort 

//  bucles foreach

string[] animales = {"perro", "gato", "tigre"};

foreach (string animal in animales)
{
    Console.WriteLine(animal);

}


//while 
int entero = 100;
int emergencia = 999;

while (entero <= emergencia)
{
    Console.WriteLine(entero);
    entero++;
}

*/

// creando objetos

Pelicula p = new Pelicula();
p.Titulo = "Matix";
p.Año = "1999";
p.Director = "hermanas Wachowski";
p.Describirse();


Empleado e = new Empleado();
e.nombre ="Marcos";
e.departamento= "finanzas";
e.salario= 1200;
e.imprimirDatos();