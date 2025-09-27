using Terraria.ID;
using Terraria.ModLoader;
using Terraria.Localization;
using Terraria.GameContent.Creative;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using EssencePlus.Content.DamageClasses;
using EssencePlus.Content;
using System.Collections.Generic;

namespace EssencePlus.Content.Items.Accessories
{
    public class BoomerangEssence : ModItem
    {
        public new string LocalizationCategory => "Items.Accessories";

        // Animation
        public override void SetStaticDefaults()
        {
            Main.RegisterItemAnimation(Item.type, new DrawAnimationVertical(8, 17));
            ItemID.Sets.AnimatesAsSoul[Type] = true;
        }

        // Properties
        public override void SetDefaults()
        {
            Item.width = 54;
            Item.height = 58;
            Item.maxStack = 1;
            Item.rare = ItemRarityID.Pink;
            Item.accessory = true;
        }

        // Effects
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            // Boost custom boomerang damage class
            player.GetDamage(ModContent.GetInstance<BoomerangDamageClass>()) += 0.05f;
            player.GetCritChance(ModContent.GetInstance<BoomerangDamageClass>()) += 4;

            // Activate infinite bounce effect
            player.GetModPlayer<PlayerData>().boomerangUpgradeActive = true;

        }

        // Recipe
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.Trimarang)
                .AddIngredient(ItemID.ThornChakram)
                .AddIngredient(ItemID.HellstoneBar, 10)
                .AddTile(TileID.TinkerersWorkbench)
                .Register();
        }
    }
}
