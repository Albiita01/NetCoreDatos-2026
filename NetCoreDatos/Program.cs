using NetCoreDatos;

Console.WriteLine("Acceso a datos");

Data03DeleteEnfermo data = new Data03DeleteEnfermo();
await data.ReadEnfermosAsync();
Console.WriteLine("Introduce la inscripción del enfermo a borrar");
int inscripcion = int.Parse(Console.ReadLine());
await data.DeleteEnfermoAsync(inscripcion);
await data.ReadEnfermosAsync();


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
Console.WriteLine("Fin del programa");
