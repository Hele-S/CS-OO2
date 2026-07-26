using ScreenSound.Menus;
using ScreenSound.Modelos;
Banda banda1 = new Banda("banda1");

Dictionary<string, Banda> bandasRegistradas = new();
banda1.AdicionarNota(new Avaliacao(10));
banda1.AdicionarNota(new Avaliacao(5));
banda1.AdicionarNota(new Avaliacao(6));
banda1.AdicionarAlbum(new Album("Alb1"));
banda1.AdicionarAlbum(new Album("Alb2"));
banda1.AdicionarAlbum(new Album("Alb3"));
bandasRegistradas.Add("banda1", banda1);

void ExibirLogo()
{
    Console.WriteLine(@"

░██████╗░█████╗░██████╗░███████╗███████╗███╗░░██╗  ░██████╗░█████╗░██╗░░░██╗███╗░░██╗██████╗░
██╔════╝██╔══██╗██╔══██╗██╔════╝██╔════╝████╗░██║  ██╔════╝██╔══██╗██║░░░██║████╗░██║██╔══██╗
╚█████╗░██║░░╚═╝██████╔╝█████╗░░█████╗░░██╔██╗██║  ╚█████╗░██║░░██║██║░░░██║██╔██╗██║██║░░██║
░╚═══██╗██║░░██╗██╔══██╗██╔══╝░░██╔══╝░░██║╚████║  ░╚═══██╗██║░░██║██║░░░██║██║╚████║██║░░██║
██████╔╝╚█████╔╝██║░░██║███████╗███████╗██║░╚███║  ██████╔╝╚█████╔╝╚██████╔╝██║░╚███║██████╔╝
╚═════╝░░╚════╝░╚═╝░░╚═╝╚══════╝╚══════╝╚═╝░░╚══╝  ╚═════╝░░╚════╝░░╚═════╝░╚═╝░░╚══╝╚═════╝░
");
    Console.WriteLine("Boas vindas ao Screen Sound 2.0!");
}

void ExibirOpcoesDoMenu()
{
    ExibirLogo();
    Console.WriteLine("\nDigite 1 para registrar uma banda");
    Console.WriteLine("Digite 2 para registrar o álbum de uma banda");
    Console.WriteLine("Digite 3 para mostrar todas as bandas");
    Console.WriteLine("Digite 4 para avaliar uma banda");
    Console.WriteLine("Digite 5 para exibir os detalhes de uma banda");
    Console.WriteLine("Digite 6 para avaliar um album");
    Console.WriteLine("Digite -1 para sair");

    Console.Write("\nDigite a sua opção: ");
    Dictionary<int, Menu> Exibicao = new();
    Exibicao.Add(1, new MenuRegistrarBanda());
    Exibicao.Add(2, new MenuRegistrarAlbum());
    Exibicao.Add(3, new MenuMostrarBandasRegistradas());
    Exibicao.Add(4, new MenuAvaliarBanda());
    Exibicao.Add(5, new MenuExibirDetalhes());
    Exibicao.Add(6, new MenuAvaliarAlbum());
    Exibicao.Add(-1, new MenuSair());

    string opcaoEscolhida = Console.ReadLine()!;
    int opcaoEscolhidaNumerica = int.Parse(opcaoEscolhida);

    if (Exibicao.ContainsKey(opcaoEscolhidaNumerica))
    {
        Exibicao[opcaoEscolhidaNumerica].Executar(bandasRegistradas);
        if (opcaoEscolhidaNumerica != -1) ExibirOpcoesDoMenu();
    }
    else { Console.WriteLine("Opção inválida"); }
}

ExibirOpcoesDoMenu();