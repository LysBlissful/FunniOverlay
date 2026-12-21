using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace funniOverlay
{
    internal class Hit:EventArgs
    {
        public int RawDamage {  get; set; }
        public Vector2 RawKnockback {  get; set; }

        public Hit(int rawDamage, Vector2 rawKnockback)
        {
            RawDamage = rawDamage;
            RawKnockback = rawKnockback;
        }
    }
}
