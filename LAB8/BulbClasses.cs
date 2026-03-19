using System;
using System.Collections.Generic;
using System.Drawing;

namespace LAB8
{
    public enum Shape
    {
        ROUND,
        CANDLE,
        STAR,
        ICICLE,
        BALL
    }

    public enum BlinkMode
    {
        STEADY,
        BLINK,
        FADE,
        STROBE
    }

    public abstract class Bulb
    {
        public abstract string GetDescription();
        public abstract double GetPowerW();
        public abstract double GetPrice();

        public virtual Color GetColor()
        {
            return Color.LightYellow;
        }

        public virtual Shape GetShape()
        {
            return Shape.ROUND;
        }

        public virtual BlinkMode GetBlinkMode()
        {
            return BlinkMode.STEADY;
        }

        public virtual bool IsOnAtTick(int tick)
        {
            return true;
        }

        public virtual void Draw(Graphics g, Rectangle rect, int tick)
        {
            Color color = IsOnAtTick(tick) ? GetColor() : Color.Gray;

            using (Brush brush = new SolidBrush(color))
            using (Pen pen = new Pen(Color.Black, 2))
            {
                switch (GetShape())
                {
                    case Shape.ROUND:
                    case Shape.BALL:
                        g.FillEllipse(brush, rect);
                        g.DrawEllipse(pen, rect);
                        break;

                    case Shape.CANDLE:
                        g.FillRectangle(brush, rect);
                        g.DrawRectangle(pen, rect);
                        break;

                    case Shape.STAR:
                        PointF[] star = CreateStar(rect);
                        g.FillPolygon(brush, star);
                        g.DrawPolygon(pen, star);
                        break;

                    case Shape.ICICLE:
                        Point[] triangle =
                        {
                            new Point(rect.X + rect.Width / 2, rect.Y),
                            new Point(rect.X, rect.Bottom),
                            new Point(rect.Right, rect.Bottom)
                        };
                        g.FillPolygon(brush, triangle);
                        g.DrawPolygon(pen, triangle);
                        break;
                }

                Rectangle cap = new Rectangle(rect.X + rect.Width / 4, rect.Y - 8, rect.Width / 2, 8);
                using (Brush capBrush = new SolidBrush(Color.DimGray))
                {
                    g.FillRectangle(capBrush, cap);
                    g.DrawRectangle(Pens.Black, cap);
                }
            }
        }

        private PointF[] CreateStar(Rectangle rect)
        {
            float cx = rect.X + rect.Width / 2f;
            float cy = rect.Y + rect.Height / 2f;
            float outer = rect.Width / 2f;
            float inner = rect.Width / 4f;

            PointF[] points = new PointF[10];
            double angle = -Math.PI / 2;
            double step = Math.PI / 5;

            for (int i = 0; i < 10; i++)
            {
                float r = (i % 2 == 0) ? outer : inner;
                points[i] = new PointF(
                    cx + (float)(Math.Cos(angle) * r),
                    cy + (float)(Math.Sin(angle) * r)
                );
                angle += step;
            }

            return points;
        }
    }

    public class BasicBulb : Bulb
    {
        public string ColorName { get; set; }
        public double PowerW { get; set; }
        public double Price { get; set; }

        public BasicBulb(string color, double powerW, double price)
        {
            ColorName = color;
            PowerW = powerW;
            Price = price;
        }

        public override string GetDescription()
        {
            return $"BasicBulb({ColorName})";
        }

        public override double GetPowerW()
        {
            return PowerW;
        }

        public override double GetPrice()
        {
            return Price;
        }

        public override Color GetColor()
        {
            switch (ColorName.ToLower())
            {
                case "red": return Color.Red;
                case "blue": return Color.DeepSkyBlue;
                case "green": return Color.LimeGreen;
                case "yellow": return Color.Gold;
                case "purple": return Color.MediumPurple;
                default: return Color.LightYellow;
            }
        }
    }

    public abstract class BulbDecorator : Bulb
    {
        protected Bulb wrappee;

