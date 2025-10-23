using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Diagnostics;
using System.Security.Policy;
using System.Runtime.CompilerServices;

namespace ViewNotif
{
    public partial class AlertWindow : Form
    {
        private readonly int _viewNumber;
        public AlertWindow(int viewnumber, long timestamp)
        {

            InitializeComponent();
            _viewNumber = viewnumber;
            DateTime dt = UnixTimeStampToDateTime(timestamp);
            label5.Text = $"{dt:yyyy-MM-dd hh:mm:ss tt}";
            SetDatePlaceholder(timestamp);
            ViewPlaceholder.Text = viewnumber.ToString();

        }

        private void AlertWindow_FormClosing(object sender, FormClosingEventArgs e)
        {
        }

        private void SetDatePlaceholder(long timestamp)
        {
            DateTime dt = UnixTimeStampToDateTime(timestamp);
            label6.Text += $"{dt:MMMM dd, yyyy h:mm tt}";
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Process.Start("https://www.gaq9.com");
        }

        private DateTime UnixTimeStampToDateTime(long unixTimeStamp)
        {
            DateTime epoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);

            return epoch.AddMilliseconds(unixTimeStamp).ToLocalTime();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Process.Start("https://gaq9.com/view?recording=" + _viewNumber);
        }

        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Process.Start("https://viewbsp.horo.stream");
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Process.Start("https://gaq9.com/view?recording=" + _viewNumber + "&processed=true");
        }

        private void AlertWindow_Load(object sender, EventArgs e)
        {
            this.TopMost = true;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Process.Start("https://viewbsp.horo.stream");
        }
    }
}
