// See https://aka.ms/new-console-template for more information

using Migrador_Cuotas.DA;

try
{
    var cajas = ObtenerCajas.Execute();
    Console.WriteLine("Terminado con exito");
}
catch (Exception ex)
{
    Console.WriteLine(ex.StackTrace);
}
