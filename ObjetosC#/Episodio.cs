class Episodio
{
    private List<Convidado> convidados = new List<Convidado>();

    public Episodio(double duracao, string titulo, string resumo, string convidado)
    {
        Duracao = duracao;
        Titulo = titulo;
        Resumo = resumo;
        Convidado = convidado;
    }

    public double Duracao { get; }
    public string Titulo { get;  }
    public string Resumo { get;  }
    public string Convidado { get;  }

    public void AdicionarConvidados(Convidado convidado)
    {
        convidados.Add(convidado);
    }

    public void ExibirDetalhes()
    {
        Console.WriteLine($"Título: {Titulo}\n Duração: {Duracao} minutos\n Resumo: {Resumo}\n Convidado: {Convidado}\n");
        Console.WriteLine("Convidados adicionais:");
        foreach (var convidado in convidados)
        {
            Console.WriteLine($"- {convidado.Nome}, {convidado.Profissao}");
        }
    }
}