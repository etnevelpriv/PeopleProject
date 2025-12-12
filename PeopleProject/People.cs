using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PeopleProject
{
    internal class People
    {
        public List<int> eletkorok { get; set; } = new List<int>();
        public void UjSzemely(int eletkor)
        {
            eletkorok.Add(eletkor);
        }
        public double AtlagEletkor(int minEletkor, int maxEletkor)
        {
            if (minEletkor < 0 || maxEletkor < 0 || minEletkor > maxEletkor)
            {
                throw new ArgumentException("Hibás határértékek vannak megadva.");
            }
            List<int> szurtElerkorok = new List<int>();
            foreach (int eletkor in eletkorok)
            {
                if (eletkor >= minEletkor && eletkor <= maxEletkor)
                {
                    szurtElerkorok.Add(eletkor);
                }
            }
            if (szurtElerkorok.Count == 0)
            {
                throw new InvalidOperationException("Nem található a korcsoportba tartozó személy.");
            }
            return szurtElerkorok.Average();
        }
    }
}
