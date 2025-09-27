using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using EssencePlus.Content.DamageClasses;
using System.Collections.Generic;

namespace EssencePlus.Content.Items.Accessories
{
    public class BoomerangGlobalItem : GlobalItem
    {
        public override bool AppliesToEntity(Item item, bool lateInstantiation)

        {
        //all items that count as Flails
            return item.type == ItemID.WoodenBoomerang ||
             item.type == ItemID.EnchantedBoomerang ||
             item.type == ItemID.Shroomerang ||
              item.type == ItemID.FruitcakeChakram ||
              item.type == ItemID.BloodyMachete ||
              item.type == ItemID.IceBoomerang ||
              item.type == ItemID.ThornChakram ||
              item.type == ItemID.Flamarang ||
              item.type == ItemID.Trimarang ||
              item.type == ItemID.CombatWrench ||
              item.type == ItemID.FlyingKnife ||
              item.type == ItemID.Bananarang ||
              item.type == ItemID.LightDisc ||
              item.type == ItemID.BouncingShield ||
              item.type == ItemID.PaladinsHammer ||
              item.type == ItemID.PossessedHatchet;
        }
        //puts them into the damageclass
        public override void SetDefaults(Item item)
        {
            item.DamageType = ModContent.GetInstance<BoomerangDamageClass>();
        }
           //changes tooltips
        public override void ModifyTooltips(Item item, List<TooltipLine> tooltips)
        {

            if (item.DamageType == ModContent.GetInstance<BoomerangDamageClass>())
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
                            line.Text = $"{number} Melee + Boomerang Damage";
                        }
                    }
                }
            }
        }
    }
}
