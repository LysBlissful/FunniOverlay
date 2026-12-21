using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.CompilerServices;

namespace funniOverlay.HandStuffClasses
{
    internal class HandItem
    {

        public Rectangle TextureBox { get; set; }
        public List<FrameData> HitBox { get; set; }
        public int Weight { get; set; }
        public int DamageMod { get; set; }
        public bool IsWeapon { get; set; }
        public bool IsSharp { get; set; }
        public Point OriginPosition { get; set; }
        public Point LastOriginPosition { get; set; }
        public Point ActualPosition { get; private set; }
        public int Angle { get; set; }
        public bool IsAttacking { get; set; }
        public int CharSize { get; set; }
        public Rectangle Target { get; set; }

        public Dictionary<string, List<FrameData>> FrameDataDictionary { get; set; }

        public Vector2 LastHitKnockback { get; set; }
        public int LastHitDamage { get; set; }
        public double SwingStrength { get; set; }

        protected int AnimationTargetAngle { get; set; }
        protected Point AnimationTargetPoint { get; set; }
        protected int AnimationTimeLimit {  get; set; }
        protected int AnimationTimePassed { get; set; }
        protected int AnimationCurrentFrameTransitionDifference {  get; set; }
        protected Vector2 AnimationLastFrameTraveled = new Vector2(0,0);
        protected Vector2 AnimationAcceleration = new Vector2(0,0);

        protected int TetherDistance;
        protected Rectangle TriggerBoxRight = new Rectangle();
        protected Rectangle TriggerBoxLeft = new Rectangle();
        protected int Momentum = 0;
        protected int Speed = 0;
        protected bool IsLeft = false;
        protected bool SwingCD = false;
        protected string CurrentAttack = "";
        protected Dictionary<string, string> AttackList = new Dictionary<string, string>()
        {
            { "stab", "" },
            {"overheadswing", "" },
            {"risingswing", "" }//,
            /*{"grab","" },
            {"jab", "" },
            {"push", "" }*/
        };
        public HandItem()
        {
            TextureBox = new Rectangle();
            Weight = 0;
            DamageMod = 0;
            OriginPosition = new Point();
            IsWeapon = false;
            IsAttacking = false;
            Angle = 0;
            TriggerBoxRight.X = OriginPosition.X;
            TriggerBoxRight.Y = OriginPosition.Y;
            TriggerBoxRight.Height = 0;
            TetherDistance = 0;
        }
        public HandItem(Rectangle handItemTextureBox, int size, int weight, int damageMod, bool isWeapon, Point pos, bool isSharp, List<Rectangle> hitboxes)
        {
            TextureBox = handItemTextureBox;
            Weight = weight;
            DamageMod = damageMod;
            IsWeapon = isWeapon;
            IsSharp = isSharp;
            CharSize = size;
            OriginPosition = new Point(pos.X + CharSize / 2, pos.Y + CharSize / 2);
            IsAttacking = false;
            Angle = 0;

            TriggerBoxRight.X = OriginPosition.X;
            TriggerBoxRight.Y = OriginPosition.Y;
            TriggerBoxRight.Height = CharSize * 2;
            TriggerBoxRight.Width = CharSize;

            TriggerBoxLeft.X = OriginPosition.X - CharSize;
            TriggerBoxLeft.Y = OriginPosition.Y;
            TriggerBoxLeft.Height = CharSize;
            TriggerBoxLeft.Width = CharSize;

            TetherDistance = Convert.ToInt32(CharSize * .6666);
            IsSharp = isSharp;
        }
        public void UpdateActivity(bool isAttacking, Rectangle targetPosition)
        {
            IsAttacking = isAttacking;
            Target = targetPosition;
            if (Target.X > OriginPosition.X)
            {
                IsLeft = false;
            }
            else IsLeft = true;

            if (TargetInRange())
            {
                DetermineAttack();
            }
            if(isAttacking)
            {
                Animator();
                if (IsAttacking && IsWeapon)
                {
                    if (HitBox.Count != 0) {
                        foreach (FrameData hitbox in HitBox)
                        {
                            if (hitbox.Hitbox.Intersects(Target))
                            {
                                LastHitDamage = DamageMod * Convert.ToInt32(hitbox.HitboxValue.Split("-")[3]);
                                if (hitbox.HitboxValue.Contains("hold"))
                                {
                                    LastHitKnockback = new Vector2((hitbox.Hitbox.Center.X - Target.Center.X) * Convert.ToInt32(hitbox.HitboxValue.Split("-")[1]), (hitbox.Hitbox.Center.Y - Target.Center.Y) * Convert.ToInt32(hitbox.HitboxValue.Split("-")[2]));
                                }
                                else if (hitbox.HitboxValue.Contains("launch"))
                                {
                                    LastHitKnockback = new Vector2(Convert.ToUInt32(hitbox.HitboxValue.Split("-")[1]), Convert.ToUInt32(hitbox.HitboxValue.Split("-")[2]));
                                }
                            }
                        }
                    }
                }
            }

            //Tick();
        }

