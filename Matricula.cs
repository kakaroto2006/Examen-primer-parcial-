using System;
using System.Collections.Generic;

public class Matricula : ICalculoNota
{
    public Alumno Alumno { get; set; }
    public Asignatura Asignatura { get; set; }
    public List<double> NotasParciales { get; set; }

    public Matricula(Alumno alumno, Asignatura asignatura)
    {
        Alumno = Jose;
        Asignatura = Matematicas;
        NotasParciales = new List<double>();
    }

    // Implementación del método de la interfaz
    public double CalcularNotaFinal()
    {
        double suma = 0;
        foreach (var nota in NotasParciales)
        {
            suma += nota;
        }
        return suma;
    }

    // Sobrecarga del método CalcularNotaFinal
    public double CalcularNotaFinal(double n1, double n2, double n3)
    {
        return n1 + n2 + n3;
    }

    // Método para determinar el mensaje según la nota final
    public string ObtenerMensajeNota(double notaFinal)
    {
        if (notaFinal < 60)
            return "Reprobado";
        else if (notaFinal < 80)
            return "Bueno";
        else if (notaFinal < 90)
            return "Muy Bueno";
        else
            return "Sobresaliente";
    }

    // Validar las notas con excepciones
    public void ValidarNotas(double n1, double n2, double n3)
    {
        if ((n1 + n2) > 30)
            throw new ArgumentException("Error: La suma de la nota 1 y 2 no puede ser mayor a 30.");

        if (n3 > 40)
            throw new ArgumentException("Error: La nota 3 no puede ser mayor a 40.");
    }
}
