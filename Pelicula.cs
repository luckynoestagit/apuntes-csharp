//pelicula.cs

class Pelicula
{
    public string Titulo ="";
    public string Director ="";
    public string Año = "";

    public void Describirse()
    {
        Console.WriteLine($"{Titulo} dirigida por {Director} en {Año}");
    }
}