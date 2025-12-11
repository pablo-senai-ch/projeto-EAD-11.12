class Program
{
    static void Main()
    {
        // Criando instâncias da classe Materia
        var materias = new List<Materia>
        {
            new Materia("Português"),
            new Materia("Matemática"),
            new Materia("Geografia"),
            new Materia("História"),
            new Materia("Física")
        };

        // Entrada das notas para cada matéria
        foreach (var materia in materias)
        {
            Console.Write($"Digite a nota de {materia.Nome}: ");
            materia.Nota = double.Parse(Console.ReadLine());
        }

        // Chamando o método que encontra a(s) matéria(s) com a melhor nota
        ExibirMelhorNota(materias);
    }

    static void ExibirMelhorNota(List<Materia> materias)
    {
        // Encontrando a maior nota
        var maiorNota = materias.Max(m => m.Nota);

        // Encontrando as matérias com a maior nota
        var melhoresMaterias = materias.Where(m => m.Nota == maiorNota).Select(m => m.Nome);

        // Exibindo as matérias com a melhor nota
        Console.WriteLine($"Melhor nota ({maiorNota}): {string.Join(", ", melhoresMaterias)}");
    }
}