using System.Drawing;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace dip
{
    partial class Main_window
    {
        // настройка прокрутки Debug_console и Line_numbering
        [DllImport("user32.dll")]
        static extern int SetScrollPos(IntPtr hWnd, int nBar, int nPos, bool bRedraw);
        [DllImport("user32.dll")]
        public static extern int GetScrollPos(IntPtr hwnd, int nBar);
        [DllImport("User32.Dll", EntryPoint = "PostMessageA")]
        static extern bool PostMessage(IntPtr hWnd, uint msg, int wParam, int lParam);
        private void Scrolling_setting(object sender, EventArgs e)
        {
            Line_numbering.Text = "";
            string[] Сode_strs = Сode.Text.Split("\n");
            for (int i = 1; i <= Сode_strs.Length; i++)
                Line_numbering.Text += i + ":\n";
            SetScrollPos(Line_numbering.Handle, (int)System.Windows.Forms.Orientation.Vertical,
                GetScrollPos(Сode.Handle, (int)System.Windows.Forms.Orientation.Vertical), true);
            PostMessage((IntPtr)Line_numbering.Handle, 0x115, 4 + 0x10000 *
                GetScrollPos(Сode.Handle, (int)System.Windows.Forms.Orientation.Vertical), 0);
        }
        private void Сode_VScroll(object sender, EventArgs e)
        {
            SetScrollPos(Line_numbering.Handle, (int)System.Windows.Forms.Orientation.Vertical,
                GetScrollPos(Сode.Handle, (int)System.Windows.Forms.Orientation.Vertical), true);
            PostMessage((IntPtr)Line_numbering.Handle, 0x115, 4 + 0x10000 *
                GetScrollPos(Сode.Handle, (int)System.Windows.Forms.Orientation.Vertical), 0);
        }

        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            Label Adders;
            Label Register_name;
            Label Hex;
            Label Dec;
            Label Binari;
            Label Min_l;
            Label label2;
            Сompilation = new Button();
            Сode = new RichTextBox();
            Start = new Button();
            Debug_console = new RichTextBox();
            Line_numbering = new RichTextBox();
            listing = new RichTextBox();
            comboBox_button1 = new ComboBox();
            comboBox_button2 = new ComboBox();
            comboBox_button4 = new ComboBox();
            comboBox_button3 = new ComboBox();
            button1 = new Button();
            button2 = new Button();
            button4 = new Button();
            button3 = new Button();
            comboBox_led1 = new ComboBox();
            led1 = new PictureBox();
            led2 = new PictureBox();
            led3 = new PictureBox();
            led4 = new PictureBox();
            led8 = new PictureBox();
            led7 = new PictureBox();
            led6 = new PictureBox();
            led5 = new PictureBox();
            Register_display = new ComboBox();
            Add_FSR = new Button();
            groupBox1 = new GroupBox();
            groupBox2 = new GroupBox();
            View_RAM = new GroupBox();
            Register_status = new FlowLayoutPanel();
            contextMenuStrip1 = new ContextMenuStrip(components);
            trackBar1 = new TrackBar();
            label1 = new Label();
            Аnalog_input = new GroupBox();
            comboBox1 = new ComboBox();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            Time = new Label();
            Step = new Button();
            Delay = new TextBox();
            Adders = new Label();
            Register_name = new Label();
            Hex = new Label();
            Dec = new Label();
            Binari = new Label();
            Min_l = new Label();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)led1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)led2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)led3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)led4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)led8).BeginInit();
            ((System.ComponentModel.ISupportInitialize)led7).BeginInit();
            ((System.ComponentModel.ISupportInitialize)led6).BeginInit();
            ((System.ComponentModel.ISupportInitialize)led5).BeginInit();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            View_RAM.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)trackBar1).BeginInit();
            Аnalog_input.SuspendLayout();
            SuspendLayout();
            // 
            // Adders
            // 
            Adders.BackColor = SystemColors.ActiveBorder;
            Adders.BorderStyle = BorderStyle.Fixed3D;
            Adders.Location = new Point(6, 61);
            Adders.Margin = new Padding(0);
            Adders.Name = "Adders";
            Adders.Size = new Size(62, 27);
            Adders.TabIndex = 40;
            Adders.Text = "Adders";
            Adders.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Register_name
            // 
            Register_name.BackColor = SystemColors.ActiveBorder;
            Register_name.BorderStyle = BorderStyle.Fixed3D;
            Register_name.Location = new Point(68, 61);
            Register_name.Margin = new Padding(0);
            Register_name.Name = "Register_name";
            Register_name.Size = new Size(120, 27);
            Register_name.TabIndex = 42;
            Register_name.Text = "Register name";
            Register_name.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Hex
            // 
            Hex.BackColor = SystemColors.ActiveBorder;
            Hex.BorderStyle = BorderStyle.Fixed3D;
            Hex.Location = new Point(188, 61);
            Hex.Margin = new Padding(0);
            Hex.Name = "Hex";
            Hex.Size = new Size(60, 27);
            Hex.TabIndex = 43;
            Hex.Text = "Hex";
            Hex.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Dec
            // 
            Dec.BackColor = SystemColors.ActiveBorder;
            Dec.BorderStyle = BorderStyle.Fixed3D;
            Dec.Location = new Point(248, 61);
            Dec.Margin = new Padding(0);
            Dec.Name = "Dec";
            Dec.Size = new Size(50, 27);
            Dec.TabIndex = 44;
            Dec.Text = "Dec";
            Dec.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Binari
            // 
            Binari.BackColor = SystemColors.ActiveBorder;
            Binari.BorderStyle = BorderStyle.Fixed3D;
            Binari.Location = new Point(298, 61);
            Binari.Margin = new Padding(0);
            Binari.Name = "Binari";
            Binari.Size = new Size(156, 27);
            Binari.TabIndex = 45;
            Binari.Text = "Binari";
            Binari.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Min_l
            // 
            Min_l.Location = new Point(52, 70);
            Min_l.Name = "Min_l";
            Min_l.Size = new Size(43, 27);
            Min_l.TabIndex = 46;
            Min_l.Text = "Min:";
            Min_l.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            label2.Location = new Point(52, 103);
            label2.Name = "label2";
            label2.Size = new Size(43, 27);
            label2.TabIndex = 47;
            label2.Text = "Max:";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Сompilation
            // 
            Сompilation.Location = new Point(282, 12);
            Сompilation.Name = "Сompilation";
            Сompilation.Size = new Size(106, 31);
            Сompilation.TabIndex = 0;
            Сompilation.TabStop = false;
            Сompilation.Text = "Сompilation";
            Сompilation.UseVisualStyleBackColor = true;
            Сompilation.Click += Сompilation_Click;
            // 
            // Сode
            // 
            Сode.Location = new Point(70, 57);
            Сode.Name = "Сode";
            Сode.Size = new Size(553, 663);
            Сode.TabIndex = 2;
            Сode.TabStop = false;
            Сode.Text = "";
            Сode.WordWrap = false;
            Сode.VScroll += Сode_VScroll;
            Сode.TextChanged += Scrolling_setting;
            //Сode.TextChanged += Color_the_text;
            // 
            // Start
            // 
            Start.Enabled = false;
            Start.Location = new Point(170, 12);
            Start.Name = "Start";
            Start.Size = new Size(106, 31);
            Start.TabIndex = 3;
            Start.TabStop = false;
            Start.Text = "Start";
            Start.UseVisualStyleBackColor = true;
            Start.Click += Start_Click;
            // 
            // Debug_console
            // 
            Debug_console.Location = new Point(15, 726);
            Debug_console.Name = "Debug_console";
            Debug_console.ReadOnly = true;
            Debug_console.Size = new Size(608, 120);
            Debug_console.TabIndex = 4;
            Debug_console.TabStop = false;
            Debug_console.Text = "";
            // 
            // Line_numbering
            // 
            Line_numbering.BorderStyle = BorderStyle.FixedSingle;
            Line_numbering.Location = new Point(15, 57);
            Line_numbering.Name = "Line_numbering";
            Line_numbering.ReadOnly = true;
            Line_numbering.ScrollBars = RichTextBoxScrollBars.None;
            Line_numbering.Size = new Size(49, 663);
            Line_numbering.TabIndex = 5;
            Line_numbering.TabStop = false;
            Line_numbering.Text = "";
            // 
            // listing
            // 
            listing.Location = new Point(629, 249);
            listing.Name = "listing";
            listing.ReadOnly = true;
            listing.ShowSelectionMargin = true;
            listing.Size = new Size(169, 597);
            listing.TabIndex = 6;
            listing.TabStop = false;
            listing.Text = "";
            
            // 
            // comboBox_button1
            // 
            comboBox_button1.DropDownHeight = 200;
            comboBox_button1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox_button1.DropDownWidth = 20;
            comboBox_button1.FormattingEnabled = true;
            comboBox_button1.IntegralHeight = false;
            comboBox_button1.Location = new Point(80, 36);
            comboBox_button1.Name = "comboBox_button1";
            comboBox_button1.Size = new Size(63, 28);
            comboBox_button1.TabIndex = 7;
            comboBox_button1.TabStop = false;
            // 
            // comboBox_button2
            // 
            comboBox_button2.DropDownHeight = 200;
            comboBox_button2.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox_button2.DropDownWidth = 20;
            comboBox_button2.FormattingEnabled = true;
            comboBox_button2.IntegralHeight = false;
            comboBox_button2.Location = new Point(80, 70);
            comboBox_button2.Name = "comboBox_button2";
            comboBox_button2.Size = new Size(63, 28);
            comboBox_button2.TabIndex = 12;
            comboBox_button2.TabStop = false;
            // 
            // comboBox_button4
            // 
            comboBox_button4.DropDownHeight = 200;
            comboBox_button4.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox_button4.DropDownWidth = 20;
            comboBox_button4.FormattingEnabled = true;
            comboBox_button4.IntegralHeight = false;
            comboBox_button4.Location = new Point(227, 70);
            comboBox_button4.Name = "comboBox_button4";
            comboBox_button4.Size = new Size(63, 28);
            comboBox_button4.TabIndex = 20;
            comboBox_button4.TabStop = false;
            // 
            // comboBox_button3
            // 
            comboBox_button3.DropDownHeight = 200;
            comboBox_button3.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox_button3.DropDownWidth = 20;
            comboBox_button3.FormattingEnabled = true;
            comboBox_button3.IntegralHeight = false;
            comboBox_button3.Location = new Point(227, 36);
            comboBox_button3.Name = "comboBox_button3";
            comboBox_button3.Size = new Size(63, 28);
            comboBox_button3.TabIndex = 15;
            comboBox_button3.TabStop = false;
            // 
            // button1
            // 
            button1.Location = new Point(6, 36);
            button1.Name = "button1";
            button1.Size = new Size(68, 28);
            button1.TabIndex = 8;
            button1.TabStop = false;
            button1.Text = "OFF";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button_Click;
            // 
            // button2
            // 
            button2.Location = new Point(6, 70);
            button2.Name = "button2";
            button2.Size = new Size(68, 28);
            button2.TabIndex = 11;
            button2.TabStop = false;
            button2.Text = "OFF";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button_Click;
            // 
            // button4
            // 
            button4.Location = new Point(153, 70);
            button4.Name = "button4";
            button4.Size = new Size(68, 28);
            button4.TabIndex = 19;
            button4.TabStop = false;
            button4.Text = "OFF";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button_Click;
            // 
            // button3
            // 
            button3.Location = new Point(153, 36);
            button3.Name = "button3";
            button3.Size = new Size(68, 28);
            button3.TabIndex = 16;
            button3.TabStop = false;
            button3.Text = "OFF";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button_Click;
            // 
            // comboBox_led1
            // 
            comboBox_led1.DropDownHeight = 200;
            comboBox_led1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox_led1.DropDownWidth = 20;
            comboBox_led1.FormattingEnabled = true;
            comboBox_led1.IntegralHeight = false;
            comboBox_led1.Location = new Point(216, 31);
            comboBox_led1.Name = "comboBox_led1";
            comboBox_led1.Size = new Size(75, 28);
            comboBox_led1.TabIndex = 10;
            comboBox_led1.TabStop = false;
            comboBox_led1.SelectedIndexChanged += comboBox_led1_SelectedIndexChanged;
            // 
            // led1
            // 
            led1.BackColor = Color.Gray;
            led1.Location = new Point(190, 35);
            led1.Name = "led1";
            led1.Size = new Size(20, 20);
            led1.TabIndex = 9;
            led1.TabStop = false;
            // 
            // led2
            // 
            led2.BackColor = Color.Gray;
            led2.Location = new Point(164, 35);
            led2.Name = "led2";
            led2.Size = new Size(20, 20);
            led2.TabIndex = 13;
            led2.TabStop = false;
            // 
            // led3
            // 
            led3.BackColor = Color.Gray;
            led3.Location = new Point(138, 35);
            led3.Name = "led3";
            led3.Size = new Size(20, 20);
            led3.TabIndex = 17;
            led3.TabStop = false;
            // 
            // led4
            // 
            led4.BackColor = Color.Gray;
            led4.Location = new Point(112, 35);
            led4.Name = "led4";
            led4.Size = new Size(20, 20);
            led4.TabIndex = 21;
            led4.TabStop = false;
            // 
            // led8
            // 
            led8.BackColor = Color.Gray;
            led8.Location = new Point(8, 35);
            led8.Name = "led8";
            led8.Size = new Size(20, 20);
            led8.TabIndex = 29;
            led8.TabStop = false;
            // 
            // led7
            // 
            led7.BackColor = Color.Gray;
            led7.Location = new Point(34, 35);
            led7.Name = "led7";
            led7.Size = new Size(20, 20);
            led7.TabIndex = 27;
            led7.TabStop = false;
            // 
            // led6
            // 
            led6.BackColor = Color.Gray;
            led6.Location = new Point(60, 35);
            led6.Name = "led6";
            led6.Size = new Size(20, 20);
            led6.TabIndex = 25;
            led6.TabStop = false;
            // 
            // led5
            // 
            led5.BackColor = Color.Gray;
            led5.Location = new Point(86, 35);
            led5.Name = "led5";
            led5.Size = new Size(20, 20);
            led5.TabIndex = 23;
            led5.TabStop = false;
            // 
            // Register_display
            // 
            Register_display.DropDownHeight = 220;
            Register_display.DropDownStyle = ComboBoxStyle.DropDownList;
            Register_display.FormattingEnabled = true;
            Register_display.IntegralHeight = false;
            Register_display.Location = new Point(6, 26);
            Register_display.Name = "Register_display";
            Register_display.Size = new Size(148, 28);
            Register_display.Sorted = true;
            Register_display.TabIndex = 32;
            Register_display.TabStop = false;
            // 
            // Add_FSR
            // 
            Add_FSR.Location = new Point(160, 25);
            Add_FSR.Name = "Add_FSR";
            Add_FSR.Size = new Size(94, 29);
            Add_FSR.TabIndex = 33;
            Add_FSR.TabStop = false;
            Add_FSR.Text = "Add FSR";
            Add_FSR.UseVisualStyleBackColor = true;
            Add_FSR.Click += Add_FSR_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(led4);
            groupBox1.Controls.Add(led3);
            groupBox1.Controls.Add(led1);
            groupBox1.Controls.Add(led6);
            groupBox1.Controls.Add(comboBox_led1);
            groupBox1.Controls.Add(led5);
            groupBox1.Controls.Add(led7);
            groupBox1.Controls.Add(led2);
            groupBox1.Controls.Add(led8);
            groupBox1.Location = new Point(629, 43);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(298, 70);
            groupBox1.TabIndex = 37;
            groupBox1.TabStop = false;
            groupBox1.Text = "LEDs";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(button1);
            groupBox2.Controls.Add(comboBox_button1);
            groupBox2.Controls.Add(button3);
            groupBox2.Controls.Add(comboBox_button3);
            groupBox2.Controls.Add(button2);
            groupBox2.Controls.Add(button4);
            groupBox2.Controls.Add(comboBox_button4);
            groupBox2.Controls.Add(comboBox_button2);
            groupBox2.Location = new Point(629, 119);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(298, 113);
            groupBox2.TabIndex = 38;
            groupBox2.TabStop = false;
            groupBox2.Text = "BUTTONs";
            // 
            // View_RAM
            // 
            View_RAM.Controls.Add(Adders);
            View_RAM.Controls.Add(Register_name);
            View_RAM.Controls.Add(Hex);
            View_RAM.Controls.Add(Dec);
            View_RAM.Controls.Add(Binari);
            View_RAM.Controls.Add(Add_FSR);
            View_RAM.Controls.Add(Register_status);
            View_RAM.Controls.Add(Register_display);
            View_RAM.Location = new Point(933, 43);
            View_RAM.Name = "View_RAM";
            View_RAM.Size = new Size(479, 275);
            View_RAM.TabIndex = 39;
            View_RAM.TabStop = false;
            View_RAM.Text = "View RAM";
            // 
            // Register_status
            // 
            Register_status.AutoScroll = true;
            Register_status.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            Register_status.BackColor = SystemColors.Window;
            Register_status.BorderStyle = BorderStyle.Fixed3D;
            Register_status.ContextMenuStrip = contextMenuStrip1;
            Register_status.Location = new Point(6, 88);
            Register_status.Margin = new Padding(0);
            Register_status.Name = "Register_status";
            Register_status.Size = new Size(448, 180);
            Register_status.TabIndex = 41;
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.ImageScalingSize = new Size(20, 20);
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(61, 4);
            // 
            // trackBar1
            // 
            trackBar1.Location = new Point(6, 26);
            trackBar1.Name = "trackBar1";
            trackBar1.Orientation = Orientation.Vertical;
            trackBar1.Size = new Size(56, 144);
            trackBar1.TabIndex = 40;
            trackBar1.TabStop = false;
            // 
            // label1
            // 
            label1.Location = new Point(52, 142);
            label1.Name = "label1";
            label1.Size = new Size(92, 23);
            label1.TabIndex = 41;
            label1.Text = "label1";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Аnalog_input
            // 
            Аnalog_input.Controls.Add(label2);
            Аnalog_input.Controls.Add(Min_l);
            Аnalog_input.Controls.Add(comboBox1);
            Аnalog_input.Controls.Add(textBox1);
            Аnalog_input.Controls.Add(textBox2);
            Аnalog_input.Controls.Add(trackBar1);
            Аnalog_input.Controls.Add(label1);
            Аnalog_input.Location = new Point(819, 324);
            Аnalog_input.Name = "Аnalog_input";
            Аnalog_input.Size = new Size(152, 176);
            Аnalog_input.TabIndex = 42;
            Аnalog_input.TabStop = false;
            Аnalog_input.Text = "Аnalog input";
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(52, 36);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(92, 28);
            comboBox1.TabIndex = 45;
            comboBox1.TabStop = false;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(101, 70);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(43, 27);
            textBox1.TabIndex = 43;
            textBox1.TabStop = false;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(101, 103);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(43, 27);
            textBox2.TabIndex = 44;
            textBox2.TabStop = false;
            // 
            // Time
            // 
            Time.Location = new Point(629, 9);
            Time.Name = "Time";
            Time.Size = new Size(132, 31);
            Time.TabIndex = 43;
            Time.Text = "Time: 0";
            Time.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // Step
            // 
            Step.Enabled = false;
            Step.Location = new Point(70, 12);
            Step.Name = "Step";
            Step.Size = new Size(94, 31);
            Step.TabIndex = 44;
            Step.TabStop = false;
            Step.Text = "Step";
            Step.UseVisualStyleBackColor = true;
            Step.Click += Step_Click;
            // 
            // Delay
            // 
            Delay.Location = new Point(767, 9);
            Delay.MaxLength = 5;
            Delay.Name = "Delay";
            Delay.Size = new Size(58, 27);
            Delay.TabIndex = 45;
            Delay.TabStop = false;
            Delay.Text = "200";
            Delay.Leave += Delay_formation;
            // 
            // Main_window
            // 
            AutoScaleDimensions = new SizeF(120F, 120F);
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoScroll = true;
            ClientSize = new Size(1482, 853);
            Controls.Add(Delay);
            Controls.Add(Step);
            Controls.Add(Time);
            Controls.Add(Аnalog_input);
            Controls.Add(View_RAM);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(listing);
            Controls.Add(Line_numbering);
            Controls.Add(Debug_console);
            Controls.Add(Start);
            Controls.Add(Сode);
            Controls.Add(Сompilation);
            Name = "Main_window";
            Text = "sdfsdf";
            FormClosing += Form_Closing;
            ((System.ComponentModel.ISupportInitialize)led1).EndInit();
            ((System.ComponentModel.ISupportInitialize)led2).EndInit();
            ((System.ComponentModel.ISupportInitialize)led3).EndInit();
            ((System.ComponentModel.ISupportInitialize)led4).EndInit();
            ((System.ComponentModel.ISupportInitialize)led8).EndInit();
            ((System.ComponentModel.ISupportInitialize)led7).EndInit();
            ((System.ComponentModel.ISupportInitialize)led6).EndInit();
            ((System.ComponentModel.ISupportInitialize)led5).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            View_RAM.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)trackBar1).EndInit();
            Аnalog_input.ResumeLayout(false);
            Аnalog_input.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button Сompilation;
        private RichTextBox Сode;
        private Button Start;
        private RichTextBox Debug_console;
        private RichTextBox Line_numbering;
        private RichTextBox listing;
        private ComboBox comboBox_button1;
        private Button button1;
        private PictureBox led1;
        private ComboBox comboBox_led1;
        private Button button2;
        private PictureBox led2;
        private ComboBox comboBox_button2;
        private PictureBox led4;
        private ComboBox comboBox_button4;
        private Button button4;
        private PictureBox led3;
        private Button button3;
        private ComboBox comboBox_button3;
        private PictureBox led8;
        private PictureBox led7;
        private PictureBox led6;
        private PictureBox led5;
        private ComboBox Register_display;
        private Button Add_FSR;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private GroupBox View_RAM;
        private FlowLayoutPanel Register_status;
        private ContextMenuStrip contextMenuStrip1;
        private TrackBar trackBar1;
        private Label label1;
        private GroupBox Аnalog_input;
        private ComboBox comboBox1;
        private TextBox textBox1;
        private TextBox textBox2;
        private Label Time;
        private Button Step;
        private TextBox Delay;
    }
}
