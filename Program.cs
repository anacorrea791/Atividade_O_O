// See https://aka.ms/new-console-template for more information
using Atividade_O_O;

public class Program
{
    private static void Main()
    {
        var livro1 = new Livro
        {
            Título = "É assim que acaba",
            Autor = "Colleen Hoover",
            Editora = "Editora 1",
            AnoDeLancamento = 1899
        };
        Console.WriteLine($"{livro1.Título} | {livro1.Autor} | {livro1.Editora} | {livro1.AnoDeLancamento}");

        var livro2 = new Livro
        {
            Título = "Como eu era antes de você",
            Autor = "Jojo Moyes",
            Editora = "Editora 2",
            AnoDeLancamento = 1899
        };

        Console.WriteLine($"{livro2.Título} | {livro2.Autor} | {livro2.Editora} | {livro2.AnoDeLancamento}");

        var livro3 = new Livro
        {
            Título = "Fogo e Sangue",
            Autor = "George Martin",
            Editora = "Editora 3",
            AnoDeLancamento = 2009
        };

        Console.WriteLine($"{livro3.Título} | {livro3.Autor} | {livro3.Editora} | {livro3.AnoDeLancamento}");

        Console.WriteLine("--------------------------------------------------");

        var Aluno1 = new Aluno
        {
            RM = 12345,
            Nome = "João Silva",
            Nascimento = new DateTime(2000, 5, 15),
            Email = "joao.silva@email.com"
        };

        Console.WriteLine($"{Aluno1.RM} | {Aluno1.Nome} | {Aluno1.Nascimento: dd/MM/yyyy} | {Aluno1.Email}");

        var Aluno2 = new Aluno
        {
            RM = 12789,
            Nome = "Nome Aluno 2",
            Nascimento = new DateTime(1998, 8, 22),
            Email = "Email Aluno 2"
        };

        Console.WriteLine($"{Aluno2.RM} | {Aluno2.Nome} | {Aluno2.Nascimento: dd/MM/yyyy} | {Aluno2.Email}");

        var Aluno3 = new Aluno
        {
            RM = 12567,
            Nome = "Nome Aluno 3",
            Nascimento = new DateTime(2009, 5, 2),
            Email = "Email Aluno 3"
        };

        Console.WriteLine($"{Aluno3.RM} | {Aluno3.Nome} | {Aluno3.Nascimento: dd/MM/yyyy} | {Aluno3.Email}");

        Console.WriteLine("\n--------------------------------------------------");

        var Produto1 = new Produto
        {
            Codigo = 1,
            Nome = "Caneta",
            Preco = 2.20m,
            Estoque = 100,
        };

        Console.WriteLine($"\nCodigo: {Produto1.Codigo}");
        Console.WriteLine($"Nome: {Produto1.Nome}");
        Console.WriteLine($"Preco: {Produto1.Preco}");
        Console.WriteLine($"Estoque: {Produto1.Estoque}");
        Console.WriteLine($"Total em estoque: R${Produto1.ValorTotalEstoque():0.00}");


        var Produto2 = new Produto
        {
            Codigo = 2,
            Nome = "Papel",
            Preco = 10.50m,
            Estoque = 50,
        };

        Console.WriteLine($"\nCodigo: {Produto2.Codigo}");
        Console.WriteLine($"Nome: {Produto2.Nome}");
        Console.WriteLine($"Preco: {Produto2.Preco}");
        Console.WriteLine($"Estoque: {Produto2.Estoque}");
        Console.WriteLine($"Total em estoque: R${Produto2.ValorTotalEstoque():0.00}");


        var Produto3 = new Produto
        {
            Codigo = 3,
            Nome = "Tesoura",
            Preco = 9.99m,
            Estoque = 25,
        };

        Console.WriteLine($"\nCodigo: {Produto3.Codigo}");
        Console.WriteLine($"Nome: {Produto3.Nome}");
        Console.WriteLine($"Preco: {Produto3.Preco}");
        Console.WriteLine($"Estoque: {Produto3.Estoque}");
        Console.WriteLine($"Total em estoque: R${Produto3.ValorTotalEstoque():0.00}");

        Console.WriteLine("\n--------------------------------------------------");

        var carro1 = new Carro
        {
            Marca = "Toyota",
            Modelo = "Corolla",
            Velocidade = 120,
        };

        Console.WriteLine($"\nMarca: {carro1.Marca}");
        Console.WriteLine($"Modelo: {carro1.Modelo}");
        Console.WriteLine($"Velocidade: {carro1.Velocidade}");
        Console.WriteLine($"Velocidade Atual : {carro1.Acelerar(10)}km/h");
        Console.WriteLine($"Velocidade Atual : {carro1.Acelerar(20)}km/h");
        Console.WriteLine($"Velocidade Atual : {carro1.Desacelerar(15)}km/h");

        Console.WriteLine("\n--------------------------------------------------");

        var f1 = new Funcionario("Ana", 25, "Analista");
        var f2 = new Funcionario("Bruno", 30, "Desenvolvedor");
        var f3 = new Funcionario("Carla", 40, "Gerente");

        f1.Exibir();
        f2.Exibir();
        f3.Exibir();

        //Envelhecer cada um
        f1.Envelhecer(2);
        f2.Envelhecer(5);
        f3.Envelhecer(1);

        Console.WriteLine("\n--------------------------------------------------");

        var gato = new Gato();
        var porco = new Porco();
        var capivara = new Capivara();

        gato.Exibir();
        gato.EmitirSom();

        porco.Exibir();
        porco.EmitirSom();

        capivara.Exibir();
        capivara.EmitirSom();

        Console.WriteLine("\n--------------------------------------------------");
        var Banco1 = new ContaGenerica
        {
            Banco = "Santander",
            Agencia = 1234,
            Conta = 56789 - 0,
            Saldo = 1000.00m
        };

        Console.WriteLine($"Banco: {Banco1.Banco}");
        Console.WriteLine($"Agencia: {Banco1.Agencia}");
        Console.WriteLine($"Conta: {Banco1.Conta}");
        Console.WriteLine($"Saldo: R${Banco1.Saldo:0.00}");

        var Banco2 = new ContaGenerica
        {
            Banco = "Itaú",
            Agencia = 5678,
            Conta = 56789 - 0,
            Saldo = 1000.00m
        };

        Console.WriteLine($"Banco: {Banco2.Banco}");
        Console.WriteLine($"Agencia: {Banco2.Agencia}");
        Console.WriteLine($"Conta: {Banco2.Conta}");
        Console.WriteLine($"Saldo: R${Banco2.Saldo:0.00}");

        var Banco3 = new ContaGenerica
        {
            Banco = "Banco do Brasil",
            Agencia = 1234,
            Conta = 56789 - 0,
            Saldo = 1000.00m
        };

        Console.WriteLine($"Banco: {Banco3.Banco}");
        Console.WriteLine($"Agencia: {Banco3.Agencia}");
        Console.WriteLine($"Conta: {Banco3.Conta}");
        Console.WriteLine($"Saldo: R${Banco3.Saldo:0.00}");
        Console.WriteLine("\n--------------------------------------------------");
        // Efetuar um depósito em cada conta
        Banco1.Depositar(500.00m);
        Console.WriteLine($"Saldo após depositar: R${Banco1.Saldo:0.00}");

        Banco2.Depositar(300.00m);
        Console.WriteLine($"Saldo após depositar: R${Banco2.Saldo:0.00}");

        Banco3.Depositar(200.00m);
        Console.WriteLine($"Saldo após depositar: R${Banco3.Saldo:0.00}");

        Console.WriteLine("\n--------------------------------------------------");
        // Efetuar um saque em cada conta
        Banco1.Sacar(200.00m);
        Console.WriteLine($"Saldo após saque: R${Banco3.Saldo:0.00}");

        Banco2.Sacar(100.00m);
        Console.WriteLine($"Saldo após saque: R${Banco2.Saldo:0.00}");

        Banco3.Sacar(50.00m);
        Console.WriteLine($"Saldo após saque: R${Banco3.Saldo:0.00}");

        Console.WriteLine("\n--------------------------------------------------");
        var B1 = new ContaCorrente("Saldo:", 1000);
        var B2 = new ContaCorrente("Saldo:", 1500);
        var B3 = new ContaCorrente("Saldo:", 2000);

        B1.ExibirSaldo();
        B2.ExibirSaldo();
        B3.ExibirSaldo();

    }
}