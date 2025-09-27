using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using EssencePlus.Content.DamageClasses;
using System.Collections.Generic;

namespace EssencePlus.Content.Items.Accessories
{
    public class FlailGlobalItem : GlobalItem
    {
        public override bool AppliesToEntity(Item item, bool lateInstantiation)

        {
        //all items that count as Flails
            return item.type == ItemID.Mace ||
             item.type == ItemID.FlamingMace;

        }
        //puts them into the damageclass
        public override void SetDefaults(Item item)
        {
            item.DamageType = ModContent.GetInstance<FlailDamageClass>();
        }
           //changes tooltips
        public override void ModifyTooltips(Item item, List<TooltipLine> tooltips)
        {
            if (item.DamageType == ModContent.GetInstance<FlailDamageClass>())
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
                            line.Text = $"{number} Melee + Flail Damage";
                        }
                    }
                }
            }
        }
    }
}
