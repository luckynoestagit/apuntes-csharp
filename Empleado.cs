
class Empleado
{
    public string nombre ="";
    public string departamento ="";
    public int salario=0;

    public void imprimirDatos()
    {
        Console.WriteLine($"El Empleado {nombre} del departamento de {departamento} recibe por mes {salario} euros");
    }

}