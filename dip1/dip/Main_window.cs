using System;
using System.Reflection;
using System.Reflection.Metadata;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics.Arm;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;
using System.Threading;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic;
using static System.Collections.Specialized.BitVector32;
using System.Data.SqlTypes;
using static dip.Main_window;

namespace dip
{
    public partial class Main_window : Form
    {
        PIC16f887 micr = new PIC16f887();
        string[] Directive = new string[] { "BANKSEL", "BANKISEL" };
        bool stop = false, command_processing = false, update = true;
        int Errors;
        int leds = 0;
        int delay;
        int index = 0;
        int table_width = 0;
        int addr;
        TextBox? textBox123;
        Mutex mutexObj = new();
        List<string> Table = new List<string>();
        int[,] liner_Size = new int[5, 2];

        public Main_window()
        {
            InitializeComponent();
            comboBox_button1.Items.Add("non");
            comboBox_button1.Items.AddRange(micr.pins);
            comboBox_button1.SelectedIndex = 0;
            comboBox_button2.Items.Add("non");
            comboBox_button2.Items.AddRange(micr.pins);
            comboBox_button2.SelectedIndex = 0;
            comboBox_button3.Items.Add("non");
            comboBox_button3.Items.AddRange(micr.pins);
            comboBox_button3.SelectedIndex = 0;
            comboBox_button4.Items.Add("non");
            comboBox_button4.Items.AddRange(micr.pins);
            comboBox_button4.SelectedIndex = 0;

            comboBox_led1.Items.Add("non");
            comboBox_led1.Items.AddRange(micr.ports);
            comboBox_led1.SelectedIndex = 0;

            Register_display.Items.AddRange(micr.Get_adrres_registers());
            Table.Add("");
            Register_display.SelectedIndex = 0;

            Register_status.Controls.AddRange(Сreate_a_string());
            delay = Convert.ToInt32(Delay.Text);
            listing.SelectionAlignment = HorizontalAlignment.Right;

            
            
            execution.table_update = new Thread(Update_data_Output);
            execution.table_update.Start();

        }
        //копмиляция
        private ushort conversion_to_number(string string_with_number, int number_bits)
        {
            if (number_bits <= 11 && number_bits > 0)
            {
                string_with_number = new Regex(@"\s").Replace(string_with_number, "");

                if (micr.Key_designations(string_with_number) == "jump_label")
                    return (ushort)(micr.Take_jump_label(string_with_number) % (1 << number_bits));

                string_with_number = string_with_number.ToUpper();

                //.123 | D'123'
                if (Regex.IsMatch(string_with_number, "^\\.[0-9]+$") || Regex.IsMatch(string_with_number, "^D'[0-9]+'$"))
                {
                    string expected_translation = new Regex(@"\D").Replace(string_with_number, "").PadLeft(18, '0');
                    return (ushort)(Convert.ToInt64(expected_translation.Substring(expected_translation.Length - 18)) % (1 << number_bits));
                }

                //B'011011'
                if (Regex.IsMatch(string_with_number, "^B'[0-1]+'$"))
                {
                    string expected_translation = new Regex(@"\D").Replace(string_with_number, "").PadLeft(11, '0');
                    return (ushort)(Convert.ToInt32(expected_translation.Substring(expected_translation.Length - number_bits), 2) % (1 << number_bits));
                }

                //O'17'
                if (Regex.IsMatch(string_with_number, "^O'[0-7]+'$"))
                {
                    string expected_translation = new Regex(@"\D").Replace(string_with_number, "").PadLeft(4, '0');
                    return (ushort)(Convert.ToInt32(expected_translation.Substring(expected_translation.Length - 4), 8) % (1 << number_bits));
                }

                //0X1A | 1A | H'1A'
                if (Regex.IsMatch(string_with_number, "^0(X|x)([0-9]|A|B|C|D|E|F)+$") || Regex.IsMatch(string_with_number, "^([0-9]|A|B|C|D|E|F)+$") || Regex.IsMatch(string_with_number, "^H'([0-9]|A|B|C|D|E|F)+'$"))
                {
                    string expected_translation = new Regex(@"(?=\D)[^ABCDEF]").Replace(string_with_number, "").PadLeft(3, '0');
                    return (ushort)(Convert.ToInt32(expected_translation.Substring(expected_translation.Length - 3), 16) % (1 << number_bits));
                }

                if (micr.Key_designations(string_with_number) == "name_registers")
                {
                    string expected_translation = Convert.ToString(Convert.ToInt32(micr.Take_addres_registers(string_with_number), 16), 2).PadLeft(11, '0');
                    return (ushort)(Convert.ToUInt16(expected_translation, 2) % (1 << number_bits));
                }
                if (micr.Key_designations(string_with_number) == "name_bits")
                    return (ushort)(Convert.ToUInt16(micr.Take_name_bits(string_with_number), 2) % (1 << number_bits));

            }
            return 16384;
        }
        private bool Сommand_decoding(string string_code, int i)
        {
            MatchCollection Matched = new Regex(@"\S+").Matches(string_code);
            if(Matched.Count == 0)
                return false;

            if (!(micr.Key_designations(Matched[0].Value.ToUpper()) == "comand"))
                return false;

            //если это все же команда
            string additional_data = string_code.Substring(string_code.IndexOf(Matched[0].Value) + Matched[0].Value.Length);

            string cmd = micr.Take_comand(Matched[0].Value.ToUpper());
            cmd = cmd.Replace("x", "0");
            ushort comand = 0;
            int error = 0;
            if (Regex.IsMatch(cmd, "^[0-1]{14}$") && Regex.IsMatch(additional_data, "^\\s*$"))
            {
                listing.Text += addr + ": " + cmd + "\n";
                micr.Save_command(Convert.ToUInt16(cmd, 2), ++addr);
                return true;
            }
            if (cmd.IndexOf("k") != -1 && Regex.IsMatch(additional_data, "^\\s*\\S[^,]+\\s*$"))
            {
                int number_bits = cmd.Length - cmd.Replace("k", "").Length;
                ushort first_operand = conversion_to_number(additional_data, number_bits);
                if (first_operand >= Math.Pow(2, number_bits))
                    error = 1;
                if (error == 0)
                    comand = Convert.ToUInt16(Convert.ToUInt16(cmd.Replace("k", "0"), 2) | first_operand);
            }

            if (cmd.IndexOf("f") != -1 && cmd.IndexOf("d") == -1 && cmd.IndexOf("b") == -1 && Regex.IsMatch(additional_data, "^\\s*\\S[^,]+\\s*$"))
            {
                ushort first_operand = conversion_to_number(additional_data, 7);
                if (first_operand >= Math.Pow(2, 7))
                    error = 1;
                if (error == 0)
                    comand = Convert.ToUInt16(Convert.ToUInt16(cmd.Replace("f", "0"), 2) | first_operand);
            }
            if (cmd.IndexOf("f") != -1 && cmd.IndexOf("b") != -1 && Regex.IsMatch(additional_data, "^\\s*\\S[^,]+\\s*$"))
            {
                ushort first_operand = conversion_to_number(additional_data, 7);
                if (first_operand >= Math.Pow(2, 7))
                    error = 1;
                if (error == 0)
                    comand = Convert.ToUInt16(Convert.ToUInt16(new Regex(@"(f|b)").Replace(cmd, "0"), 2) | first_operand | 128);
            }

            if (cmd.IndexOf("f") != -1 && cmd.IndexOf("b") != -1 && Regex.IsMatch(additional_data, "^\\s*\\S+\\s*,\\s*\\S+\\s*$"))
            {
                string[] part_string = additional_data.Split(",");
                ushort first_operand = conversion_to_number(part_string[0], 7);
                ushort second_operand = conversion_to_number(part_string[1], 3);
                if (first_operand >= Math.Pow(2, 7))
                    error = (ushort)(error | 1);
                if (second_operand >= Math.Pow(2, 3))
                    error = (ushort)(error | 2);
                if (error == 0)
                    comand = Convert.ToUInt16(Convert.ToUInt16(new Regex(@"(f|b)").Replace(cmd, "0"), 2) | first_operand | second_operand << 7);
            }

            if (cmd.IndexOf("f") != -1 && cmd.IndexOf("d") != -1 && Regex.IsMatch(additional_data, "^\\s*\\S+\\s*,\\s*\\S+\\s*$"))
            {
                string[] part_string = additional_data.Split(",");
                ushort first_operand = conversion_to_number(part_string[0], 7);
                ushort second_operand = conversion_to_number(part_string[1], 1);
                if (first_operand >= Math.Pow(2, 7))
                    error = (ushort)(error | 1);
                if (second_operand >= Math.Pow(2, 1))
                    error = (ushort)(error | 2);
                if (error == 0)
                    comand = Convert.ToUInt16(Convert.ToUInt16(new Regex(@"(f|d)").Replace(cmd, "0"), 2) | first_operand | second_operand << 7);
            }
            if (!Regex.IsMatch(cmd, "^[0-1]{14}$") && error == 0 && comand == 0)
            {
                error = 4;
            }
            switch (error)
            {
                case 1:
                    Errors++;
                    Debug_console.Text += "Ошибка (" + Errors + ") 'Некорректный ввод значения первого аргумента'  в " + (i + 1) + " строке\n";
                    break;
                case 2:
                    Errors++;
                    Debug_console.Text += "Ошибка (" + Errors + ") 'Некорректный ввод значения второго аргумента'  в " + (i + 1) + " строке\n";
                    break;
                case 3:
                    Errors++;
                    Debug_console.Text += "Ошибка (" + Errors + ") 'Некорректный ввод значений аргументов'  в " + (i + 1) + " строке\n";
                    break;
                case 4:
                    Errors++;
                    Debug_console.Text += "Ошибка (" + Errors + ") 'Недостаточно аргументов в команде'  в " + (i + 1) + " строке\n";
                    break;
                default:
                    listing.Text += addr + ": " + Convert.ToString(comand, 2).PadLeft(14, '0') + "\n";
                    micr.Save_command((ushort)(comand), ++addr);
                    break;

            }
            return true;
        }
        private void Intermediate_translate(string Сode)
        {
            if (Сode == "")
            {
                Errors++;
                Debug_console.Text += "Ошибка(" + Errors + ") 'Отсутсвует исполняемый код'\n";

                return;
            }
            string[] Сode_strs = Сode.Split("\n");
            for (int i = 0; i < Сode_strs.Length; i++)
            {
                string string_code = Сode_strs[i];
                if (string_code.IndexOf(";") > 0)
                    string_code = string_code.Substring(0, string_code.IndexOf(";")); //убрать комментарий

                if (Regex.IsMatch(string_code, "^\\s*$")) //пустая строка
                    continue;

                //убрать метку
                MatchCollection Matched = new Regex(@"\S+").Matches(Сode_strs[i]);
                if (micr.Key_designations(Matched[0].Value) == "jump_label")
                    string_code = string_code.Substring(string_code.IndexOf(Matched[0].Value) + Matched[0].Value.Length);

                if (Regex.IsMatch(string_code, "^\\s*$")) //пустая строка
                    continue;
                
                if(Сommand_decoding(string_code, i)) //если это команда
                    continue;

                if (Execution_directive(string_code, i)) //если это деректива
                    continue;
            }
        }
        private bool Execution_directive(string string_code, int i)
        {
            MatchCollection Matched = new Regex(@"\S+").Matches(string_code);
            if (Matched.Count == 0)
                return false;

            string additional_data = string_code.Substring(string_code.IndexOf(Matched[0].Value) + Matched[0].Value.Length);
            switch (Matched[0].Value.ToUpper())
            { 
                case "BANKSEL":
                    if (Regex.IsMatch(additional_data, "^\\s*\\S[^,]+\\s*$")) { 
                        int addr_registr = conversion_to_number(additional_data, 9);
                        int RP0 = (addr_registr >> 7) & 1;
                        int RP1 = (addr_registr >> 8) & 1;
                        listing.Text += addr + ": " + Convert.ToString(4739 | (RP0 << 10),2).PadLeft(14, '0') + "\n";
                        micr.Save_command((ushort)(4739 | (RP0 << 10)), ++addr);
                        listing.Text += addr + ": " + Convert.ToString(4739 | (RP0 << 10), 2).PadLeft(14, '0') + "\n";
                        micr.Save_command((ushort)(4739 | (RP0 << 10)), ++addr);
                    }
                    else
                    {
                        Errors++;
                        Debug_console.Text += "Ошибка (" + Errors + ") 'Неверное указание регистра'  в " + (i + 1) + " строке\n";
                    }
                    return true;
                case "BANKISEL":
                    if (Regex.IsMatch(additional_data, "^\\s*\\S[^,]+\\s*$"))
                    {
                        int IRP = conversion_to_number(additional_data, 9) >> 9;
                        listing.Text += addr + ": " + Convert.ToString(4995 | (IRP << 10), 2).PadLeft(14, '0') + "\n";
                        micr.Save_command((ushort)(4995 | (IRP << 10)), ++addr);
                    }
                    else
                    {
                        Errors++;
                        Debug_console.Text += "Ошибка (" + Errors + ") 'Неверное указание регистра'  в " + (i + 1) + " строке\n";
                    }
                    return true;
                default:
                    return false;
            }
        }
        private void Save_transition_labels(string Code)
        {
            string[] Сode_strs = Code.Split("\n");
            ushort numb_cmd = 0;
            for (int i = 0; i < Сode_strs.Length; i++)
            {
                if (Сode_strs[i].IndexOf(";") > 0)
                    Сode_strs[i] = Сode_strs[i].Substring(0, Сode_strs[i].IndexOf(";"));
                if (Regex.IsMatch(Сode_strs[i], "^\\s*$"))
                    continue;

                MatchCollection Matched = new Regex(@"\S+").Matches(Сode_strs[i]);
                if (Regex.IsMatch(Matched[0].Value, "^\\d\\w*$"))
                {
                    Errors++;
                    Debug_console.Text += "Ошибка (" + Errors + ") 'Команда не может начинатсья с цыфры' в " + (i + 1) + " строке\n";
                    continue;
                }
                if (micr.Key_designations(Matched[0].Value.ToUpper()) == "absent" && Array.IndexOf(Directive, Matched[0].Value.ToUpper()) == -1)
                {
                    if (!micr.TryAdd_jump_label(Matched[0].Value, numb_cmd))
                    {
                        Errors++;
                        Debug_console.Text += "Ошибка (" + Errors + ")'Дублирующая метка' в " + (i + 1) + " строке\n";
                    }
                    continue;
                }
                numb_cmd++;
                if (Array.IndexOf(Directive, Matched[0].Value.ToUpper()) == 0)
                    numb_cmd ++;
            }
        }
        private void microcontroller_preparation()
        {
            Errors = 0;
            addr = 0;
            Debug_console.Text = "Компиляция началась\n";
            micr = new PIC16f887(micr);
            Сode.BackColor = SystemColors.Control;
            Сode.ReadOnly = true;
            Save_transition_labels(Сode.Text);
            Intermediate_translate(Сode.Text);
        }
        private void Сompilation_Click(object sender, EventArgs e)
        {
            if (Сompilation.Text == "Остановить")
            {
                Сompilation.Text = "Компиляция";
                Сode.ReadOnly = false;
                Сode.BackColor = SystemColors.Window;
                listing.Text = "";
                stop = true;
                if (!command_processing) { 
                    Start.Enabled = false;
                    Step.Enabled = false;
                    execution.Time_of_running = 0;
                    Time.Text = "Time: " + execution.Time_of_running;
                }
            }
            else
            {
                Сompilation.Text = "Остановить";
                microcontroller_preparation();
                listing.SelectionStart = 10;
                listing.SelectionLength = 10;
                listing.SelectionColor = Color.DarkCyan;
                if (Errors == 0)
                {
                    addr = 0;
                    stop = false;
                    Debug_console.Text += "Ошибок не обнаружено\n";
                    Start.Enabled = true;
                    Step.Enabled = true;
                    Start.Text = "Start";
                }
                else
                    Debug_console.Text += "Ошибок обнаружено (" + Errors + ")\n";
            }

        }
        //выполнение
        private void Start_Click(object sender, EventArgs e)
        {
            if (Start.Text == "Start")
            {
                command_processing = true;
                stop = false;
                Step.Enabled = false;
                Start.Text = "Stop";
                execution.myThread = new Thread(Run_commands);
                execution.myThread.Start();
            }
            else
            {
                stop = true;
            }
        }
        public void Run_commands()
        {
            try
                {
                while (!stop)
                {
                    execution.Run_command(micr);
                    if (!stop)
                        System.Threading.Thread.Sleep(delay);
                    Time.Invoke(new Action<decimal>((b) => Time.Text = "Time: " + b), execution.Time_of_running);
                }
            

                if (Сompilation.Text == "Остановить")
                {
                    Start.Invoke(new Action<string>((b) => Start.Text = b), "Start");
                    Step.Invoke(new Action<bool>((b) => Step.Enabled = b), true);
                }
                else
                {
                    Start.Invoke(new Action<bool>((b) => Start.Enabled =  b), false);
                    Step.Invoke(new Action<bool>((b) => Step.Enabled = b), false);
                    execution.Time_of_running = 0;
                    Time.Invoke(new Action<decimal>((b) => Time.Text = "Time: " + b), execution.Time_of_running);
                }
            command_processing = false;
            }
            catch (Exception e) { }
        }
        private void Step_Click(object sender, EventArgs e)
        {   
            Start.Enabled = false;
            execution.Run_command(micr);
            Time.Text = "Time: " + execution.Time_of_running;
            Start.Enabled = true;
        }
        private void button_Click(object sender, EventArgs e)
        {
            Button This_button = (Button)sender;
            ComboBox[] ComboBox_buttons = new ComboBox[] { comboBox_button1, comboBox_button2, comboBox_button3, comboBox_button4 };
            Button[] Buttons = new Button[] { button1, button2, button3, button4 };
            int index = ComboBox_buttons[Array.IndexOf(Buttons, This_button)].SelectedIndex;
            if (index <= 0)
                return;
            if (This_button.Text == "OFF")
            {
                This_button.Text = "ON";
                execution.Input_values_from_buttons(micr, index - 1, true);
            }
            else
            {
                This_button.Text = "OFF";
                execution.Input_values_from_buttons(micr, index - 1, false);
            }
            if (Start.Text != "Start")
                return;
        }
        private void comboBox_led1_SelectedIndexChanged(object sender, EventArgs e)
        {
            leds = comboBox_led1.SelectedIndex;
            PictureBox[] pictureBox = { led8, led7, led6, led5, led4, led3, led2, led1 };
            if (leds == 0)
                foreach (PictureBox led in pictureBox)
                    led.BackColor = Color.Gray;
            if (Start.Text != "Start")
                return;
        }
        private void Update_leds(PIC16f887 mic)
        {
            if (leds == 0) return;
            PictureBox[] pictureBox = { led8, led7, led6, led5, led4, led3, led2, led1 };

            for (int i = 0; i < 8; i++)
            {
                switch(execution.Output_pin_digital_request(mic, leds + 4, i))
                {
                    case 0:
                        pictureBox[i].BackColor = Color.DarkRed;
                        break;
                    case 1:
                        pictureBox[i].BackColor = Color.DarkGreen;
                        break;
                    default:
                        pictureBox[i].BackColor = Color.Gray;
                        break;
                }
            }
        }

