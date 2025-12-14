
using AnaliseDeVendas;
using System.Globalization;

List<Sale> lista = new List<Sale>();
string[] lines;
//string path = @"C:\arquivoscsharp\in.csv" foi utilizado para executar o programa;
Console.Write("Entre com o caminho do arquivo: ");
string path = Console.ReadLine();
Console.WriteLine();

try
{
    using (StreamReader rs = new StreamReader(path))
    {
        while (!rs.EndOfStream)
        {
            lines = rs.ReadLine().Split(",");
            int moth = int.Parse(lines[0]);
            int year = int.Parse(lines[1]);
            String seller = lines[2];
            int items = int.Parse(lines[3]);
            Double total = Double.Parse(lines[4], CultureInfo.InvariantCulture);
            lista.Add(new Sale(moth, year, seller, items, total));

        }

    }

    var result = lista.Where(x => x.Year == 2016).OrderByDescending(x => x.AveragePrice()).Take(5).ToList();

    foreach (Sale item in result)
    {
        Console.WriteLine(item);
    }

    Console.WriteLine();

    var result1 = lista.Where(x => x.Seller == "Logan" && x.Moth == 1).Sum(x => x.Total);
    var result2 = lista.Where(x => x.Seller == "Logan" && x.Moth == 7).Sum(x => x.Total);
    var result3 = result1 + result2;

    Console.WriteLine($"Valor total vendido pelo vendedor Logan nos meses 1 e 7: {result3}");
}
catch(IOException e)
{
    Console.WriteLine($"Erro : {path} (O sistema não pode encontrar o arquivo especificado)");
}
