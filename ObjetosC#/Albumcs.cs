
class Album
{
    private List<Musicas> musicas = new List<Musicas>();

    public Album(string nomeAlbum)
    {
        NomeAlbum = nomeAlbum;
    }
    public string NomeAlbum { get; }
    public string Artista { get; set; }
    public int DuracaoTotal => musicas.Sum(m => m.Duracao);

    public void AdicionarMusica(Musicas musica)
    {
        musicas.Add(musica);
    }

    public void ExibirMusicas()
    {
        Console.WriteLine($"{NomeAlbum}\n");
        foreach (var Musicas in musicas)
        {
            Console.WriteLine($" Nome: {Musicas.Titulo}");
        }
        Console.WriteLine($"Este album tem a duração total de {DuracaoTotal} segundos");
    }   
}