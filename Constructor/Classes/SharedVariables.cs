using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sheeper.Script.Busses
{
    public static class SharedVariables
    {
        //dedicated to a run variables (game have one save slot)

        private static int day = 0;
        private static string seed = "";

        private static int worthIncreace = 0;
        private static int worthDecreace = 0;
         
        private static int sheepSumm = 0;

        private static int deadSumm = 0;
        private static int daysSuspected = 0;

        private static float liveTimeIncreace = 1;
        private static float priceIncreace = 1;

        //-->
        private static int maxSheepAmount = 10;


        public static int Day
        {
            get { return day; }
            set { if (value < 0) { value = 0; }; day = value; }
        }
        public static string Seed
        {
            get { return seed; }
            set { seed = value; }
        }


        public static int WorthIncreace
        {
            get { return worthIncreace; }
            set { worthIncreace = value; }
        }
        public static int WorthDecreace
        {
            get { return worthDecreace; }
            set { worthDecreace = value; }
        }

        public static int SheepSumm
        {
            get { return sheepSumm; }
            set { if (value < 0) { value = 0; }; sheepSumm = value; }
        }


        public static int DeadSumm
        {
            get { return deadSumm; }
            set { if (value < 0) { value = 0; }; deadSumm = value; }
        }
        public static int DaysSuspected
        {
            get { return daysSuspected; }
            set { if (value < 0) { value = 0; }; daysSuspected = value; }
        }


        public static float LiveTimeIncreace
        {
            get { return liveTimeIncreace; }
            set { if (value < 0) { value = 0f; }; liveTimeIncreace = value; }
        }

        public static float PriceIncreace
        { 
            get { return  priceIncreace; }
            set { if (value < 0) { value = 0f; }; priceIncreace = value; }
        }

        public static int MaxSheepAmount
        {
            get { return maxSheepAmount; }
            set { if (value > 0) { maxSheepAmount = value; } }
        }
    }
}
