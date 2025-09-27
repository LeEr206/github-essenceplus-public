using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using EssencePlus.Content.DamageClasses;
using System.Collections.Generic;

namespace EssencePlus.Content.Items.Accessories
{
    public class SpearGlobalItem : GlobalItem
    {
        public override bool AppliesToEntity(Item item, bool lateInstantiation)

        {
        //all items that count as spears
            return item.type == ItemID.Spear ||
             item.type == ItemID.Trident;

        }
        //puts them into the damageclass
        public override void SetDefaults(Item item)
        {
            item.DamageType = ModContent.GetInstance<SpearDamageClass>();
        }
           //changes tooltips
        public override void ModifyTooltips(Item item, List<TooltipLine> tooltips)
        {
            if (item.DamageType == ModContent.GetInstance<SpearDamageClass>())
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
                            line.Text = $"{number} Melee + Spear Damage";
                        }
                    }
                }
            }
        }
    }
}
