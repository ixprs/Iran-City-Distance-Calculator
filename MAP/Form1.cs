using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Windows.Forms;

namespace MAP
{
    public partial class Form1 : Form
    {
        private City firstCity;
        private Point firstPoint;
        private Point secondPoint;
        private bool hasFirstSelection;
        private bool hasCompletedRoute;
        private string distanceText = string.Empty;

        public Form1()
        {
            InitializeComponent();
            DoubleBuffered = true;

            // Keep the map and its city labels aligned at the designed size.
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            BackgroundImageLayout = ImageLayout.Zoom;
        }

        private void CityLinkLabel_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            LinkLabel selectedLabel = sender as LinkLabel;
            if (selectedLabel == null)
                return;

            City selectedCity = CityDatabase.GetCity(selectedLabel.Text);
            if (selectedCity == null)
            {
                MessageBox.Show("The selected city was not found in the city database.",
                    "City not found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Point selectedPoint = new Point(
                selectedLabel.Left + selectedLabel.Width / 2,
                selectedLabel.Bottom + 3);

            if (!hasFirstSelection)
            {
                // Starting a new pair clears the previous route.
                firstCity = selectedCity;
                firstPoint = selectedPoint;
                hasFirstSelection = true;
                hasCompletedRoute = false;
                distanceText = string.Empty;
            }
            else
            {
                secondPoint = selectedPoint;
                double distance = Distance.Calcu(firstCity.Loc, selectedCity.Loc);
                distanceText = distance.ToString("N2", CultureInfo.InvariantCulture) + " km";
                hasCompletedRoute = true;
                hasFirstSelection = false;
                firstCity = null;
            }

            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            using (Pen routePen = new Pen(Color.Blue, 2.0f))
            using (Font distanceFont = new Font("Tahoma", 10.0f, FontStyle.Bold))
            using (Brush textBrush = new SolidBrush(Color.Black))
            {
                if (hasCompletedRoute)
                {
                    Point controlPoint = new Point(
                        (firstPoint.X + secondPoint.X) / 2,
                        (firstPoint.Y + secondPoint.Y) / 2 - 50);

                    e.Graphics.DrawBezier(routePen, firstPoint, controlPoint,
                        controlPoint, secondPoint);
                    DrawCityMarker(e.Graphics, firstPoint);
                    DrawCityMarker(e.Graphics, secondPoint);

                    SizeF textSize = e.Graphics.MeasureString(distanceText, distanceFont);
                    PointF textPosition = new PointF(
                        (firstPoint.X + secondPoint.X - textSize.Width) / 2.0f,
                        (firstPoint.Y + secondPoint.Y) / 2.0f - 28.0f);
                    e.Graphics.DrawString(distanceText, distanceFont, textBrush, textPosition);
                }
                else if (hasFirstSelection)
                {
                    DrawCityMarker(e.Graphics, firstPoint);
                }
            }
        }

        private static void DrawCityMarker(Graphics graphics, Point point)
        {
            const int markerSize = 8;
            graphics.FillEllipse(Brushes.Black,
                point.X - markerSize / 2,
                point.Y - markerSize / 2,
                markerSize,
                markerSize);
        }
    }
}
