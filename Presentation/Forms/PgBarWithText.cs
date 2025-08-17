using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Globus.Docs.UniversalReports.Presentation.Forms
{
    public class PgBarWithText : ProgressBar
    {
        public PgBarWithText() : base()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }

        public string Text;

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.FillRectangle(new SolidBrush(BackColor), new Rectangle(0, 0, Width, Height)); //Задний фон
            e.Graphics.FillRectangle(new SolidBrush(Color.LightGreen), new Rectangle(0, 0, Value * Width / Maximum, Height)); //Прогресс
            e.Graphics.DrawRectangle(new Pen(Color.Black, 1), new Rectangle(0, 0, Width - 2, Height - 2)); //Граница
            Rectangle rectangleText = new Rectangle(ClientRectangle.X + ClientRectangle.Width / 3, ClientRectangle.Y + 4, ClientRectangle.Width, ClientRectangle.Height);
            e.Graphics.DrawString(Text, Font, new SolidBrush(Color.Black), rectangleText); //Текст
        }
    }
}
