using ConcessionariaOOP;
GerenciaCarros gerenciador = new();


while (true)
{
    Console.WriteLine("\n##### JUNINHO MOTORS ####\n");
    Console.WriteLine("\n --- OPÇÕES ---");
    Console.WriteLine("\n1 - Cadastrar carro");
    Console.WriteLine("2 - Listar carros no estoque");
    Console.WriteLine("3 - Buscar carro no estoque");
    Console.WriteLine("4 - Carros Usados");
    Console.WriteLine("5 - Carros Novos");
    Console.WriteLine("6 - Veículo Vendido");
    Console.WriteLine("\n Escolha uma opção:");


    Console.Write($">>> ");
    switch (Console.ReadLine())
    {
        case "1":
            Console.WriteLine("\n --- CADASTRAR CARRO ---");
            gerenciador.Cadastrar();
            break;
        case "2":
            Console.WriteLine("\n --- LISTAR CARROS NO ESTOQUE ---");
            gerenciador.ListarCarros();
            break;
        case "3":
            Console.WriteLine("\n --- BUSCAR CARRO NO ESTOQUE ---");
            gerenciador.Buscar();
            break;
        case "4":
            Console.WriteLine("\n --- CARROS USADOS ---");
            gerenciador.CarrosUsados();
            break;
        case "5":
            Console.WriteLine("\n --- CARROS NOVOS ---");
            gerenciador.CarrosNovos();
            break;
        case "6":
            Console.WriteLine("\n --- VEÍCULO VENDIDO ---");
            gerenciador.VeiculoVendido();
            break;
        default:
            Console.WriteLine("Opção inválida. Por favor, escolha uma opção válida.");
            break;
    }
}