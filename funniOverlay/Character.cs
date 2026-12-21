using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.AspNetCore.Mvc.ModelBinding.Binders;
using funniOverlay.HandStuffClasses;
namespace funniOverlay
{
    internal class Character
    {
        private int RandomMode { get; set; }
        private Rectangle[] Hitboxes { get; set; }
        private int AITimer { get; set; }
        private int IdleClock { get; set; }
        private int ChatMessageExpiration {  get; set; }

        private int OriginalY = 0;
        private Vector2 Momentum { get; set; }


        public Color ShellColor { get; set; }
        public Vector2 DirectionMod { get; set; }
        public Rectangle Body { get; set; }
        public Rectangle HeadGear { get; set; }
        public Rectangle Clothing { get; set; }
        public Rectangle Nose { get; set; }
        public Rectangle Eyes { get; set; }
        public Rectangle Mouth { get; set; }
        public Rectangle Shell { get; set; }
        public Rectangle Target { get; set; }

        public bool PremiumBody { get; set; }
        public bool PremiumHeadwear { get; set; }
        public bool PremiumNose { get; set; }
        public bool PremiumMouth { get; set; }
        public bool PremiumEyes { get; set; }


        public bool AnimatedBody { get; set; }
        public bool AnimatedHeadwear { get; set; }
        public bool AnimatedNose { get; set; }
        public bool AnimatedMouth { get; set; }
        public bool AnimatedEyes {  get; set; }

        public int Framechange { get; set; }
        public int ArmorPoints {  get; set; }
        public int KnockbackResist {  get; set; }


        public Point Position { get; set; }
        public int Size {  get; set; }
        public float TextureAngle { get; private set; }
        public int MaxHP { get; set; }
        public int HP { get; private set; }
        public int Screenwidth { private get; set; }
        public int ActionSpeed {  get; set; }
        public string AI {  get; set; }
        public string Username { get; set; }
        public string CurrentChatMessage { get; set; }
        private double SwingStrength {  get; set; }

        public HandItem Weapon { get; set; }
        public HandItem Shield { get; set; }


        public event EventHandler<Hit> HitEvent;

