using SheeperTest.Constructor.Classes;
using Sheeper.Script.Busses;
using Sheeper.Script.Classes;
using Sheeper.Script.Classes.Sets;
using Sheeper.Script.Constructor.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sheeper.Script.Constructor.Builders
{
    public class StaticSheepBuilder : ISheepBuilder
    {
        private int nId = 0;
        private int nMarketId = 0;

        private int nOrgLiveDuration = 0;
        private int nLiveDuration = 0;
        private SheepEnum nWoolType = 0;

        private Color nWoolColor = new Color(0,0,0);
        private Color nShadowColor = new Color(0, 0, 0);

        public Sheep Build()
        {
            return new Sheep(nId,nMarketId,nOrgLiveDuration,(int)(nLiveDuration * SharedVariables.LiveTimeIncreace),nWoolType,nWoolColor,nShadowColor);
        }

        public void Clear()
        {
            nId = 0;
            nMarketId = 0;
            nOrgLiveDuration = 0;
            nLiveDuration = 0;
            nWoolType = 0;
            nWoolColor = new Color(0, 0, 0);
            nShadowColor = new Color(0, 0, 0);
        }


        public void SetColor(Color gColor)
        {
            nWoolColor = gColor;
        }

        public void SetId(int gId)
        {
            nId = gId;
        }

        public void SetLiveDuration(int gLiveDuration)
        {
            nLiveDuration = gLiveDuration;
        }

        public void SetMarketId(int gMarketId)
        {
            nMarketId = gMarketId;
        }

        public void SetOrgLiveDuration(int gOrgLiveDuration)
        {
            nOrgLiveDuration= gOrgLiveDuration;
        }

        public void SetShadowColor(Color gColor)
        {
            nShadowColor= gColor;
        }

        public void SetWoolType(SheepEnum gWoolType)
        {
            nWoolType = gWoolType;
        }
    }
}
