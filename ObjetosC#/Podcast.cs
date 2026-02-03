class Podcast 
{
    private List<Episodio> episodios = new List<Episodio>();
    public Podcast(string nomePodcast, string host)
    {
        NomePodcast = nomePodcast;
        Host = host;
    }

    public string NomePodcast { get;  }
    public string Host { get;  }
    public int TotalEpisodios => episodios.Count;

    public void AdicionarEpisodio(Episodio episodio)
    {
        episodios.Add(episodio);
    }

    public void ExibirDetalhes()
    {
        Console.WriteLine($"Nome: {NomePodcast}\n Host: {Host}\n Total de episodios: {TotalEpisodios}\n");
    }
}