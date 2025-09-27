using Terraria;
using Terraria.ModLoader;
using Terraria.ID;
using EssencePlus.Content.DamageClasses;


namespace EssencePlus.Content.Projectiles
{
    public class ShortswordSlash : ModProjectile
    {
        public new string LocalizationCategory => "Projectiles";

        public override void SetDefaults()
        {
            Projectile.width = 80;
            Projectile.height = 10;
            Projectile.friendly = true;
            Projectile.DamageType = ModContent.GetInstance<ShortswordDamageClass>();
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.Opacity = 1f;
            Projectile.timeLeft = 35;
            Projectile.MaxUpdates = 2;
            Projectile.scale = 0.75f;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = Projectile.MaxUpdates * 12;
            Projectile.noEnchantmentVisuals = true;
            Projectile.hostile = false;

        }




        public override void AI()
        {


            if (Main.rand.NextBool(2))
            {
                Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Silver);
            }

            Projectile.rotation += 0.3f * Projectile.direction;
        }

    }
}