        protected void DetermineAttack()
        {
            if(Target.Center.Y < OriginPosition.Y)
            {
                CurrentAttack = "overheadswing";
            }
            else if(Target.Center.Y > OriginPosition.Y)
            {
                CurrentAttack = "risingswing";
            }
            if(Math.Abs(Target.Center.Y - OriginPosition.Y) > CharSize / 8)
            {
                CurrentAttack = "stab";
            }
            IsAttacking = true;
        }
        protected bool TargetInRange()
        {
            bool inRange = false;
            if (!IsAttacking)
            {
                if (TriggerBoxRight.Contains(Target) || TriggerBoxLeft.Contains(Target))
                {
                    inRange = true;
                }
            }

            return inRange;
        }
        protected void Animator()
        {
            Vector2 BodyMovement = new Vector2(OriginPosition.X - LastOriginPosition.X, OriginPosition.Y - LastOriginPosition.Y);
            ActualPosition = new Point((int)(BodyMovement.X + ActualPosition.X), (int)(BodyMovement.Y + ActualPosition.Y));
            LastOriginPosition = OriginPosition;
            Vector2 MovementThisFrame = new Vector2();
            if(AnimationTimePassed == 0)
            {
                AnimationAcceleration = new Vector2((float)(2 * (AnimationTargetPoint.X - ActualPosition.X) / Math.Pow(AnimationTimeLimit, 2)), (float)(2*(AnimationTargetPoint.Y - ActualPosition.Y) / Math.Pow(AnimationTimeLimit, 2)));
            }

            

            MovementThisFrame = new Vector2(AnimationLastFrameTraveled.X + AnimationAcceleration.X, AnimationLastFrameTraveled.Y + AnimationAcceleration.Y);



            ActualPosition = new Point((int)(MovementThisFrame.X + ActualPosition.X), (int)(MovementThisFrame.Y + ActualPosition.Y));

            Angle = (int)(Math.Atan2(OriginPosition.X, OriginPosition.Y) - Math.Atan2(ActualPosition.X, ActualPosition.Y));
            
            AnimationLastFrameTraveled = MovementThisFrame;
            AnimationTimePassed++;
            if (AnimationTimePassed == AnimationTimeLimit) 
            {
                foreach(string FrameTimes in FrameDataDictionary.Keys) 
                {
                    if(FrameTimes.Split("-")[0] == CurrentAttack)
                    {
                        if (Convert.ToInt32(FrameTimes.Split("-")[1]) > AnimationTimePassed)
                        {
                            AnimationTimeLimit = Convert.ToInt32(FrameTimes.Split("-")[1]);
                            HitBox = FrameDataDictionary[FrameTimes];
                            break;
                        }
                    }
                    
                }
                if (AnimationTimePassed == AnimationTimeLimit) 
                {
                    IsAttacking = false;
                    HitBox.Clear();
                    Angle = 0;
                }
            }
        }

        /*private void Tick()
        {
            Vector2 KnockbackDirection;
            Vector2 TargetDifference;
            Vector2 OwnDifference;
            Momentum = (int)((100 - (Weight / SwingStrength)) / 10);
            lastHitBox = HitBox;
            if(IsLeft != Target.X < OriginPosition.X)
            {
                IsLeft = Target.X < OriginPosition.X;
                Speed = 0;
                if(IsWeapon) SwingCD = true;
            }
            
            Speed += Momentum;
            TetherDistance = Convert.ToInt32(CharSize * .6666);
            TriggerBox.X = !IsLeft ? OriginPosition.X : OriginPosition.X - (CharSize * 2);
            TriggerBox.Width = CharSize * 2;
            TriggerBox.Height = CharSize * 2;
            //postive x is right, negative is left. positive y is down, negative is up
            TargetDifference = new Vector2(Target.X - lastTarget.X, Target.Y - lastTarget.Y);
            OwnDifference = new Vector2(HitBox[0].X - lastHitBox[0].X, HitBox[0].Y - lastHitBox[0].Y);
            KnockbackDirection = new Vector2(Math.Abs(TargetDifference.X - OwnDifference.X) * OwnDifference.X, Math.Abs(TargetDifference.Y - OwnDifference.Y) * OwnDifference.Y);

            if(Speed > 40)
            {
                Speed = 40;
            }
            if (!SwingCD) {
                if (IsAttacking && IsWeapon)
                {
                    if (TriggerBox.Intersects(Target))
                    {
                        if (IsLeft)
                        {
                            Angle -= Speed;
                            if (Angle <= 0) Angle = 360;
                        }
                        if (!IsLeft)
                        {
                            Angle += Speed;
                            if (Angle >= 361) Angle = 0;
                        }
                    }
                    else
                    {
                        if (Angle > 180 && Angle != 0) Angle += Speed;
                        if (Angle < 180 && Angle != 0) Angle -= Speed;
                        if (Angle >= 360 || Angle <= 0) Angle = 0;
                    }
                }
                else if (IsAttacking && !IsWeapon)
                {
                    if (IsLeft)
                    {

                    }
                }
                else if (!IsAttacking && IsWeapon)
                {

                }
                else if (!IsAttacking && !IsWeapon)
                {

                }
            }
            else
            {
                if(Angle >= 180 && Angle !=0)
                {
                    Angle -= Speed;
                    if (Angle <= 0)
                    {
                        Angle = 0;
                    }
                }
                else if(Angle != 0)
                {
                    Angle += Speed;
                    if(Angle >= 360)
                    {
                        Angle = 0;
                    }
                }
                else
                {
                    SwingCD = false;
                }
            }
            if(IsAttacking && IsWeapon)
            {
                foreach (Rectangle hitbox in HitBox)
                {
                    if (!hitbox.IsEmpty)
                    {
                        if(hitbox.Intersects(Target))
                        {
                            LastHitDamage = DamageMod * Speed;
                            LastHitKnockback = new Vector2((Weight * KnockbackDirection.X)/10 , (Weight * KnockbackDirection.Y) /10);
                        }
                    }
                }
            }
        }*/
    }
}
