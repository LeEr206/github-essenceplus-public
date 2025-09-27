using Terraria;
using Terraria.ModLoader;
using Microsoft.Xna.Framework;



namespace EssencePlus.Content.Projectiles
{
    public class BoomerangGlobalProj : GlobalProjectile
    {
        public override bool InstancePerEntity => true;

        public override void OnHitNPC(Projectile projectile, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (IsBoomerang(projectile) && PlayerHasUpgrade(projectile))
            {
                projectile.penetrate = -1;       // infinite pierce
                projectile.tileCollide = true;  // touch tiles
            }
        }

        public override bool OnTileCollide(Projectile projectile, Vector2 oldVelocity)
        {
            if (IsBoomerang(projectile) && PlayerHasUpgrade(projectile))
            {
                // Bounce off tiles
                if (projectile.velocity.X != oldVelocity.X)
                    projectile.velocity.X = -oldVelocity.X;
                if (projectile.velocity.Y != oldVelocity.Y)
                    projectile.velocity.Y = -oldVelocity.Y;

                return false; // don't kill
            }

            return base.OnTileCollide(projectile, oldVelocity);
        }

        // Small helper to check if it’s a boomerang
        private bool IsBoomerang(Projectile projectile)
        {
            return projectile.aiStyle == 3; // all boomerangs (hopefully??)
        }

        // Small helper to check if the accessory is equipped
        private bool PlayerHasUpgrade(Projectile projectile)
        {
            return Main.player[projectile.owner].GetModPlayer<PlayerData>().boomerangUpgradeActive;
        }
    }
}