using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using EssencePlus.Content.DamageClasses;
using System.Collections.Generic;

namespace EssencePlus.Content.Items.Accessories
{
    public class ShortswordGlobalItem : GlobalItem
    {
        public override bool AppliesToEntity(Item item, bool lateInstantiation)

        {
        //all items that count as Shortswords
            return item.type == ItemID.CopperShortsword ||
            item.type == ItemID.LeadShortsword||
            item.type == ItemID.TinShortsword||
            item.type == ItemID.IronShortsword||
            item.type == ItemID.TungstenShortsword||
            item.type == ItemID.Umbrella||
            item.type == ItemID.PlatinumShortsword||
            item.type == ItemID.GoldShortsword||
            item.type == ItemID.SilverShortsword||
            item.type == ItemID.Ruler||
            item.type == ItemID.TragicUmbrella||
            item.type == ItemID.Gladius||
            item.type == ItemID.PiercingStarlight;


        }
        //puts them into the damageclass
        public override void SetDefaults(Item item)
        {
            item.DamageType = ModContent.GetInstance<ShortswordDamageClass>();
        }
           //changes tooltips
        public override void ModifyTooltips(Item item, List<TooltipLine> tooltips)
        {

            if (item.DamageType == ModContent.GetInstance<ShortswordDamageClass>())
            {
                foreach (TooltipLine line in tooltips)
                {
                    if (line.Mod == "Terraria" && line.Name == "Damage")
                    {
                        //gets number and replace damage type
                        string[] split = line.Text.Split(' ');
                        if (split.Length >= 2)
                        {
                            string number = split[0];
                            line.Text = $"{number} Melee + Shortsword Damage";
                        }
                    }
                }
            }
        }
    }
}
