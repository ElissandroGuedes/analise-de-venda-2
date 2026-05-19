
using AnaliseDeVendas;
using System.Globalization;

Dictionary<string, double> lista = new Dictionary<string, double>();
string[] lines;
Console.Write("Entre com o caminho do arquivo: ");
string path = "base-de-dados.csv";
Console.WriteLine();

try
{
    using (StreamReader rs = new StreamReader(path))
    {
        while (!rs.EndOfStream)
        {
            lines = rs.ReadLine().Split(",");
            
            String seller = lines[2];

            if (lista.ContainsKey(seller))
            {
                lista[seller] += Double.Parse(lines[4], CultureInfo.InvariantCulture);
            }
            else
            {
                lista[seller] = Double.Parse(lines[4], CultureInfo.InvariantCulture);
            }


        }

    }

   
    foreach (var item in lista)
    {
        Console.WriteLine($"{item.Key} - {item.Value.ToString("F2", CultureInfo.InvariantCulture)}");
 
    }

    Console.WriteLine();

}
catch(IOException e)
{
    Console.WriteLine($"Erro : {path} (O sistema não pode encontrar o arquivo especificado)");
}
