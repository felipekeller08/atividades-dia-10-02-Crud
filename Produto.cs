using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Crud
{
    public class Produto
    {
        public List<string> Produtos = new List<string>();
        
        //create 
        public void AdcionarProduto(string produto)
        {
            Produtos.Add(produto);
            Console.WriteLine($"Produto {produto} adicionado com sucesso!");
        }

        //read
        public void Listarprodutos()
        {
            if (Produtos.Count == 0)
            {
                Console.WriteLine("Nenhum produto cadastrado.");
                return;
            }

                Console.WriteLine("\nProdutos cadastrados:");
                for (int i = 0; i < Produtos.Count; i++)
                {
                    Console.WriteLine($"{i} - {Produtos[i]}");
                } 
            }

        //update
        public void AtualizarProduto(int indice, string novoProduto)
        {
            if (indice < 0 || indice >= Produtos.Count)
            {
                Console.WriteLine("Índice inválido. Nenhum produto atualizado.");
                return;
            }
            Produtos[indice] = novoProduto;
            Console.WriteLine($"Produto no índice {indice} atualizado para {novoProduto}.");
        }

        //delete
        public void RemoverProduto(int indice)
        {
            if (indice < 0 || indice >= Produtos.Count)
            {
                Console.WriteLine("Índice inválido. Nenhum produto removido.");
                return;
            }
            Produtos.RemoveAt(indice);
            Console.WriteLine($"Produto no índice {indice} removido com sucesso.");
        }
    }
}
