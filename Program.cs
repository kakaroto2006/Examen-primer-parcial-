using System;

class Program
{
    static void Main()
    {
        try
        {
            Console.WriteLine("=== SISTEMA DE GESTIÓN DE NOTAS ===\n");

            // Crear el alumno y la asignatura (sin declarar clases aquí)
            Alumno alumno = new Alumno("Oscar Armando", "20251101", "oscar.armando@unah.edu.hn");
            Asignatura asignatura = new Asignatura("Programación II", "Ing. López", "Lunes y Miércoles 8:00 - 10:00 AM");

            // Crear matrícula con alumno y asignatura
            Matricula matricula = new Matricula(alumno, asignatura);

            Console.WriteLine($"Alumno: {alumno.Nombre: Oscar}");
            Console.WriteLine($"Cuenta: {alumno.NumeroCuenta:T32511271}");
            Console.WriteLine($"Correo: {alumno.Email:oscar_uclesunitec.edu}");
            Console.WriteLine($"Asignatura: {asignatura.NombreAsignatura:Matematicas}");
            Console.WriteLine($"Docente: {asignatura.NombreDocente:Jose}");
            Console.WriteLine($"Horario: {asignatura.Horario:Lunes y Miércoles 7 - 12}\n");

            // Ingreso de notas del usuario
            Console.Write("Ingrese la nota del Primer Parcial (máx 15): ");
            double n1 = double.Parse(Console.ReadLine());

            Console.Write("Ingrese la nota del Segundo Parcial (máx 15): ");
            double n2 = double.Parse(Console.ReadLine());

            Console.Write("Ingrese la nota del Tercer Parcial (máx 40): ");
            double n3 = double.Parse(Console.ReadLine());

            // Validar notas
            matricula.ValidarNotas(n1, n2, n3);

            // Agregar notas a la lista
            matricula.NotasParciales.Add(n1);
            matricula.NotasParciales.Add(n2);
            matricula.NotasParciales.Add(n3);

            // Calcular nota final usando la interfaz
            double notaInterfaz = matricula.CalcularNotaFinal();
            string mensajeInterfaz = matricula.ObtenerMensajeNota(notaInterfaz);

            // Calcular nota final usando la sobrecarga
            double notaSobrecarga = matricula.CalcularNotaFinal(n1, n2, n3);
            string mensajeSobrecarga = matricula.ObtenerMensajeNota(notaSobrecarga);

            // Mostrar resultados
            Console.WriteLine("\n=== RESULTADOS ===");
            Console.WriteLine($"Nota Final (método interfaz): {notaInterfaz} - {mensajeInterfaz}");
            Console.WriteLine($"Nota Final (método sobrecargado): {notaSobrecarga} - {mensajeSobrecarga}");
        }
        catch (FormatException)
        {
            Console.WriteLine("\nError: Ingrese valores numéricos válidos para las notas.");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"\nValidación fallida: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\nError inesperado: {ex.Message}");
        }
    }
}
