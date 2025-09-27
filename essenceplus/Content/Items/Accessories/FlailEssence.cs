
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.Localization;
using Terraria.GameContent.Creative;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using EssencePlus.Content.DamageClasses;
using System.Collections.Generic;

namespace EssencePlus.Content.Items.Accessories
{
    public class FlailEssence : ModItem
    {

        public new string LocalizationCategory => "Items.Accessories";

        public override void SetDefaults()
        {
            Item.width = 36;
            Item.height = 32;
            Item.maxStack = 1;
            Item.rare = ItemRarityID.Pink;
            Item.accessory = true;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetDamage(ModContent.GetInstance<FlailDamageClass>()) += 0.10f;
            player.GetCritChance(ModContent.GetInstance<FlailDamageClass>()) += 4;
        }


        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.Mace)
                .AddIngredient(ItemID.FlamingMace)
                .AddIngredient(ItemID.Swordfish)
                .AddTile(TileID.TinkerersWorkbench)
                .Register();

        }
    }
}