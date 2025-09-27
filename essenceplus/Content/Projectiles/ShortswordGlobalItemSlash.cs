
    using Terraria;
    using Terraria.ID;
    using Terraria.ModLoader;
    using EssencePlus.Content.DamageClasses;

    namespace EssencePlus.Content.GlobalItems
    {
        public class ShortswordGlobalItemSlash : GlobalItem
        {
            public override void SetDefaults(Item item)
            {
                if (item.useStyle == ItemUseStyleID.Rapier)
                {
                    item.DamageType = ModContent.GetInstance<ShortswordDamageClass>();
                }
            }
        }
    }
