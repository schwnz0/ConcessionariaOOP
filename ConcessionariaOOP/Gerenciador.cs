using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConcessionariaOOP
{
    public class Carros
    {
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public int Ano { get; set; }
        public double Preco { get; set; }
        public int Quilometragem { get; set; }

    }
    public class GerenciaCarros
    {
        private Carros[] lista = new Carros[100];
        public string Marca { get; private set; }
        public string Modelo { get; private set; }
        public int Ano { get; private set; }
        public double Preco { get; private set; }
        public int Quilometragem { get; private set; }

        public GerenciaCarros(string marca, string modelo, int ano, double preco, int quilometragem)
        {
            Marca = marca;
            Modelo = modelo;
            Ano = ano;
            Preco = preco;
            Quilometragem = quilometragem;
        }

        public GerenciaCarros() { }

        public void FichaTecnica()
        {
            Console.Clear();
            Console.WriteLine("\n Ficha Técnica do modelo:");
            Console.WriteLine($"\nMarca: {Marca}");
            Console.WriteLine($"Modelo: {Modelo}");
            Console.WriteLine($"Ano: {Ano}");
            Console.WriteLine($"Preço: R${Preco}");
            Console.WriteLine($"Quilometragem: {Quilometragem} km");
        }
        public void ListarCarros()
        {
            Console.Clear();
            Console.WriteLine("\nCARROS DISPONÍVEIS:");
            for (int i = 0; i < lista.Length; i++)
            {
                if (lista[i] != null)
                {
                    Console.WriteLine($"{i + 1}. {lista[i].Marca} {lista[i].Modelo} - Ano: {lista[i].Ano}, Preço: R${lista[i].Preco}, Quilometragem: {lista[i].Quilometragem} km");
                }
            }
        }

        public void CarrosNovos()
        {
            Console.Clear();
            Console.WriteLine("\n--- Carros Novos ---");
            bool temCarroNovo = false;
            int totalNovos = 0;

            foreach (var carro in lista)
            {
                if (carro != null && carro.Quilometragem < 100)
                {
                    Console.WriteLine($"Veículo: {carro.Modelo} | Quilometragem: {carro.Quilometragem}");
                    temCarroNovo = true;
                    totalNovos++;
                }
            }
            if (temCarroNovo)
            {
                Console.WriteLine($"\nTotal de carros novos: {totalNovos}");
            }
            else
            {
                Console.Clear();
                Console.WriteLine("Nenhum carro novo no estoque.");
            }
        }

        public void CarrosUsados()
        {
            Console.Clear();
            Console.WriteLine("\n--- Carros Usados ---");
            bool temCarroUsado = false;
            int totalUsados = 0;
            foreach (var carro in lista)
            {
                if (carro != null && carro.Quilometragem > 100)
                {
                    Console.WriteLine($"Veículo: {carro.Modelo} | Quilometragem: {carro.Quilometragem}");
                    temCarroUsado = true;
                    totalUsados++;
                }
            }
            if (temCarroUsado)
            {
                Console.WriteLine($"\nTotal de carros usados: {totalUsados}");
            }
            else
            {
                Console.Clear();
                Console.WriteLine("Nenhum carro usado no estoque.");
            }
        }

        public void Cadastrar()
        {
            int index = BuscarIndiceLivre();
            if (index == -1)
            {
                Console.WriteLine("Erro: Limite do estoque atingido!");
                return;
            }

            Carros c = new();
            Console.Write("Marca: "); c.Marca = Console.ReadLine();
            Console.Write("Digite o modelo: ");
            c.Modelo = Console.ReadLine();
            Console.Write("Digite o ano: ");
            c.Ano = int.Parse(Console.ReadLine());
            Console.Write("Digite a quilometragem: ");
            c.Quilometragem = int.Parse(Console.ReadLine());
            Console.Write("Digite o preço: ");
            c.Preco = double.Parse(Console.ReadLine());

            lista[index] = c;
            Console.Clear();
            Console.WriteLine("\n Carro cadastrado com sucesso!");
        }

        public void Buscar()
        {
            Console.Clear();
            Console.Write("Digite o modelo do carro que deseja buscar: ");
            string modeloBusca = Console.ReadLine();
            bool encontrado = false;
            for (int i = 0; i < lista.Length; i++)
            {
                if (lista[i] != null && lista[i].Modelo.Equals(modeloBusca, StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine($"\nCarro encontrado: {lista[i].Marca} {lista[i].Modelo} - Ano: {lista[i].Ano}, Preço: R${lista[i].Preco}, Quilometragem: {lista[i].Quilometragem} km");
                    encontrado = true;
                    break;
                }
            }
            if (!encontrado)
            {
                Console.Clear();
                Console.WriteLine("Carro não encontrado no estoque.");
            }
        }
        public void VeiculoVendido()
        {
            Console.Clear();
            Console.Write("Digite o modelo do carro vendido: ");
            string modeloVendido = Console.ReadLine();
            bool encontrado = false;
            for (int i = 0; i < lista.Length; i++)
            {
                if (lista[i] != null && lista[i].Modelo.Equals(modeloVendido, StringComparison.OrdinalIgnoreCase))
                {
                    lista[i] = null;
                    Console.WriteLine($"\nCarro vendido: {modeloVendido}");
                    encontrado = true;
                    break;
                }
            }
            if (!encontrado)
            {
                Console.Clear();
                Console.WriteLine("Carro não encontrado no estoque.");
            }
        }
        private int BuscarIndiceLivre()
        {
            for (int i = 0; i < lista.Length; i++)
                if (lista[i] == null) return i;
            return -1;
        }
    }

}
