using System;
using System.Drawing;

namespace whackAChick
{
    public class Chick
    {
        public int X { get; set; }
        public int Y { get; set; }

        public Image chick1;
        public Image chick2;
        public Image chicken;
        private static readonly Random random = new Random();
        Form1 form1;
        string direction = "right";
        

        public Chick(Form1 _form1)
        {
            // clone the images from resources so we can flip them without
            // mutating the shared resource instances
            chick1 = (Image)whackAChick.Properties.Resources.run1.Clone();
            chick2 = (Image)whackAChick.Properties.Resources.run2.Clone();
            
            
            form1 = _form1;
            int d = random.Next(0, 2);
            
            if (d == 0)
            {
                direction = "right";
                chick1.RotateFlip(RotateFlipType.RotateNoneFlipX);
                chick2.RotateFlip(RotateFlipType.RotateNoneFlipX);
                chicken = chick1;
            }
            else
            {
                direction = "left";
                chicken = chick1;
            }
            X = random.Next(0, form1.ClientSize.Width - chicken.Width);
            Y = random.Next(0, form1.ClientSize.Height - chicken.Height);
            

        }
        public void PaintChick(Graphics g)  
        {
            g.DrawImage(chicken, X, Y);
        }
       
        public void Move()
        {
            if (direction == "right")
            {
                X += 5;
                
            }
            else
            {
                X -= 5;
                
            }
            if (chicken == chick1)
            {
                chicken = chick2;
            }
            else
            {
                chicken = chick1;
            }
            // Form invalidation is handled by the form's timers -> Paint event

        }
        public bool IsHit(Point clickPoint)
        {
            Rectangle chickRect = new Rectangle(X, Y, chicken.Width, chicken.Height);
            return chickRect.Contains(clickPoint);
        }

    }
}