        //таблица
        private void Add_FSR_Click(object sender, EventArgs e)
        {
            int adress = execution.Find_out_the_register_addres(micr, Register_display.Text);
            mutexObj.WaitOne();
            Table[Table.Count-1] = execution.Find_out_the_register_name(micr, adress);
            Table.Add("");
            mutexObj.ReleaseMutex();
        }
        private TextBox[] Сreate_a_string()
        {
            TextBox[] line = new TextBox[5];
            if (liner_Size[0,0] == 0) {
                int ind = 0;
                while (ind < View_RAM.Controls.Count)
                {
                    if (View_RAM.Controls[ind].Text == "Adders")
                        break;
                    ind++;
                }
                for (int i = 0; i < 5; i++)
                {
                    liner_Size[i, 0] = View_RAM.Controls[ind + i].Size.Width;
                    liner_Size[i, 1] = View_RAM.Controls[ind + i].Size.Height;
                    table_width += View_RAM.Controls[ind + i].Size.Width;
                }
                liner_Size[0, 0] -= 2;
                liner_Size[4, 0] -= 2;
            }
            for (int i = 0; i < 5; i++)
            {
                line[i] = new TextBox();
                line[i].RightToLeft = RightToLeft.No;
                line[i].Size = new Size(liner_Size[i, 0], liner_Size[i, 1]);
                line[i].Margin = new Padding(0);
                line[i].TabIndex = 0;
                line[i].ReadOnly = true;
                line[i].TextAlign = HorizontalAlignment.Right;
                line[i].TabStop = false;
                line[i].MaxLength = 8;
                //line[i].de
                line[i].KeyDown += Deleting_a_row_from_a_table;
                if (i < 2)
                {
                    line[i].DoubleClick += Сall_field_to_update_table;
                    line[i].KeyPress += Сall_field_to_update_table;
                }
            }
        return line;
        }

