using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Windows.Forms;

namespace WindowsFormsApp333
{
    public partial class Form1 : Form
    {
        List<Shape> shapes = new List<Shape>();

        Panel canvas = new Panel();
        ComboBox comboBox1 = new ComboBox();

        Button btnColor = new Button();
        Button btnSave = new Button();
        Button btnClear = new Button();

        Color selectedColor = Color.Red;

        Point startPoint;
        Point currentPoint;

        bool isDrawing = false;

        public Form1()
        {
            InitializeComponent();

            Panel toolbar = new Panel();
            toolbar.Dock = DockStyle.Top;
            toolbar.Height = 60;
            toolbar.BackColor = Color.LightGray;

            Label label1 = new Label();
            label1.Text = "Fiqur:";
            label1.Location = new Point(15, 20);
            label1.AutoSize = true;

            comboBox1.Location = new Point(65, 15);
            comboBox1.Width = 140;
            comboBox1.DropDownStyle =
                ComboBoxStyle.DropDownList;

            comboBox1.Items.AddRange(new string[]
            {
                "Düzbucaqlı",
                "Dairə",
                "Üçbucaq",
                "Xətt"
            });

            comboBox1.SelectedIndex = 0;

            btnColor.Text = "Rəng seç";
            btnColor.Location = new Point(225, 13);
            btnColor.Size = new Size(100, 32);
            btnColor.BackColor = Color.Red;
            btnColor.ForeColor = Color.White;
            btnColor.Click += BtnColor_Click;

            btnSave.Text = "Yadda saxla";
            btnSave.Location = new Point(340, 13);
            btnSave.Size = new Size(110, 32);
            btnSave.Click += BtnSave_Click;

            btnClear.Text = "Təmizlə";
            btnClear.Location = new Point(465, 13);
            btnClear.Size = new Size(90, 32);
            btnClear.Click += BtnClear_Click;

            toolbar.Controls.Add(label1);
            toolbar.Controls.Add(comboBox1);
            toolbar.Controls.Add(btnColor);
            toolbar.Controls.Add(btnSave);
            toolbar.Controls.Add(btnClear);

            canvas.Dock = DockStyle.Fill;
            canvas.BackColor = Color.White;

            canvas.Paint += Canvas_Paint;
            canvas.MouseDown += Canvas_MouseDown;
            canvas.MouseMove += Canvas_MouseMove;
            canvas.MouseUp += Canvas_MouseUp;

            Controls.Add(canvas);
            Controls.Add(toolbar);

            toolbar.BringToFront();
        }

        // Rəng seçimi
        private void BtnColor_Click(object sender, EventArgs e)
        {
            ColorDialog cd = new ColorDialog();

            if (cd.ShowDialog() == DialogResult.OK)
            {
                selectedColor = cd.Color;
                btnColor.BackColor = selectedColor;
            }
        }

        // Siçan basıldıqda
        private void Canvas_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                startPoint = e.Location;
                currentPoint = e.Location;
                isDrawing = true;
            }
        }

        // MouseMove ilə ölçülərin dəyişdirilməsi
        private void Canvas_MouseMove(object sender, MouseEventArgs e)
        {
            if (isDrawing)
            {
                currentPoint = e.Location;
                canvas.Invalidate();
            }
        }

        // Siçan buraxıldıqda
        private void Canvas_MouseUp(object sender, MouseEventArgs e)
        {
            if (isDrawing)
            {
                currentPoint = e.Location;

                Rectangle rect = GetRectangle(
                    startPoint, currentPoint);

                if (rect.Width > 2 || rect.Height > 2)
                {
                    Shape shape = new Shape();

                    shape.Type = comboBox1.SelectedIndex;
                    shape.Bounds = rect;
                    shape.Color = selectedColor;

                    shapes.Add(shape);
                }

                isDrawing = false;
                canvas.Invalidate();
            }
        }

        // Ölçülərin hesablanması
        private Rectangle GetRectangle(Point p1, Point p2)
        {
            return new Rectangle(
                Math.Min(p1.X, p2.X),
                Math.Min(p1.Y, p2.Y),
                Math.Abs(p2.X - p1.X),
                Math.Abs(p2.Y - p1.Y));
        }

        // Fiqurların çəkilməsi
        private void Canvas_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode =
                SmoothingMode.AntiAlias;

            foreach (Shape s in shapes)
            {
                DrawShape(e.Graphics, s);
            }

            if (isDrawing)
            {
                Shape temp = new Shape();

                temp.Type = comboBox1.SelectedIndex;
                temp.Bounds = GetRectangle(
                    startPoint, currentPoint);
                temp.Color = selectedColor;

                using (Pen p = new Pen(selectedColor, 2))
                {
                    p.DashStyle = DashStyle.Dash;
                    DrawShape(e.Graphics, temp, p);
                }
            }
        }

        // Fiqurun növünə uyğun çəkilməsi
        private void DrawShape(
            Graphics g, Shape s, Pen customPen = null)
        {
            using (Pen ownPen = customPen == null
                ? new Pen(s.Color, 3) : null)
            {
                Pen p = customPen ?? ownPen;

                Rectangle r = s.Bounds;

                switch (s.Type)
                {
                    case 0:
                        // Düzbucaqlı
                        g.DrawRectangle(p, r);
                        break;

                    case 1:
                        // Dairə
                        g.DrawEllipse(p, r);
                        break;

                    case 2:
                        // Üçbucaq
                        Point[] points =
                        {
                            new Point(r.Left + r.Width / 2, r.Top),
                            new Point(r.Left, r.Bottom),
                            new Point(r.Right, r.Bottom)
                        };

                        g.DrawPolygon(p, points);
                        break;

                    case 3:
                        // Xətt
                        g.DrawLine(p,
                            r.Left, r.Top,
                            r.Right, r.Bottom);
                        break;
                }
            }
        }

        // Şəklin yadda saxlanılması
        private void BtnSave_Click(object sender, EventArgs e)
        {
            SaveFileDialog sv = new SaveFileDialog();

            sv.Filter =
                "PNG Image|*.png|JPEG Image|*.jpg";

            sv.FileName = "Fiqurlar.png";

            if (sv.ShowDialog() == DialogResult.OK)
            {
                using (Bitmap bmp = new Bitmap(
                    canvas.Width, canvas.Height))
                {
                    using (Graphics g = Graphics.FromImage(bmp))
                    {
                        g.Clear(Color.White);

                        g.SmoothingMode =
                            SmoothingMode.AntiAlias;

                        foreach (Shape s in shapes)
                        {
                            DrawShape(g, s);
                        }
                    }

                    ImageFormat format =
                        sv.FilterIndex == 2
                        ? ImageFormat.Jpeg
                        : ImageFormat.Png;

                    bmp.Save(sv.FileName, format);
                }

                MessageBox.Show(
                    "Şəkil yadda saxlanıldı!",
                    "Məlumat",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        // Sahənin təmizlənməsi
        private void BtnClear_Click(object sender, EventArgs e)
        {
            shapes.Clear();
            canvas.Invalidate();
        }

        // Fiqur haqqında məlumatlar
        class Shape
        {
            public int Type;
            public Rectangle Bounds;
            public Color Color;
        }
    }
}