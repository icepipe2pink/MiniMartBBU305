using System;
using System.Drawing;
using System.Windows.Forms;

namespace MiniMartBBU305
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void saleToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Pass your custom background color, and Color.White for the text
            menuStrip1.Renderer = new CustomMenuRenderer(Color.Crimson, Color.White);
        }

        private void dashboardToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
    }

    public class CustomMenuRenderer : ToolStripProfessionalRenderer
    {
        private Color _selectedBgColor;
        private Color _selectedTextColor;

        // Constructor lets you easily pass whatever colors you want
        public CustomMenuRenderer(Color selectedBg, Color selectedText)
        {
            _selectedBgColor = selectedBg;
            _selectedTextColor = selectedText;
        }

        // 1. Changes the background color of the selected menu item
        protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
        {
            if (e.Item.Selected)
            {
                Rectangle rect = new Rectangle(Point.Empty, e.Item.Size);
                using (SolidBrush brush = new SolidBrush(_selectedBgColor))
                {
                    e.Graphics.FillRectangle(brush, rect);
                }
            }
            else
            {
                // Keeps your design's light blue color when not selected
                base.OnRenderMenuItemBackground(e);
            }
        }

        // 2. Changes the text color of the selected menu item
        protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
        {
            if (e.Item.Selected)
            {
                e.TextColor = _selectedTextColor;
            }
            else
            {
                e.TextColor = e.Item.ForeColor; // Keeps your standard black text
            }
            base.OnRenderItemText(e);
        }
    }
}