        public virtual void OnHitEvent(Hit e)
        {
            HitEvent?.Invoke(this, e);
        }
        public Character(int size)
        {
            Size = size;
            SwingStrength = 1;
            Position = new Point(new Random().Next(0, 1920), new Random().Next(0, 1080));
            HP = 100;
            MaxHP = 100;
            ActionSpeed = 0;
            AI = "lolsorandom";
            RandomMode = 0;
            Body = new Rectangle(Position.X, Position.Y, Size, Size);
            OriginalY = Position.Y;
            HeadGear = new Rectangle(0, 0 , Size, Size);
            Clothing = new Rectangle(0, 0, Size, Size);
            Nose = new Rectangle(0, 0, Size, Size);
            Eyes = new Rectangle(0, 0 , Size, Size);
            Mouth = new Rectangle(0, 0, Size, Size);
            Shell = new Rectangle(0, 0, Size, Size);
            ShellColor = new Color(255, 255, 255);
            IdleClock = 0;
            Screenwidth = 1920;
            DirectionMod = new Vector2(1,1);
            ArmorPoints = 0;
            KnockbackResist = 0;

            PremiumBody = false;
            PremiumHeadwear = false;
            PremiumNose = false;
            PremiumMouth = false;
            PremiumEyes = false;

            AnimatedBody = false;
            AnimatedHeadwear = false;
            AnimatedNose = false;
            AnimatedMouth = false;
            AnimatedEyes = false;

            HitEvent += Damage;

            Username = "";
            CurrentChatMessage = "";
        }
        public Character(Rectangle body, Rectangle headGear, Rectangle clothing, Rectangle nose, Rectangle eyes, Rectangle mouth, Rectangle shell, Point position, int hP, int actionSpeed, int size, int screenwidth)
        {
            Body = body;
            HeadGear = headGear;
            Clothing = clothing;
            Nose = nose;
            Eyes = eyes;
            Mouth = mouth;
            Shell = shell;
            Position = position;
            OriginalY = Position.Y;
            MaxHP = hP;
            HP = MaxHP;
            ArmorPoints = 0;
            KnockbackResist = 0;

            ActionSpeed = actionSpeed;
            Size = size;
            SwingStrength = 1;
            RandomMode = 0;
            IdleClock = 0;
            Screenwidth = screenwidth;
            DirectionMod = new Vector2(1, 1);

            PremiumBody = false;
            PremiumHeadwear = false;
            PremiumNose = false;
            PremiumMouth = false;
            PremiumEyes = false;

            AnimatedBody = false;
            AnimatedHeadwear = false;
            AnimatedNose = false;
            AnimatedMouth = false;
            AnimatedEyes = false;

            HitEvent += Damage;

            Username = "";
            CurrentChatMessage = "";
            //usable code, hitboxoffsettop is the step to take to make egg shaped 7 part hitbox from the top, bottom is its bottom counterpart. use hitboxoffsettop x for distance from top
            //and hitboxoffsettop y for distance from bottom
            /*Point HitboxOffsetTop = new Point(Convert.ToInt32(.06 * Size), Convert.ToInt32(.07 * Size));
            Point HitboxOffsetBottom = new Point(Convert.ToInt32(.06 * Size), Convert.ToInt32(.04 * Size));
            Point MaximumBounds = new Point(Convert.ToInt32(Size * .9), Convert.ToInt32(Size * .75));*/

        }
        //used out of combat
        public void Idle()
        {
            Random rnd = new Random();
            Body = new Rectangle(Position.X, Position.Y, Body.Width, Body.Height);
            if (IdleClock < 300)
            {
                IdleClock++;
                WeebleWobble();
            }
            else if (IdleClock < 1200)
            {
                if (rnd.Next(0, 600) > 598)
                {
                    IdleClock = 1200;
                }
                else IdleClock++;
                WeebleWobble();
            }
            if(IdleClock >= 1200)
            {
                
                if(IdleClock == 1200)
                {
                    TextureAngle = 0;
                    DirectionMod = new Vector2(rnd.Next(0, 2), rnd.Next(-2,3));
                    if (DirectionMod.X == 0) DirectionMod = new Vector2(-1, DirectionMod.Y);
                }
                IdleClock++;
                Position = new Point(Position.X + (int)(2 * DirectionMod.X), Position.Y + (int)(5 * Math.Sin(IdleClock) + DirectionMod.Y));
                Body = new Rectangle(Position.X, Position.Y, Body.Width, Body.Height);
                if (IdleClock >= 1300 + rnd.Next(0, 700)) IdleClock = 0;
            }
            Framechange++;
            if(CurrentChatMessage != "")
            {
                if(ChatMessageExpiration > 600)
                {
                    ChatMessageExpiration = 0;
                    CurrentChatMessage = "";
                }
                ChatMessageExpiration++;
            }
        }
        private void WeebleWobble()
        {
            if (IdleClock % 6 == 0)
            {
                TextureAngle = (float)Math.Sin(IdleClock / 6)/2;
                //Position = new Point(Position.X, (int)(99 * Math.Sin(TextureAngle / 2) - (Math.Abs(16 * Math.Sin(TextureAngle)))) * DirectionMod + OriginalY);
                //Body = new Rectangle(Position.X, Position.Y, Body.Width, Body.Height);
            }
           
        }

        public void WallBounce(bool verticalWall)
        {
            if (verticalWall)
            {
                if(Position.X < 0) 
                { 
                    Position = new Point(0, Position.Y);
                }
                else if (Position.X > Screenwidth)
                {
                    Position = new Point(Screenwidth - Body.Width, Position.Y);
                }
                Momentum = new Vector2((int)(Momentum.X * -.7), Momentum.Y);
                Position = new Point((int)(Position.X + (Momentum.X * 4)), Position.Y);
            }
            else
            {
                if(Position.Y < 0) 
                { 
                    Position =  new Point(Position.X, 0); 
                }
                else if (Position.Y > 1080 - Body.Height)
                {
                    Position = new Point(Position.X, 1080 - Body.Height);
                }
                Momentum = new Vector2(Momentum.X, (int)(Momentum.Y * -.4));
                Position = new Point(Position.X, (int)(Position.Y + (Momentum.Y * 8)));
            }
        }
        public void ResetHP()
        {
            HP = MaxHP;
        }
        public void ResetFrameCount() { Framechange = 0; }

