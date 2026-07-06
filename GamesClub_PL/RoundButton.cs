using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Text;
using System.Windows.Forms;

namespace GamesClub
{
    public partial class RoundButton : Button
    {
        // متغير لتحديد نصف قطر الزاوية (كلما زاد الرقم، زاد الاستدارة)
        private int _radius = 20;
        [DefaultValue(true)]
        public int Radius
        {
            get { return _radius; }
            set { _radius = value; this.Invalidate(); }
        }

        public RoundButton()
        {
            InitializeComponent();
        }

        protected override void OnPaint(PaintEventArgs pe)
        {
            base.OnPaint(pe);

            // رسم الشكل الدائري
            GraphicsPath path = new GraphicsPath();
            int diameter = _radius * 2;
            Rectangle rect = new Rectangle(0, 0, this.Width, this.Height);
            path.AddArc(rect.X, rect.Y, diameter, diameter, 180, 90);
            path.AddArc(rect.Width - diameter, rect.Y, diameter, diameter, 270, 90);
            path.AddArc(rect.Width - diameter, rect.Height - diameter, diameter, diameter, 0, 90);
            path.AddArc(rect.X, rect.Height - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();

            // تعيين المنطقة
            this.Region = new Region(path);

            // رسم النص
            TextRenderer.DrawText(pe.Graphics, this.Text, this.Font, rect, this.ForeColor);
        }
    }
}
