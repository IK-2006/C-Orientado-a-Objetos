Banda Piercetheveil = new Banda("Pierce the veil");
Piercetheveil.Genero = "Post-hardcore";

Album Colidewiththesky = new Album("Colide with the sky");

Colidewiththesky.Artista = "Pierce the veil";

Musicas musica1 = new Musicas(Piercetheveil, "Bulls in the Bronx")
{
    Duracao = 210,
    Disponivel = true
};


Musicas musica2 = new Musicas(Piercetheveil, "Hell above")
{
    Duracao = 200,
    Disponivel = false
};

musica1.ExibirDetalhes();
musica2.ExibirDetalhes();
Colidewiththesky.AdicionarMusica(musica1);
Colidewiththesky.AdicionarMusica(musica2);

Piercetheveil.AdicionarAlbum(Colidewiththesky);
Piercetheveil.ExibirDiscografia();


Episodio episodio1 = new Episodio(60.5, "Introdução ao C#", "Neste episódio, discutimos os conceitos básicos do C#.", "João Silva");
Convidado convidado1 = new Convidado("João Silva", "Desenvolvedor de Software");
episodio1.AdicionarConvidados(convidado1);

Podcast meuPodcast = new Podcast("Tech Talks", "Inácio Kunz");
meuPodcast.AdicionarEpisodio(episodio1);
meuPodcast.ExibirDetalhes();
episodio1.ExibirDetalhes();
