class Musicas
{
    public Musicas(Banda artista, string titulo)
    {
        Artista = artista;
        Titulo = titulo;
    }


    public string Titulo { get; }
    public Banda Artista { get; }
    public int Duracao { get; set; }
    public string Genero { get; set; }
    public bool Disponivel { get; set; }
    public string DescricaoResumida => $"A música '{Titulo}' pertence ao artista {Artista}";
    public void ExibirDetalhes()
    {
        Console.WriteLine($"Título: {Titulo}");
        Console.WriteLine($"Artista: {Artista.NomeBanda}");
        Console.WriteLine($"Duração: {Duracao} segundos");
        Console.WriteLine($"Gênero: {Genero}");
        if (Disponivel)
        {
            Console.WriteLine("A música está disponível para reprodução.");
        }
        else
        {
            Console.WriteLine("A música não está disponível para reprodução.");
        }
    }
}