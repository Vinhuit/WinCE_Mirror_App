using System;
using System.Drawing;
using System.Windows.Forms;
using System.Net;
using System.IO;
using System.Threading;

namespace MJPEGViewer
{
    public class MainForm : Form
    {
        private PictureBox pictureBox;
        private string streamUrl = "http://192.168.42.129:8080/stream.mjpeg"; // Default RNDIS IP
        private Thread streamingThread;
        private bool isRunning = false;

        public MainForm()
        {
            this.Text = "UniversalMirror Client";
            this.Menu = new MainMenu(); // Hides the top bar mostly
            this.WindowState = FormWindowState.Maximized;
            this.MinimizeBox = false;
            this.MaximizeBox = false;

            pictureBox = new PictureBox();
            pictureBox.Dock = DockStyle.Fill;
            pictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox.BackColor = Color.Black;
            this.Controls.Add(pictureBox);

            // Start streaming automatically
            StartStreaming();
        }

        private void StartStreaming()
        {
            isRunning = true;
            streamingThread = new Thread(new ThreadStart(ReadMJPEGStream));
            streamingThread.IsBackground = true;
            streamingThread.Start();
        }

        private void ReadMJPEGStream()
        {
            HttpWebRequest req = null;
            WebResponse resp = null;
            Stream stream = null;
            BinaryReader reader = null;

            try
            {
                req = (HttpWebRequest)WebRequest.Create(streamUrl);
                req.Timeout = 5000;
                resp = req.GetResponse();
                stream = resp.GetResponseStream();
                
                // MJPEG Parsing Logic
                // Boundry usually starts with --
                // We assume the stream sends Content-Length or just pure JPEG bytes between boundaries
                
                byte[] buffer = new byte[1024 * 1024]; // 1MB buffer
                int requestPos = 0;

                while (isRunning)
                {
                    // Basic polling for JPEG headers: 0xFF, 0xD8 (Start) ... 0xFF, 0xD9 (End)
                    // This is a naive but fast implementation for parsing
                    
                    int b = stream.ReadByte();
                    if (b == -1) break;

                    buffer[requestPos++] = (byte)b;
                    
                    // Check for JPEG End Marker (FF D9)
                    if (requestPos >= 2 && buffer[requestPos - 2] == 0xFF && buffer[requestPos - 1] == 0xD9)
                    {
                        // Potential JPEG found. Scan backwards for Start Marker (FF D8)
                        for (int i = 0; i < requestPos - 1; i++)
                        {
                            if (buffer[i] == 0xFF && buffer[i + 1] == 0xD8)
                            {
                                // Extracts the image
                                int len = requestPos - i;
                                byte[] imgData = new byte[len];
                                Array.Copy(buffer, i, imgData, 0, len);
                                
                                UpdateImage(imgData);
                                
                                // Reset parsing
                                requestPos = 0;
                                break;
                            }
                        }
                        
                        // Failsafe for buffer overflow if no image found
                        if (requestPos > 500000) requestPos = 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Connection Lost: " + ex.Message);
            }
            finally
            {
               if(reader != null) reader.Close();
               if(stream != null) stream.Close();
               if(resp != null) resp.Close();
            }
        }

        private void UpdateImage(byte[] data)
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new Action<byte[]>(UpdateImage), new object[] { data });
            }
            else
            {
                try
                {
                    using (MemoryStream ms = new MemoryStream(data))
                    {
                        Image bmp = new Bitmap(ms);
                        if (pictureBox.Image != null) pictureBox.Image.Dispose();
                        pictureBox.Image = bmp;
                    }
                }
                catch { /* Ignore bad frames */ }
            }
        }

        protected override void OnClosed(EventArgs e)
        {
            isRunning = false;
            base.OnClosed(e);
        }

        static void Main()
        {
            Application.Run(new MainForm());
        }
    }
}
