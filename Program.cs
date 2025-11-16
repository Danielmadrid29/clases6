int cantidadNotas = 0;

double sumaNotas = 0; 

try
{
    
bool entradaValida = false;

    do
    {
        
    try
        {
           Console.WriteLine("Ingrese la cantidad de notas a promediar");
           cantidadNotas = int.Parse(Console.ReadLine());  

          if(cantidadNotas <= 0)
            {
                
            throw new Exception("El numero de notas debe ser mayor que cero.");


            }


           entradaValida = true;


        }
        catch (FormatException)
        {
          Console.WriteLine("Error: debe ingresar un numero entero valido. Intente de nuevo.\n");  


        }
      catch(Exception ex)
        {
          Console.WriteLine($"X {ex.Message}\n");   

        }


}while(!entradaValida);

for(int i = 1; i <= cantidadNotas; i++)
    {
       bool notaValida = false;


       do
        {
            
            try
            {
               Console.WriteLine($"Ingrese la nota #{i}:");
               double nota = double.Parse(Console.ReadLine());

               if(nota < 0 || nota > 100)
                {
                    
                  throw new Exception("La nota debe estar entre 0 y 100.");


                }  
              sumaNotas += nota;
              notaValida = true;

             }
            catch (FormatException)
            {
               Console.WriteLine("Error: Debe ingresar un numero valido para la nota.\n");  


            }
            catch(Exception ex)
            {
             Console.WriteLine($"X {ex.Message}\n");    


            }


       } while(!notaValida);
       
} 

double promedio = sumaNotas / cantidadNotas;

Console.WriteLine("\n=====================================");
Console.WriteLine($"El promedio final es: {promedio:F2}");
Console.WriteLine("=======================================");

}
catch(Exception ex)
{
Console.WriteLine($"\n Ocurrio un inesperado: {ex.Message}");    


} 


Console.WriteLine("\nPresione cualquier tecla para salir...");
Console.ReadKey();