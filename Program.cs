using Crud;

Produto produto = new Produto();
int opcao;

do{
    Console.WriteLine("\nMenu de opções:");
    Console.WriteLine("1 - Adicionar produto");
    Console.WriteLine("2 - Listar produtos");
    Console.WriteLine("3 - Atualizar produto");
    Console.WriteLine("4 - Remover produto");
    Console.WriteLine("0 - Sair");
    Console.Write("Escolha uma opção: ");
    opcao = int.Parse(Console.ReadLine());

    switch (opcao)
    {
        case 1:
            Console.Write("Digite o nome do produto para adicionar: ");
            string novoProduto = Console.ReadLine();
            produto.AdcionarProduto(novoProduto);
            break;
        case 2:
            produto.Listarprodutos();
            break;
        case 3:
            Console.Write("Digite o índice do produto para atualizar: ");
            int indiceAtualizar = int.Parse(Console.ReadLine());
            Console.Write("Digite o novo nome do produto: ");
            string nomeAtualizado = Console.ReadLine();
            produto.AtualizarProduto(indiceAtualizar, nomeAtualizado);
            break;
        case 4:
            Console.Write("Digite o índice do produto para remover: ");
            int indiceRemover = int.Parse(Console.ReadLine());
            produto.RemoverProduto(indiceRemover);
            break;
        case 0:
            Console.WriteLine("Saindo do programa...");
            break;
        default:
            Console.WriteLine("Opção inválida. Tente novamente.");
            break;
    }
}while(opcao != 0);