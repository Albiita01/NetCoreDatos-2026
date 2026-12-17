using NetCoreDatos;
using NetCoreDatos.Repositories;
using System.Net.NetworkInformation;

Console.WriteLine("Acceso a datos \n");

RepositorySalas repo = new RepositorySalas();
List<string> salas = await repo.GetNombresSalaAsync();
foreach (string s in salas)
{
    Console.WriteLine(s);
}
Console.WriteLine("\nNombre de la sala a modificar");
string oldname = Console.ReadLine();
Console.WriteLine("Nuevo nombre de la sala");
string newname = Console.ReadLine();
int registros = await repo.UpdateNombreSalaAsync(oldname, newname);
Console.WriteLine($"Filas afectadas: {registros}");
salas.Clear();
salas = await repo.GetNombresSalaAsync();
foreach (string s in salas)
{
    Console.WriteLine(s);
}



//Data04Salas data = new Data04Salas();
//await data.GetNombresSalaAsync();
//Console.WriteLine("\nIntroduce el nombre de la sala a cambiar");
//string antiguo = Console.ReadLine();
//Console.WriteLine("Introduce el nombre nuevo");
//string nuevo = Console.ReadLine();
//await data.UpdateNombreSalaAsync(antiguo, nuevo);


//Data03DeleteEnfermo data = new Data03DeleteEnfermo();
//await data.ReadEnfermosAsync();
//Console.WriteLine("Introduce la inscripción del enfermo a borrar");
//int inscripcion = int.Parse(Console.ReadLine());
//await data.DeleteEnfermoAsync(inscripcion);
//await data.ReadEnfermosAsync();


//Data02Parametros data = new Data02Parametros();
//Console.WriteLine("Introduce el número de departamento a buscar");
//string dato = Console.ReadLine();
//await data.BuscarEmpleadosDepartamentoAsync(int.Parse(dato));

//data.BuscarEmpleadosDepartamentoParametro(dato);
//data.BuscarEmpleadosDepartamento(dato);


//Data01FirstConnection data = new Data01FirstConnection();
//data.Conectar();
//data.LeerDatos();
//data.Desconectar();
Console.WriteLine("\nFin del programa");
