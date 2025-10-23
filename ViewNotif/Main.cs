using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using WebSocketSharp;
using Newtonsoft.Json;
using System.Threading.Tasks;
using NAudio.Wave;
using Microsoft.VisualBasic;
using System.Net;
using System.Diagnostics;
using System.IO;

namespace ViewNotif
{
    public partial class Main : Form
    {
        // Base structure (for reading type first)
        public class WebSocketBase
        {
            public string type { get; set; }
        }

        // Generic WebSocket message structure
        public class WebSocketMessage<T>
        {
            public string type { get; set; }
            public T data { get; set; }
        }

        // Data classes
        public class ConnectedData
        {
            public string message { get; set; }
        }

        public class NewViewData
        {
            public int id { get; set; }
            public long timestamp { get; set; }
        }

        private WebSocket _webSocket;

        public Main()
        {
            InitializeComponent();
            ConnectGACK();
        }

        private void WriteLog(string log)
        {
            if (richTextBox1.InvokeRequired)
            {
                richTextBox1.Invoke(new Action<string>(WriteLog), new object[] { log });
            }
            else
            {
                richTextBox1.AppendText(log + "\n");
            }
        }

        private void ParseMessage(string @wsmessage)
        {
            var baseMessage = JsonConvert.DeserializeObject<WebSocketBase>(wsmessage);
            if (baseMessage.type == "NEW_VIEW")
            {

                var view = JsonConvert.DeserializeObject<WebSocketMessage<NewViewData>>(wsmessage);
                long timestamp = view.data.timestamp;
                DateTime dt = UnixTimeStampToDateTime(timestamp);
                ViewAlertSound(view.data.id, timestamp);
            }
            else if (baseMessage.type == "CONNECTED")
            {
                var connectedMsg = JsonConvert.DeserializeObject<WebSocketMessage<ConnectedData>>(wsmessage);
                ConnectionStatus(connectedMsg.data.message);
            }

        }

        private void ConnectionStatus(string message)
        {
            WriteLog(message);
            toolStripStatusLabel1.Text = message;
        }

        private Task ConnectGACK()
        {
            if (_webSocket != null && _webSocket.ReadyState != WebSocketState.Closed)
            {
                return Task.CompletedTask;
            }

            ConnectionStatus("Connecting to GAQ9 View");

            _webSocket = new WebSocket("wss://view.gaq9.com");

            _webSocket.OnMessage += (sender, e) =>
                ParseMessage(e.Data);

            _webSocket.OnOpen += (sender, e) =>
                ConnectionStatus("Connected to GAQ9");

            _webSocket.OnClose += (sender, e) =>
                ConnectionStatus("Connection to GAQ9 closed.");


            _webSocket.ConnectAsync();

            return Task.CompletedTask;
        }

        private void ViewAlertSound(int viewnumber, long timestamp)
        {
            FileStream wav_file_stream = File.OpenRead("Audio/alert.wav");

            // Reset the stream to the beginning
            wav_file_stream.Seek(0, SeekOrigin.Begin);

            WaveStream ws_raw = new WaveFileReader(wav_file_stream);
            ws_raw = WaveFormatConversionStream.CreatePcmStream(ws_raw);
            WaveOut output = new WaveOut();
            output.Init(ws_raw);
            output.Play();
            DateTime dt = UnixTimeStampToDateTime(timestamp);
            notifyIcon1.BalloonTipTitle = "New View Rendered";
            notifyIcon1.BalloonTipText = $"A new view has been rendered on {dt:MMMM dd, yyyy h:mm tt}";
            notifyIcon1.BalloonTipIcon = ToolTipIcon.Warning;
            AlertWindow alertform = new AlertWindow(viewnumber, timestamp);
            notifyIcon1.ShowBalloonTip(30000);
            WriteLog($"New view: view{viewnumber} rendered at {dt:yyyy-MM-dd hh:mm:ss tt}");
            alertform.ShowDialog();
        }

        private DateTime UnixTimeStampToDateTime(long unixTimeStamp)
        {
            DateTime epoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);

            return epoch.AddMilliseconds(unixTimeStamp).ToLocalTime();
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if ((Control.ModifierKeys & Keys.Control) == Keys.Control)
            {
                MessageBox.Show("Greetz to these wonderful people:\n Toaleken\nWeej\nthe clown\njoey\nlucas\nmack\ngarfield\nbackup (nessecary for notiview to function)\naruzaniac\nI love all love the lopers");
            } else
            {
                About aboutform = new About();
                aboutform.ShowDialog();
            }

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            _webSocket.Ping();
            System.Console.WriteLine("ping!");
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _webSocket.Close();
            this.Close();
        }

