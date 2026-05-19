using SheeperTest.Constructor.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Numerics;

namespace Sheeper.Script.Classes.Sets
{
    public static class MoveDirections
    {
        private static List<float> directionsSym = new List<float>() { -1f, 0f, 1f};

        public static Vector2 GetRNDDirVector()
        {
            return new Vector2(GetRndFloat(directionsSym),GetRndFloat(directionsSym));
        }

        private static float GetRndFloat(List<float> lst)
        {
            Random rnd = new Random();
            return lst[rnd.Next(0, lst.Count)];
        }
    }
}
