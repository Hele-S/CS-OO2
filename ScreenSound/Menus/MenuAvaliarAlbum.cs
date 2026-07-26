using ScreenSound.Modelos;

namespace ScreenSound.Menus;

internal class MenuAvaliarAlbum : Menu
{
    public override void Executar(Dictionary<string, Banda> bandasRegistradas)
    {
        base.Executar(bandasRegistradas);
        ExibirTituloDaOpcao("Avaliar Album");
        Console.Write("Digite o nome da banda do album que deseja avaliar: ");
        string nomeDaBanda = Console.ReadLine()!;
        if (bandasRegistradas.ContainsKey(nomeDaBanda))
        {
            Banda banda = bandasRegistradas[nomeDaBanda];
            if (banda.Albuns.Count > 0)
            {
                List<Album> albuns = banda.Albuns;
                Console.Write($"Albuns dessa banda:\n{string.Join("\n", albuns.Select(e => (e.Nome)))}\n -----------\nQual Album você quer avaliar? ");
                string NomeAlbum = Console.ReadLine()!;
                if (albuns.Select(e => e.Nome).Contains(NomeAlbum))
                {
                    Console.WriteLine("Insira a nota do album");
                    Avaliacao nota = Avaliacao.Parse(Console.ReadLine()!);
                    albuns.Find(e => e.Nome.Equals(NomeAlbum))!.AdicionarNota(nota);
                    Console.WriteLine($"\nA nota {nota.Nota} foi registrada com sucesso para o album {NomeAlbum}");
                    Thread.Sleep(2000);
                    Console.Clear();
                }
                else
                {
                    Console.WriteLine($"\nO Album {NomeAlbum} não foi encontrado!");
                    Console.WriteLine("Digite uma tecla para voltar ao menu principal");
                    Console.ReadKey();
                    Console.Clear();
                }
            }
            else
            {
                Console.WriteLine("Essa banda ainda não possuí albuns!");
                Thread.Sleep(2000);
                Console.Clear(); 
            }
        }
        else
        {
            Console.WriteLine($"\nA banda {nomeDaBanda} não foi encontrada!");
            Console.WriteLine("Digite uma tecla para voltar ao menu principal");
            Console.ReadKey();
            Console.Clear();
        }
    }
}
