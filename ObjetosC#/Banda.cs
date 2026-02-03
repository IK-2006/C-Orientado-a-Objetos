class Banda
{
    private List<Album> albums = new List<Album>();

    public Banda(string nome)
    {
        NomeBanda = nome;
    }
    public string  NomeBanda { get; }
    public string Genero { get; set; }
    public void AdicionarAlbum(Album album)
    {
        albums.Add(album);
    }

    public void ExibirDiscografia() {
        Console.WriteLine($"Albuns da Banda {NomeBanda}");
        foreach(var album in albums)
        {
            Console.WriteLine($" Album: {album.NomeAlbum}\n Duração do Album: {album.DuracaoTotal}");
        }
    }
}