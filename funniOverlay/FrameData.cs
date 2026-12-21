using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace funniOverlay
{
    internal class FrameData
    {
        public Rectangle Hitbox { get; set; }
        public string HitboxValue { get; set; }
        public Point TextureTarget { get; set; }
        public FrameData(Rectangle hitbox, string strengthvalue, Point target)
        {
            Hitbox= hitbox;
            HitboxValue= strengthvalue;
            TextureTarget= target;
        } 
        public bool isActiveFrame()
        {
            if (HitboxValue != "")
            {
                return true;
            }
            else return false;
        }
    }
}
