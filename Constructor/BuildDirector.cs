using SheeperTest.Constructor.Classes;
using Sheeper.Script.Classes;
using Sheeper.Script.Classes.Sets;
using Sheeper.Script.Constructor.Builders;
using Sheeper.Script.Constructor.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sheeper.Script.Constructor
{
    public class BuildDirector
    {
        private ISheepBuilder commonBuilder = new StaticSheepBuilder();
        public ISheepBuilder CommonBuilder => commonBuilder;

        public Sheep BuildNewSheep(ISheepBuilder builder, int gMarketId, int gLiveDuration, SheepEnum gWoolType, Color gWoolColor, Color gShadowColor)
        {
            ///Has Id 0, need to be setted
            builder.Clear();

            builder.SetId(0);
            builder.SetMarketId(gMarketId);

            builder.SetLiveDuration(gLiveDuration);
            builder.SetOrgLiveDuration(gLiveDuration);
            builder.SetWoolType(gWoolType);

            builder.SetColor(gWoolColor);
            builder.SetShadowColor(gShadowColor);

            return builder.Build();
        }
        public Sheep BuildExistingSheep(ISheepBuilder builder, int gId, int gMarketId, int gOrgLiveDuration, int gLiveDuration, SheepEnum gWoolType, Color gWoolColor, Color gShadowColor)
        {
            builder.Clear();

            builder.SetId(gId);
            builder.SetMarketId(gMarketId);

            builder.SetLiveDuration(gLiveDuration);
            builder.SetOrgLiveDuration(gOrgLiveDuration);
            builder.SetWoolType(gWoolType);

            builder.SetColor(gWoolColor);
            builder.SetShadowColor(gShadowColor);

            return builder.Build();
        }

        public Sheep BuildTest(ISheepBuilder builder)
        {
            builder.Clear();

            builder.SetId(0);
            builder.SetMarketId(0);

            builder.SetLiveDuration(10);
            builder.SetOrgLiveDuration(10);
            builder.SetWoolType(0);

            builder.SetColor(new Color(1,1,1));
            builder.SetShadowColor(new Color(0,0,0));

            return builder.Build();
        }
    }
}
