using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Taller26Ejercicio2
{
    internal class Plants
    {
        private string namefruit;
        private int livesfruit;
        private int lotfruit;
        private int seedcost;
        private int valorfruit;

        private int age;

        public string Namefruit { get { return namefruit;} }
        public int Lotfruit { get { return lotfruit;} } 
        public int Seedcost { get { return seedcost;} }
        public int Valorfruit { get { return valorfruit;} }


        public Plants(string namefruit, int livesfruit,int lotfruit, int seedcost, int valorfruit)
        {
            this.namefruit = namefruit;
            this.livesfruit = livesfruit;
            this.lotfruit = lotfruit;
            this.seedcost = seedcost;
            this.valorfruit = valorfruit;
        }

        public void PassTurn()
        {
            age++;
        }

        public bool CanHarvest()
        {
            return age >= livesfruit;
        }




    }
}
