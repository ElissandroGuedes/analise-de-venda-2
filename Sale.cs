using System.Globalization;

namespace AnaliseDeVendas
{
    class Sale
    {
        public int Moth { get; set; }
        public int Year { get; set; }
        public String Seller { get; set; }
        public int Items { get; set; }
        public Double Total { get; set; }

        public Sale() { }

        public Sale(int moth, int year, string seller, int items, double total)
        {
            Moth = moth;
            Year = year;
            Seller = seller;
            Items = items;
            Total = total;
        }

      

        public Double AveragePrice()
        {
            return Total / Items;
        }

        public override string ToString()
        {
            return $"{Moth}/{Year}, {Seller}, {Items}, {Total}, pm = {AveragePrice()}";
        }


    }
}
