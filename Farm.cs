using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Taller26Ejercicio2
{
    internal class Farm
    {
        private List<Plants> harvested;
        private List<Plants> plots;
        private int money;
        private int plotSize;

        public Farm()
        {
            plots = new List<Plants>();
        }

        public void PassTurn()
        {
            foreach (Plants plant in plots)
            {
                plant.PassTurn();
            }
        }

        public void Harvest()
        {
            List<Plants> toHarvest = new List<Plants>();

            foreach (Plants plant in plots)
            {
                if (plant.CanHarvest())
                {
                    toHarvest.Add(plant);
                }
            }
            foreach (Plants plant in toHarvest)
            {
                plots.Remove(plant);
            }
            foreach(Plants plant in toHarvest)
            {
                harvested.Add(plant);
            }

        }

    }
}
