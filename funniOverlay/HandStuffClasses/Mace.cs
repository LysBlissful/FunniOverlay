using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace funniOverlay.HandStuffClasses
{
    internal class Mace : HandItem
    {
        

        public Mace()
        {
            FrameDataDictionary = new Dictionary<string, List<FrameData>>()
            {
                { "stab-0", new List<FrameData>()
                    {
                        new FrameData(new Rectangle(), "", new Point(OriginPosition.X, OriginPosition.Y))
                    }
                },
                { "stab-10", new List<FrameData>()
                    {
                        new FrameData(new Rectangle(CharSize / 4,CharSize/3, CharSize/ 4, CharSize/3), "hold-3-3-.2", new Point(OriginPosition.X + CharSize/4, OriginPosition.Y))
                    }
                },
                { "stab-30", new List<FrameData>()
                    {
                        new FrameData (new Rectangle(CharSize, CharSize / 3, CharSize / 4, CharSize / 3), "launch-20-20-.6", new Point(OriginPosition.X + CharSize, OriginPosition.Y))
                    }
                },
                { "stab-35", new List<FrameData>()
                    {
                        new FrameData(new Rectangle(), "", new Point(OriginPosition.X + CharSize/2, OriginPosition.Y))
                    }
                },
                { "overheadswing-0", new List<FrameData>()
                    {
                        new FrameData(new Rectangle(), "", new Point(OriginPosition.X, OriginPosition.Y + CharSize/2))
                    }
                },
                {"overheadswing-10", new List<FrameData>()
                    {
                        new FrameData(new Rectangle(CharSize /10, CharSize / 5, CharSize / 4, CharSize / 3), "hold-5-5-.5", new Point(OriginPosition.X + CharSize/4, OriginPosition.Y + (CharSize / 5) * 2))
                    }
                },
                {"overheadswing-20", new List<FrameData>()
                    {
                        new FrameData(new Rectangle(CharSize /2, CharSize /10, CharSize / 2, CharSize/2), "hold-5-5-.5", new Point(OriginPosition.X + CharSize/2, OriginPosition.Y + CharSize/2))
                    }
                },
                {"overheadswing-30", new List<FrameData>()
                    {
                        new FrameData(new Rectangle(CharSize/2, -CharSize/5, CharSize/4, CharSize/3), "launch-30-30-1", new Point(OriginPosition.X + CharSize/2, OriginPosition.Y - CharSize /5))
                    }
                },
                {"overheardswing-35", new List<FrameData>()
                    {
                        new FrameData(new Rectangle(), "", new Point(OriginPosition.X + CharSize / 2, OriginPosition.Y - CharSize))
                    } 
                },
                {"risingswing-0", new List<FrameData>()
                    {
                        new FrameData(new Rectangle(), "", new Point(OriginPosition.X + CharSize / 10, OriginPosition.Y - CharSize / 2))
                    }
                },
                {"risingswing-10", new List<FrameData>()
                    {
                        new FrameData(new Rectangle(CharSize/8, -CharSize/2, CharSize / 4, CharSize / 3), "hold-5-5-.3", new Point(OriginPosition.X + CharSize/8, OriginPosition.Y - CharSize/2))
                    }
                },
                {"risingswing-20", new List<FrameData>()
                    {
                        new FrameData(new Rectangle(CharSize/2, -CharSize/4, CharSize/2, CharSize/2), "hold-2-2-.5", new Point(OriginPosition.X + CharSize / 2, OriginPosition.Y - CharSize / 4))
                    }
                },
                {"risingswing-30", new List<FrameData>()
                    {
                        new FrameData(new Rectangle(CharSize/2, 0, CharSize/2, CharSize/6), "launch-5-5-1", new Point(OriginPosition.X + CharSize / 2, OriginPosition.Y))
                    }
                },
                {"risingswing-38", new List<FrameData>()
                    {
                        new FrameData(new Rectangle(), "", new Point(OriginPosition.X + CharSize / 2, OriginPosition.Y + CharSize/8))
                    } 
                }
            };
        }

    }
}
