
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
    public class ShortswordEssence : ModItem
    {

        public new string LocalizationCategory => "Items.Accessories";

        public override void SetDefaults()
        {
            Item.DamageType = ModContent.GetInstance<ShortswordDamageClass>();
            Item.width = 26;
            Item.height = 28;
            Item.maxStack = 1;
            Item.rare = ItemRarityID.Pink;
            Item.accessory = true;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {

            player.GetDamage(ModContent.GetInstance<ShortswordDamageClass>()) += 0.05f;
            player.GetCritChance(ModContent.GetInstance<ShortswordDamageClass>()) += 4;

            player.GetModPlayer<PlayerData>().ShortswordEssenceActive = true;

        }


        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.CopperShortsword)
                .AddIngredient(ItemID.Umbrella)
                .AddIngredient(ItemID.Ruler)
                .AddTile(TileID.TinkerersWorkbench)
                .Register();

        }
    }
}