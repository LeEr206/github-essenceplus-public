// libraries to use in the code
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
    public class SpearEssence : ModItem
    {

        public new string LocalizationCategory => "Items.Accessories";

        public override void SetDefaults()
        {
            Item.width = 34;
            Item.height = 34;
            Item.maxStack = 1;
            Item.rare = ItemRarityID.Pink;
            Item.accessory = true;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetDamage(ModContent.GetInstance<SpearDamageClass>()) += 0.10f;
            player.GetCritChance(ModContent.GetInstance<SpearDamageClass>()) += 4;
        }


        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.Spear)
                .AddIngredient(ItemID.Trident)
                .AddIngredient(ItemID.Swordfish)
                .AddTile(TileID.TinkerersWorkbench)
                .Register();

        }
    }
}