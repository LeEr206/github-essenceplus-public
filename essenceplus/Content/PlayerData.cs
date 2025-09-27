using Terraria;
using Terraria.ModLoader;
using Microsoft.Xna.Framework;
using EssencePlus.Content.Items.Accessories;
using EssencePlus.Content.DamageClasses;
using Terraria.ID;
using EssencePlus.Content.Projectiles;

namespace EssencePlus.Content
{
    public class PlayerData : ModPlayer
    {
        public bool boomerangUpgradeActive;
        public bool ShortswordEssenceActive;

        public override void ResetEffects()
        {
            boomerangUpgradeActive = false;
            ShortswordEssenceActive = false;
        }




        public override void OnHitNPCWithProj(Projectile proj, NPC target, NPC.HitInfo hit, int damageDone)
        {
            // Boomerang upgrade logic (if needed)
            if (boomerangUpgradeActive && proj.aiStyle == 3 && proj.DamageType == DamageClass.Throwing)
            {

            }


            if (ShortswordEssenceActive &&
                proj.DamageType == DamageClass.Melee &&
                proj.type != ModContent.ProjectileType<ShortswordSlash>()) 
            {
                if (Player.whoAmI == Main.myPlayer)
                {
                    var source = Player.GetSource_OnHit(proj);
                    Vector2 direction = (target.Center - Player.Center).SafeNormalize(Vector2.UnitX) * 6f;
                    Projectile.NewProjectile(source, proj.Center, direction,
                        ModContent.ProjectileType<ShortswordSlash>(),
                        10, 0f, Player.whoAmI);
                }
            }


        }
    }
}