        //used in combat
        public void LifeTick()
        {
            AITimer++;
            Weapon.SwingStrength = SwingStrength;
            Weapon.OriginPosition = new Point(Position.X + Body.Width, Position.Y + Body.Height);

            PathFinding();
        }

        public void SetWeapon(HandItem newWeapon)
        {
            Weapon = newWeapon;
        }
        private void PathFinding()
        {
            switch (AI)
            {
                case "incoherentscreeching": IncoherentScreeching();
                    break;
                case "bitchmode": BitchMode();
                    break;
                case "duelist": Duelist();
                    break;
                case "lolsorandom":
                    if (AITimer > 600 || RandomMode == 0)
                    {
                        AITimer = 0;
                        RandomMode = new Random().Next(3) + 1;
                    }
                    switch (RandomMode)
                    {
                        case 1: IncoherentScreeching(); break;
                        case 2: Duelist(); break;
                        case 3: Duelist(); break;
                    }
                    break;
            }

            Position = new Point(Position.X + (int)(2 * DirectionMod.X), Position.Y + (int)(5 * Math.Sin(AITimer) + DirectionMod.Y));
            Body = new Rectangle(Position.X, Position.Y, Body.Width, Body.Height);

            void IncoherentScreeching()
            {
                if (Target.X + Target.Width / 2 > Position.X + Body.Width / 2)
                {
                    Momentum = new Vector2((float)(Momentum.X + .05), Momentum.Y);
                }
                else
                {
                    Momentum = new Vector2((float)(Momentum.X - .05), Momentum.Y);
                }
                if(Target.Y + Target.Height / 2 > Position.Y + Body.Height / 2)
                {
                    Momentum = new Vector2(Momentum.X, (float)(Momentum.Y + .03));
                }
                else
                {
                    Momentum = new Vector2(Momentum.X, (float)(Momentum.Y - .03));
                }
            }
            void BitchMode() 
            {
                if (Target.X + Target.Width / 2 < Position.X + Body.Width / 2)
                {
                    Momentum = new Vector2((float)(Momentum.X + .05), Momentum.Y);
                }
                else
                {
                    Momentum = new Vector2((float)(Momentum.X - .05), Momentum.Y);
                }
                if (Target.Y + Target.Height / 2 < Position.Y + Body.Height / 2)
                {
                    Momentum = new Vector2(Momentum.X, (float)(Momentum.Y + .02));
                }
                else
                {
                    Momentum = new Vector2(Momentum.X, (float)(Momentum.Y - .02));
                }
            }
            void Duelist()
            {
                if (Target.X + Target.Width / 2 > Position.X + Body.Width / 2)
                {
                    if ((Target.X + Target.Width / 2) - (Position.X + Body.Width / 2) <= Body.Width)
                    {
                        Momentum = new Vector2((float)(Momentum.X - .05), Momentum.Y);
                    }
                    else
                    {
                        Momentum = new Vector2((float)(Momentum.X + .05), Momentum.Y);
                    } 
                }
                else
                {
                    if ((Position.X + Body.Width / 2) - (Target.X + Target.Width / 2) <= Body.Width)
                    {
                        Momentum = new Vector2((float)(Momentum.X + .05), Momentum.Y);
                    }
                    else
                    {
                        Momentum = new Vector2((float)(Momentum.X - .05), Momentum.Y);
                    }
                }
                if (Target.Y + Target.Height / 2 > Position.Y + Body.Height / 2)
                {
                    Momentum = new Vector2(Momentum.X, (float)(Momentum.Y + .02));
                }
                else
                {
                    Momentum = new Vector2(Momentum.X, (float)(Momentum.Y - .02));
                }
            }

            Position = new Point((int)(Position.X + Momentum.X), (int)(Position.Y + Momentum.Y));
            Body = new Rectangle(Position.X, Position.Y, Body.Width, Body.Height);
            
        }
        public void Damage(object sender, Hit args)
        {
            int rawDamage = args.RawDamage;
            Vector2 rawKnockback = args.RawKnockback;

            for(int i = 0; i < ArmorPoints; i++)
            {
                rawDamage = (int)(rawDamage * .9);
            }
            for(int i =0; i < KnockbackResist; i++)
            {
                rawKnockback = new Vector2((float)(rawKnockback.X * .9), (float)(rawKnockback.Y * .9));
            }
            HP = HP - rawDamage;
            Momentum = rawKnockback;
        }
    }
}