        private void testAlertToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ViewAlertSound(240, 1239949040);
        }

        private void form2ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            About aboutform = new About();
            aboutform.ShowDialog();
        }

        private void form3ToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        public static HttpStatusCode GetResponseStatusCode(string url)
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
            request.Method = "GET";

            try
            {
                using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
                {
                    return response.StatusCode;
                }
            }
            catch (WebException ex)
            {
                if (ex.Response is HttpWebResponse errorResponse)
                {
                    return errorResponse.StatusCode;
                }
                throw;
            }
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Process.Start("https://www.gaq9.com");
        }

        private void Main_Load(object sender, EventArgs e)
        {


            notifyIcon1.Text = "NotiView";
            notifyIcon1.Visible = true;
        }

        private void Main_SizeChanged(object sender, EventArgs e)
        {
            if (this.WindowState == FormWindowState.Minimized)
            {
                notifyIcon1.Visible = true;
                this.Hide();
                notifyIcon1.BalloonTipTitle = "NotiView";
                notifyIcon1.BalloonTipText = "This app is still running in the background ready to remind on new view. " +
                    "\nYou can still find it in the tray icon";
                notifyIcon1.BalloonTipIcon = ToolTipIcon.Info;
                notifyIcon1.ShowBalloonTip(30000);
            }
        }

        private void notifyIcon1_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            this.Show();
            this.WindowState = FormWindowState.Normal;
            notifyIcon1.Visible = false;
        }

        private void exitToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            notifyIcon1.Visible = false; // Hide the icon before exiting
            Application.Exit();
        }

        private void notifyIcon1_Click(object sender, EventArgs e)
        {
            this.Show();
            this.WindowState = FormWindowState.Normal;
            notifyIcon1.Visible = false;
        }

        private void testAlertMinimizedToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Process.Start("https://viewbsp.horo.stream");
        }

        private void reconnectToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ConnectGACK();
        }

        private void exitToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            _webSocket.Close();
            this.Close();
        }

        private void aboutToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            if ((Control.ModifierKeys & Keys.Control) == Keys.Control)
            {
                MessageBox.Show("Greetz to these wonderful people:\n Toaleken\nWeej\nthe clown\njoey\nlucas\nmack\ngarfield\nbackup (nessecary for notiview to function)\naruzaniac\nI love all love the lopers");
            }
            else
            {
                About aboutform = new About();
                aboutform.ShowDialog();
            }

        }

        private void testAlertToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            ViewAlertSound(240, 1239949040);
        }

        private void aboutToolStripMenuItem1_Click(object sender, EventArgs e)
        {
                About aboutform = new About();
                aboutform.ShowDialog();

        }

        private void viewAlertToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string userInput = Interaction.InputBox("Enter your view number:", "View Number");

            if (!string.IsNullOrEmpty(userInput) && int.TryParse(userInput, out int viewnumber))
            {
                if (viewnumber < 100)
                {
                    string mp4Url = "https://viewbsp.horo.stream/view/frames/view0" + viewnumber + "/view0" + viewnumber + ".mp4";
                    HttpStatusCode statusCode = GetResponseStatusCode(mp4Url);
                    if (statusCode == HttpStatusCode.NotFound)
                    {
                        MessageBox.Show("Not a valid view number", "Invalid Index", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    else
                    {
                        ViewAlertSound(viewnumber, 1729270204);
                    }
                }

                else if (viewnumber >= 100)
                {
                    string mp4Url = "https://viewbsp.horo.stream/view/frames/view" + viewnumber + "/view" + viewnumber + ".mp4";
                    HttpStatusCode statusCode = GetResponseStatusCode(mp4Url);
                    if (statusCode == HttpStatusCode.NotFound)
                    {
                        MessageBox.Show("Not a valid view number", "Invalid Index", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    else
                    {
                        ViewAlertSound(viewnumber, 1729270204);
                    }
                }

            }
        }

        private void testAlertMinimizedToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            string userInput = Interaction.InputBox("Enter your view number:", "View Number");

            if (!string.IsNullOrEmpty(userInput) && int.TryParse(userInput, out int viewnumber))
            {
                if (viewnumber < 100)
                {
                    string mp4Url = "https://viewbsp.horo.stream/view/frames/view0" + viewnumber + "/view0" + viewnumber + ".mp4";
                    HttpStatusCode statusCode = GetResponseStatusCode(mp4Url);
                    if (statusCode == HttpStatusCode.NotFound)
                    {
                        MessageBox.Show("Not a valid view number", "Invalid Index", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    else
                    {
                        this.WindowState = FormWindowState.Minimized;
                        Thread.Sleep(1000);
                        notifyIcon1.Visible = true;
                        this.Hide();
                        notifyIcon1.BalloonTipTitle = "NotiView";
                        notifyIcon1.BalloonTipText = "This app is still running in the background ready to remind on new view. " +
                            "\nYou can still find it in the tray icon";
                        notifyIcon1.BalloonTipIcon = ToolTipIcon.Info;
                        notifyIcon1.ShowBalloonTip(30000);
                        Thread.Sleep(2000);
                        ViewAlertSound(viewnumber, 1729270204);
                    }
                }

                else if (viewnumber >= 100)
                {
                    string mp4Url = "https://viewbsp.horo.stream/view/frames/view" + viewnumber + "/view" + viewnumber + ".mp4";
                    HttpStatusCode statusCode = GetResponseStatusCode(mp4Url);
                    if (statusCode == HttpStatusCode.NotFound)
                    {
                        MessageBox.Show("Not a valid view number", "Invalid Index", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    else
                    {
                        this.WindowState = FormWindowState.Minimized;
                        Thread.Sleep(1000);
                        notifyIcon1.Visible = true;
                        this.Hide();
                        notifyIcon1.BalloonTipTitle = "NotiView";
                        notifyIcon1.BalloonTipText = "This app is still running in the background ready to remind on new view. " +
                            "\nYou can still find it in the tray icon";
                        notifyIcon1.BalloonTipIcon = ToolTipIcon.Info;
                        notifyIcon1.ShowBalloonTip(30000);
                        Thread.Sleep(2000);
                        ViewAlertSound(viewnumber, 1729270204);
                    }
                }

            }
        }

        private void reconnectToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            ConnectGACK();
        }
    }
}