        public BulbDecorator(Bulb b)
        {
            wrappee = b;
        }

        public override string GetDescription()
        {
            return wrappee.GetDescription();
        }

        public override double GetPowerW()
        {
            return wrappee.GetPowerW();
        }

        public override double GetPrice()
        {
            return wrappee.GetPrice();
        }

        public override Color GetColor()
        {
            return wrappee.GetColor();
        }

        public override Shape GetShape()
        {
            return wrappee.GetShape();
        }

        public override BlinkMode GetBlinkMode()
        {
            return wrappee.GetBlinkMode();
        }

        public override bool IsOnAtTick(int tick)
        {
            return wrappee.IsOnAtTick(tick);
        }
    }

    public class ColorDecorator : BulbDecorator
    {
        private string color;

        public ColorDecorator(Bulb b, string color) : base(b)
        {
            this.color = color;
        }

        public override string GetDescription()
        {
            return wrappee.GetDescription() + $", Color={color}";
        }

        public override double GetPrice()
        {
            return wrappee.GetPrice() + 5.0;
        }

        public override Color GetColor()
        {
            switch (color.ToLower())
            {
                case "red": return Color.Red;
                case "blue": return Color.DeepSkyBlue;
                case "green": return Color.LimeGreen;
                case "yellow": return Color.Gold;
                case "purple": return Color.MediumPurple;
                case "white": return Color.WhiteSmoke;
                default: return wrappee.GetColor();
            }
        }
    }

    public class ShapeDecorator : BulbDecorator
    {
        private Shape shape;

        public ShapeDecorator(Bulb b, Shape shape) : base(b)
        {
            this.shape = shape;
        }

        public override string GetDescription()
        {
            return wrappee.GetDescription() + $", Shape={shape}";
        }

        public override double GetPrice()
        {
            return wrappee.GetPrice() + 7.0;
        }

        public override Shape GetShape()
        {
            return shape;
        }
    }

    public class BlinkDecorator : BulbDecorator
    {
        private BlinkMode mode;
        private double freqHz;

        public BlinkDecorator(Bulb b, BlinkMode mode, double freqHz) : base(b)
        {
            this.mode = mode;
            this.freqHz = freqHz;
        }

        public override string GetDescription()
        {
            return wrappee.GetDescription() + $", Blink={mode}";
        }

        public override double GetPowerW()
        {
            return wrappee.GetPowerW() + 0.5;
        }

        public override double GetPrice()
        {
            return wrappee.GetPrice() + 8.0;
        }

        public override BlinkMode GetBlinkMode()
        {
            return mode;
        }

        public override bool IsOnAtTick(int tick)
        {
            switch (mode)
            {
                case BlinkMode.STEADY:
                    return true;

                case BlinkMode.BLINK:
                    return tick % 2 == 0;

                case BlinkMode.STROBE:
                    return tick % 4 == 0;

                case BlinkMode.FADE:
                    return tick % 3 != 0;

                default:
                    return true;
            }
        }
    }

    public class Garland
    {
        private List<Bulb> bulbs = new List<Bulb>();

        public void AddBulb(Bulb b)
        {
            bulbs.Add(b);
        }

        public List<Bulb> GetBulbs()
        {
            return bulbs;
        }

        public double TotalPowerW()
        {
            double sum = 0;
            foreach (Bulb b in bulbs)
                sum += b.GetPowerW();
            return sum;
        }

        public double TotalPrice()
        {
            double sum = 0;
            foreach (Bulb b in bulbs)
                sum += b.GetPrice();
            return sum;
        }

        public string Describe()
        {
            if (bulbs.Count == 0)
                return "Гірлянда порожня.";

            string result = "";
            for (int i = 0; i < bulbs.Count; i++)
            {
                result += $"{i + 1}. {bulbs[i].GetDescription()}\r\n";
            }

            result += $"\r\nСумарна потужність: {TotalPowerW():0.##} W";
            result += $"\r\nСумарна ціна: {TotalPrice():0.##} грн";

            return result;
        }

        public void Clear()
        {
            bulbs.Clear();
        }
    }
}