using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SheeperTest.Constructor.Classes
{
    public class Color
    {
        private float red;
        private float green;
        private float blue;
        private float alpha;

        public float R {  get => red; set => red = value; }
        public float G {  get => green; set => green = value; }
        public float B {  get => blue; set => blue = value; }
        public float A { get => alpha; set => alpha = value; }


        public Color(float r = 0f, float g = 0f, float b = 0f, float a = 0f) 
        { 
            R = r;
            G = g;
            B = b;
            A = a;
        }
    }
}
