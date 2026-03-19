using System;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;

namespace LAB8
{
    public partial class Form1 : Form
    {
        private Garland garland = new Garland();
        private int tick = 0;

        public Form1()
        {
            InitializeComponent();

            comboBoxBaseColor.SelectedIndex = 0;
            comboBoxDecorColor.SelectedIndex = 0;
            comboBoxShape.SelectedIndex = 0;
            comboBoxBlink.SelectedIndex = 0;

            timer1.Interval = 400;
            timer1.Start();
        }

        private void btnAddBulb_Click(object sender, EventArgs e)
        {
            Bulb bulb = new BasicBulb(
                comboBoxBaseColor.SelectedItem.ToString(),
                5.0,
                20.0
            );

            if (checkBoxColor.Checked)
            {
                bulb = new ColorDecorator(
                    bulb,
                    comboBoxDecorColor.SelectedItem.ToString()
                );
            }

            if (checkBoxShape.Checked)
            {
                bulb = new ShapeDecorator(
                    bulb,
                    (Shape)Enum.Parse(typeof(Shape), comboBoxShape.SelectedItem.ToString())
                );
            }

            if (checkBoxBlink.Checked)
            {
                bulb = new BlinkDecorator(
                    bulb,
                    (BlinkMode)Enum.Parse(typeof(BlinkMode), comboBoxBlink.SelectedItem.ToString()),
                    1.0
                );
            }

            garland.AddBulb(bulb);
            UpdateInfo();
            panelDraw.Invalidate();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            garland.Clear();
            UpdateInfo();
            panelDraw.Invalidate();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            tick++;
            panelDraw.Invalidate();
        }

        private void panelDraw_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Color.White);

            var bulbs = garland.GetBulbs();
            if (bulbs.Count == 0)
                return;

            int startX = 25;
            int y = 100;
            int spacing = 80;

            using (Pen wirePen = new Pen(Color.DarkGreen, 3))
            {
                g.DrawLine(wirePen, startX, 35, startX + (bulbs.Count - 1) * spacing + 30, 35);

                for (int i = 0; i < bulbs.Count; i++)
                {
                    int x = startX + i * spacing;
                    g.DrawLine(wirePen, x + 20, 35, x + 20, 60);

                    Rectangle rect = new Rectangle(x, y - 30, 40, 40);
                    bulbs[i].Draw(g, rect, tick);
                }
            }
        }

        private void UpdateInfo()
        {
            textBoxInfo.Text = garland.Describe();
            labelPower.Text = $"Потужність: {garland.TotalPowerW():0.##} W";
            labelPrice.Text = $"Ціна: {garland.TotalPrice():0.##} грн";
        }
    }
}