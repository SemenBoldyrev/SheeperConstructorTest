using SheeperTest.Constructor.Classes;
using Sheeper.Script.Classes;
using Sheeper.Script.Classes.Sets;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sheeper.Script.Constructor.Interfaces
{
    public interface ISheepBuilder
    {
        public Sheep Build();
        public void Clear();

        public void SetId(int gId);
        public void SetMarketId(int gMarketId);
        public void SetWoolType(SheepEnum gWoolType);
        public void SetColor(Color gColor);
        public void SetShadowColor(Color gColor);
        public void SetLiveDuration(int gLiveDuration);
        public void SetOrgLiveDuration(int gOrgLiveDuration);


    }
}
