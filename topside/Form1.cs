using System;
using System.Net.Sockets;
using System.Text;
using System.Windows.Forms;
using Vortice.XInput;

namespace ROV_CONTROLLER1
{
    struct ButtonStates
    {
        public float leftTrigger;
        public float rightTrigger;
        public bool leftBumper;
        public bool rightBumper;
        public bool aPressed;
        public bool bPressed;
        public bool xPressed;
        public bool yPressed;
        public bool DPadUp;
        public bool DPadDown;
        public bool DPadLeft;
        public bool DPadRight;
        public bool Start;
        public bool Back;
        public float leftX;
        public float leftY;
        public float rightX;
        public float rightY;
    }
    public partial class rov_ui : Form
    {
        /*
         * 
         * video view settings
         */
        string pi_ip = "192.168.10.2";
        string laptop_ip = "192.168.10.1";
        string video_stream_port = "8889";
        string stream_name = "spuds_cam";
        // The Pi's address, MediaMTX's WebRTC port, and the stream name
        private const string VideoUrl = "http://192.168.10.2:8889/spuds_cam";
        /*
         * 
         */

        /*
         * 
         * Button command settings
         * 
         */

        ButtonStates s;
        private const int CommandPort = 5005;
        private readonly UdpClient udp = new UdpClient();

        /*
         * 
         */
        public rov_ui()
        {
            InitializeComponent();
            Load += rov_ui_load;
        }

        private async void rov_ui_load(object sender, EventArgs e)
        {
            await ROV_Cam.EnsureCoreWebView2Async();   // start the embedded browser engine
            ROV_Cam.Source = new Uri(VideoUrl);         // open the WebRTC viewer page
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (!XInput.GetState(0, out State state))
            {
                controlla.Text = "Controller Disconnected";
                s = default;      // everything back to 0 / false
                return;
            }
            else
            {
                controlla.Text = "Controller Connected";

                updateControllerStates(state.Gamepad);
            }
            updateControllerDisplay();
            sendCommands();
        }
        private static float Stick(short raw, short deadZone)
        {
            float v = raw;
            if (Math.Abs(v) < deadZone) return 0f;
            float scaled = (Math.Abs(v) - deadZone) / (32767f - deadZone);
            return Math.Sign(v) * Math.Min(scaled, 1f);
        }
        private void updateControllerStates(Gamepad pad)
        {
            // Triggers: 0 to 255
            s.leftTrigger = pad.LeftTrigger / 255f;
            s.rightTrigger = pad.RightTrigger / 255f;

            //bumpers
            s.leftBumper = pad.Buttons.HasFlag(GamepadButtons.LeftShoulder);
            s.rightBumper = pad.Buttons.HasFlag(GamepadButtons.RightShoulder);

            // Sticks: -32768 to 32767, scaled to -1 to 1
            s.leftX = Stick(pad.LeftThumbX, Gamepad.LeftThumbDeadZone);
            s.leftY = Stick(pad.LeftThumbY, Gamepad.LeftThumbDeadZone);
            s.rightX = Stick(pad.RightThumbX, Gamepad.RightThumbDeadZone);
            s.rightY = Stick(pad.RightThumbY, Gamepad.RightThumbDeadZone);

            // Buttons: A, B, X, Y, DPadUp, ...
            s.aPressed = pad.Buttons.HasFlag(GamepadButtons.A);
            s.bPressed = pad.Buttons.HasFlag(GamepadButtons.B);
            s.xPressed = pad.Buttons.HasFlag(GamepadButtons.X);
            s.yPressed = pad.Buttons.HasFlag(GamepadButtons.Y);

            //DPad: Up, Down, Left, Right
            s.DPadUp = pad.Buttons.HasFlag(GamepadButtons.DPadUp);
            s.DPadDown = pad.Buttons.HasFlag(GamepadButtons.DPadDown);
            s.DPadLeft = pad.Buttons.HasFlag(GamepadButtons.DPadLeft);
            s.DPadRight = pad.Buttons.HasFlag(GamepadButtons.DPadRight);

            s.Start = pad.Buttons.HasFlag(GamepadButtons.Start);
            s.Back = pad.Buttons.HasFlag(GamepadButtons.Back);
        }
        private void updateControllerDisplay()
        {
            left_trigger.Text = $"{s.leftTrigger:F2}";
            right_trigger.Text = $"{s.rightTrigger:F2}";
            left_bumper.Text = $"{s.leftBumper}";
            right_bumper.Text = $"{s.rightBumper}";

            a.Text = $"{s.aPressed}";
            b.Text = $"{s.bPressed}";
            x.Text = $"{s.xPressed}";
            y.Text = $"{s.yPressed}";

            left_stick_y.Text = $"{s.leftY:F2}";
            left_stick_x.Text = $"{s.leftX:F2}";
            right_stick_y.Text = $"{s.rightY:F2}";
            right_stick_x.Text = $"{s.rightX:F2}";
        }
        private void sendCommands()
        {
            // Build the message
            // leftStickX,leftStickY,rightStickX,rightStickY,leftTrigger,rightTrigger,leftBumper,rightBumper,a,b,x,y
            string message =
                $"{s.leftX:F3},{s.leftY:F3},{s.rightX:F3},{s.rightY:F3}," +
                $"{s.leftTrigger:F2},{s.rightTrigger:F2}," +
                $"{(s.leftBumper ? 1 : 0)},{(s.rightBumper ? 1 : 0)}," +
                $"{(s.aPressed ? 1 : 0)},{(s.bPressed ? 1 : 0)}," +
                $"{(s.xPressed ? 1 : 0)},{(s.yPressed ? 1 : 0)}";

            // turn the text into bytes
            byte[] data = Encoding.ASCII.GetBytes(message);
            try
            {
                udp.Send(data, data.Length, pi_ip, CommandPort); //send the message to the ip and port 
            }
            catch (SocketException)
            {
                
            }
        }
    }
}