        private void Deleting_a_row_from_a_table(object sender, EventArgs e)
        {
            TextBox? textBox = sender as TextBox;
            if (e is KeyEventArgs)
            {
                KeyEventArgs t = (KeyEventArgs)e;
                if (t.KeyData == Keys.Delete)
                {
                    int dell_ind = Register_status.Controls.IndexOf(textBox) / 5;
                    if (dell_ind == Table.Count - 1)
                        return;
                    Table.RemoveAt(dell_ind);
                    /*if (!command_processing)
                        Update_Table();*/
                }
                return;
            }
        }
        private void Сall_field_to_update_table(object sender, EventArgs e)
        {
            TextBox? textBox = sender as TextBox;
            textBox123 = new TextBox();
            if (e is MouseEventArgs) {
                textBox123.Text = textBox.Text;
            }
            if (e is KeyPressEventArgs)
            {
                KeyPressEventArgs t = (KeyPressEventArgs)e;
                textBox123.Text += t.KeyChar;
            }

            textBox123.RightToLeft = RightToLeft.No;
            textBox123.Size = textBox.Size;
            textBox123.Margin = new Padding(0);
            textBox123.TabIndex = 0;
            textBox123.TextAlign = HorizontalAlignment.Right;
            textBox123.TabStop = false;
            textBox123.MaxLength = 14;
            textBox123.Location = new Point(textBox.Location.X + View_RAM.Location.X + Register_status.Location.X + 2, textBox.Location.Y + View_RAM.Location.Y + Register_status.Location.Y + 2); //нужный указатель
            Controls.Add(textBox123);
            textBox123.BringToFront();
            textBox123.Focus();
            textBox123.Select(textBox123.Text.Length, 0);
            textBox123.Leave += Table_diction;
            index = Register_status.Controls.IndexOf(textBox);
        }
        private void Table_diction(object sender, EventArgs e)
        {
            TextBox box = (TextBox)sender;
            string Text = box.Text.ToUpper();
            Controls.Remove(textBox123);
            int adress;
            switch (index % 5)
            {
                case 0:
                    if (!Regex.IsMatch(Text, "^\\s*([0-9]|A|B|C|D|E|F)+\\s*$"))
                        return;
                    else
                        if (!(Convert.ToInt32(Text, 16) > 0 && Convert.ToInt32(Text, 16) < 512))
                            return;
                    adress = Convert.ToInt32(Text, 16);
                    break;
                case 1:
                    adress = execution.Find_out_the_register_addres(micr, Text);
                    if (adress == -1)
                        return;
                    break;
                default:
                    return;
            }

            string name = execution.Find_out_the_register_name(micr, adress);
            mutexObj.WaitOne();
            Table[index/5] = name;
            if (Table.Count - 1  == index / 5)
                Table.Add("");
            mutexObj.ReleaseMutex();
        }
        private void Update_Table(PIC16f887 mic)
        {
            mutexObj.WaitOne();
            List<string> lines = new List<string>(Table);
            mutexObj.ReleaseMutex();
            for (int i = Register_status.Controls.Count / 5; i < lines.Count; i++)
            {
                TextBox[] tt = Сreate_a_string();
                foreach (TextBox t in tt)
                    Register_status.Invoke(new Action<TextBox>((str) => Register_status.Controls.Add(str)), t);
            }
            //Register_status.Controls.AddRange(Сreate_a_string());

            int range = Register_status.Controls.Count;
            for (int i = lines.Count * 5; i < range; i++)
                Register_status.Invoke(new Action<bool>((b) => Register_status.Controls.RemoveAt(Register_status.Controls.Count - 1)), true);

            if (Register_status.Controls.Count < 35)
                Register_status.Invoke(new Action<int>((i) => Register_status.Size = new Size(i, 180)), table_width);
            else
                Register_status.Invoke(new Action<int>((i) => Register_status.Size = new Size(i + 22, 180)), table_width);

            for (int i = 0; i < lines.Count; i++)
            {
                if (lines[i] == "")
                {
                    Register_status.Invoke(new Action<int, string>((i, str) => Register_status.Controls[i * 5].Text = str), i, "");
                    Register_status.Invoke(new Action<int, string>((i, str) => Register_status.Controls[i * 5 + 1].Text = str), i, "");
                    Register_status.Invoke(new Action<int, string>((i, str) => Register_status.Controls[i * 5 + 2].Text = str), i, "");
                    Register_status.Invoke(new Action<int, string>((i, str) => Register_status.Controls[i * 5 + 3].Text = str), i, "");
                    Register_status.Invoke(new Action<int, string>((i, str) => Register_status.Controls[i * 5 + 4].Text = str), i, "");
                    continue;
                }
                int adress = execution.Find_out_the_register_addres(mic, lines[i]);
                int value = execution.Find_out_the_register_status(mic, adress);
                int n_bits = value >> 16;
                value = value & ~(2147483647 << n_bits);
                if (adress > 511)
                    Register_status.Invoke(new Action<int, string>((i, str) => Register_status.Controls[i * 5].Text = str), i, "");
                else
                    Register_status.Invoke(new Action<int, string>((i, str) => Register_status.Controls[i * 5].Text = str), i, Convert.ToString(adress, 16).PadLeft(3, '0').ToUpper());
                Register_status.Invoke(new Action<int, string>((i, str) => Register_status.Controls[i * 5 + 1].Text = str), i, lines[i]);
                Register_status.Invoke(new Action<int, string>((i, str) => Register_status.Controls[i * 5 + 2].Text = str), i, "0x" + Convert.ToString(value, 16).ToUpper().PadLeft(n_bits / 4, '0'));
                Register_status.Invoke(new Action<int, string>((i, str) => Register_status.Controls[i * 5 + 3].Text = str), i, Convert.ToString(value, 10));
                Register_status.Invoke(new Action<int, string>((i, str) => Register_status.Controls[i * 5 + 4].Text = str), i, Convert.ToString(value, 2).PadLeft(n_bits, '0'));
            }
        }
        private void Update_data_Output()
        {
            try
            {
                while (update)
                {

                    System.Threading.Thread.Sleep(1);
                    if (!command_processing)
                        execution.Update_data(micr);
                    PIC16f887 mic = micr;
                    Update_leds(micr);
                    Update_Table(micr);
                }
            }
            catch (Exception e) { }
        }
        private void Delay_formation(object sender, EventArgs e)
        {
            if (Regex.IsMatch(Delay.Text, "^[0-9]+$") && !Regex.IsMatch(Delay.Text, "^0+$"))
                delay = Convert.ToInt32(Delay.Text);
            else
                Delay.Text = Convert.ToString(delay);
        }
        private void Form_Closing(object sender, FormClosingEventArgs e)
        {
            stop = true;
            update = false;
        }
    }
}