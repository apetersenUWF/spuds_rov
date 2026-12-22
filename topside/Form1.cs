using System;
using System.Windows.Forms;
using Vortice.XInput;

namespace ROV_CONTROLLER1
{
    public partial class rov_ui : Form
    {
        string pi_ip = "192.168.10.2";
        string laptop_ip = "192.168.10.1";
        string video_stream_port = "8889";
        string stream_name = "spuds_cam";
        // The Pi's address, MediaMTX's WebRTC port, and the stream name
        private const string VideoUrl = "http://192.168.10.2:8889/spuds_cam";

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
                return;
            }

            controlla.Text = "Controller Connected";

            Gamepad pad = state.Gamepad;

            // Triggers: 0 to 255
            float leftTrigger = pad.LeftTrigger / 255f;
            float rightTrigger = pad.RightTrigger / 255f;

            //bumpers
            bool leftBumper = pad.Buttons.HasFlag(GamepadButtons.LeftShoulder);
            bool rightBumper = pad.Buttons.HasFlag(GamepadButtons.RightShoulder);

            // Sticks: -32768 to 32767, scaled to -1 to 1
            float leftX = Stick(pad.LeftThumbX, Gamepad.LeftThumbDeadZone);
            float leftY = Stick(pad.LeftThumbY, Gamepad.LeftThumbDeadZone);
            float rightX = Stick(pad.RightThumbX, Gamepad.RightThumbDeadZone);
            float rightY = Stick(pad.RightThumbY, Gamepad.RightThumbDeadZone);

            // Buttons: A, B, X, Y, DPadUp, ...
            bool aPressed = pad.Buttons.HasFlag(GamepadButtons.A);
            bool bPressed = pad.Buttons.HasFlag(GamepadButtons.B);
            bool xPressed = pad.Buttons.HasFlag(GamepadButtons.X);
            bool yPressed = pad.Buttons.HasFlag(GamepadButtons.Y);

            left_trigger.Text = $"{leftTrigger:F2}";
            right_trigger.Text = $"{rightTrigger:F2}";
            left_bumper.Text = $"{leftBumper}";
            right_bumper.Text = $"{rightBumper}";

            a.Text = $"{aPressed}";
            b.Text = $"{bPressed}";
            x.Text = $"{xPressed}";
            y.Text = $"{yPressed}";

            left_stick_y.Text = $"{leftY:F2}";
            left_stick_x.Text = $"{leftX:F2}";
            right_stick_y.Text = $"{rightY:F2}";
            right_stick_x.Text = $"{rightX:F2}";
        }
        private static float Stick(short raw, short deadZone)
        {
            float v = raw;
            if (Math.Abs(v) < deadZone) return 0f;
            float scaled = (Math.Abs(v) - deadZone) / (32767f - deadZone);
            return Math.Sign(v) * Math.Min(scaled, 1f);
        }
    }
}