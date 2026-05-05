using System;

namespace SistemaAluguerAutomoveis
{
    public class Veiculo
    {
        private string matricula;
        private string marca;
        private string modelo;
        private int anoFabricacao;
        private double quilometragem;

        public Veiculo()
        {
            matricula = "";
            marca = "";
            modelo = "";
            anoFabricacao = 0;
            quilometragem = 0;
        }

        public Veiculo(string matricula, string marca, string modelo, int anoFabricacao, double quilometragem)
        {
            this.matricula = matricula;
            this.marca = marca;
            this.modelo = modelo;
            this.anoFabricacao = anoFabricacao;
            this.quilometragem = quilometragem;
        }

        public string Matricula { get { return matricula; } set { matricula = value; } }
        public string Marca { get { return marca; } set { marca = value; } }
        public string Modelo { get { return modelo; } set { modelo = value; } }
        public int AnoFabricacao { get { return anoFabricacao; } set { anoFabricacao = value; } }
        public double Quilometragem { get { return quilometragem; } set { quilometragem = value; } }

        public void ActualizarQuilometragem(double kmPercorridos)
        {
            if (kmPercorridos > 0)
                quilometragem += kmPercorridos;
        }

        public void ApresentarDados()
        {
            Console.WriteLine("------ VEÍCULO ------");
            Console.WriteLine($"Matrícula: {matricula}");
            Console.WriteLine($"Marca: {marca}");
            Console.WriteLine($"Modelo: {modelo}");
            Console.WriteLine($"Ano: {anoFabricacao}");
            Console.WriteLine($"Quilometragem: {quilometragem} km");
            Console.WriteLine("---------------------\n");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Veiculo v1 = new Veiculo("LD-123-AA", "Toyota", "Corolla", 2020, 15000);
            Veiculo v2 = new Veiculo("LD-456-BB", "Hyundai", "i10", 2019, 22000);
            Veiculo v3 = new Veiculo("LD-789-CC", "Kia", "Sportage", 2021, 10000);

            v1.ApresentarDados();
            v2.ApresentarDados();
            v3.ApresentarDados();

            v1.ActualizarQuilometragem(500);
            v2.ActualizarQuilometragem(300);
            v3.ActualizarQuilometragem(700);

            Console.WriteLine("Após actualização:\n");

            v1.ApresentarDados();
            v2.ApresentarDados();
            v3.ApresentarDados();

            Console.ReadLine();
        }
    }
}
