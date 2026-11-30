using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Win32;

namespace highlight_recolour
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        public Color selectedColor;
        string Path = @"Control Panel\Colors";
        string Hilight = "Hilight";
        string HotTrackingColor = "HotTrackingColor";
        string rgbHilight, rgbHotTrackingColor;
        byte Red, Blue, Green;
        private void colorWheel1_ColorChanged(object sender, EventArgs e)
        {

            selectedColor = colorWheel1.Color;

            textBox1.Text = selectedColor.R.ToString();
            textBox2.Text = selectedColor.G.ToString();
            textBox3.Text = selectedColor.B.ToString();

            panel1.BackColor = selectedColor;

            byte Red = byte.Parse(textBox1.Text);
            byte Green = byte.Parse(textBox2.Text);
            byte Blue = byte.Parse(textBox3.Text);

            Red = (byte)(Red + (255 - Red) * 0.35);
            Green = (byte)(Green + (255 - Green) * 0.35);
            Blue = (byte)(Blue + (255 - Blue) * 0.35);

            Color modColor = Color.FromArgb(Red, Green, Blue);

            panel2.BackColor = modColor;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Red = byte.Parse(textBox1.Text);
            Green = byte.Parse(textBox2.Text);
            Blue = byte.Parse(textBox3.Text);

            Red = (byte)(Red + (255 - Red) * 0.35);
            Green = (byte)(Green + (255 - Green) * 0.35);
            Blue = (byte)(Blue + (255 - Blue) * 0.35);

            rgbHilight = $"{Red} {Green} {Blue}";
            rgbHotTrackingColor = $"{selectedColor.R} {selectedColor.G} {selectedColor.B}";

            using (RegistryKey key = Registry.CurrentUser.OpenSubKey(Path, true))
            {
                key.SetValue(Hilight, rgbHilight, RegistryValueKind.String);
                key.SetValue(HotTrackingColor, rgbHotTrackingColor, RegistryValueKind.String);
            }
            {
                DialogResult result = MessageBox.Show(
                    "To confirm the changes, you must restart your computer.",
                    "Notification",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (result == DialogResult.Yes)
                {
                    Process.Start("shutdown", "/r /t 0");
                }
                else
                {
                    Application.Exit();
                }
            }
        }
        private void button2_Click(object sender, EventArgs e)
        {
            string standartHilight = "0 120 215";
            string standartHotTrackingColor = "0 120 215";
            using (RegistryKey key = Registry.CurrentUser.OpenSubKey(Path, true))
            {
                key.SetValue(Hilight, standartHilight, RegistryValueKind.String);
                key.SetValue(HotTrackingColor, standartHotTrackingColor, RegistryValueKind.String);
            }
            {
                DialogResult result = MessageBox.Show(
                    "To confirm the changes, you must restart your computer.",
                    "Notification",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (result == DialogResult.Yes)
                {
                    Process.Start("shutdown", "/r /t 0");
                }
                else
                {
                    Application.Exit();
                }
            }
        }
    }
}