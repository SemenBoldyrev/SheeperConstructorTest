using SheeperTest.Constructor.Classes;
using Sheeper.Script.Classes.Interfaces;
using Sheeper.Script.Classes.Sets;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sheeper.Script.Classes
{
    public class Sheep: ITimeReactor
    {
        private int id;
        private int marketId;

        private string name;

        private int orgLiveDuration;
        private int liveDuration;
        private SheepEnum woolType;

        private Color woolColor;
        private Color shadowColor;


        public int Id { get { return id; } set { id = value; } }
        public int MarketId { get { return marketId; } set { marketId = value; } }
        public string Name { get { return name; } set { name = value; } }

        public int LiveDuration => liveDuration;
        public int OrgLiveDuration => orgLiveDuration;
        public SheepEnum WoolType => woolType;

        public Color WoolColor => woolColor;
        public Color ShadowColor => shadowColor;

        public Sheep(int gId, int gMarketId, int gOrgLiveDuration, int gLiveDureation, SheepEnum gWoolType, Color gWoolColor, Color gShadowColor)
        {
            id = gId;
            marketId = gMarketId;
            orgLiveDuration = gOrgLiveDuration;
            liveDuration = gLiveDureation;
            woolType = gWoolType;
            woolColor = gWoolColor;
            shadowColor = gShadowColor;

            name = $"Sheep - {Id}{marketId}{orgLiveDuration}{woolColor.R}{woolColor.G}{woolColor.B}{woolColor.A}{(int)woolType}";
        }

        public void RegenerateName()
        {
            name = $"Sheep - {Id}{marketId}{orgLiveDuration}{woolColor.R}{woolColor.G}{woolColor.B}{woolColor.A}{(int)woolType}";
        }

        public bool IsAlive() { return LiveDuration>0; }

        public string GetGenetics()
        {
            string dnk = string.Empty;
            dnk += ((orgLiveDuration / 2) < liveDuration) ? 'B' : 'b';
            List<float> clst = new List<float>() {woolColor.R, woolColor.G, woolColor.B };

            string repr;
            switch (woolType)
            {
                case SheepEnum.Fluffy:
                    repr = "A";
                    break;
                case SheepEnum.Boiled:
                    repr = "O";
                    break;
                case SheepEnum.Resistor:
                    repr = "E";
                    break;
                default:
                    repr = "?";
                    break;
            }

            foreach (float f in clst)
            {
                if (f >= 0.5) { dnk += repr.ToUpper(); }
                else { dnk += repr.ToLower(); }
            }

            return dnk;
        }

        public void TimeReaction(object sender, int tm)
        {
            liveDuration --;
        }
    }
}
