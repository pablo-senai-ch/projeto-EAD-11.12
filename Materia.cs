using System;
using System.Collections.Generic;
using System.Linq;

class Materia
{
    public string Nome { get; set; }
    public double Nota { get; set; }

    // Construtor para inicializar o nome da matéria
    public Materia(string nome)
    {
        Nome = nome;
    }
}

