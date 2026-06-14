using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TaskbarClock;

namespace dip
{
    struct data_result_alu
    {
        public bool NOP_flg;
        public byte result;
        public byte new_status;

        public data_result_alu(byte result, byte new_status, bool NOP_flg = false)
        {
            this.result = result;
            this.new_status = new_status;
            this.NOP_flg = NOP_flg;
        }
    };
    struct Event
    {
        public int port;
        public int bit;
        public bool mode;
        public Event(int port, int bit, bool mode)
        {
            this.port = port;
            this.bit = bit;
            this.mode = mode;
        }
    };

    internal static class execution
    {
        static public Thread? myThread;
        static public Thread? table_update;
        static int cycle;
        static Mutex mutexObj = new();
        static List<Event> Events = new List<Event>();
        static public decimal Time_of_running = 0;
        static public void Update_data(PIC16f887 mic)//проверка событий
        {
            mutexObj.WaitOne();
            Event[] Now_Events = new Event[Events.Count];
            Events.CopyTo(Now_Events);
            Events.Clear();
            mutexObj.ReleaseMutex();
            foreach (Event e in Now_Events)
            {
                switch (e.port)
                {
                    case 5:
                        if (((mic.Read_RAM(133) >> e.bit) & 1) == 0) //TRISA
                            continue;

                        if (((mic.Read_RAM(392) >> e.bit) & 1) == 1) //ANSEL
                            continue;
                        break;

                    case 6:
                        if (((mic.Read_RAM(134) >> e.bit) & 1) == 0) //TRISB
                            continue;
                        switch (e.bit)
                        {
                            case 0:
                                if (((mic.Read_RAM(393) >> 4) & 1) == 1) //ANSELH
                                    continue;
                                break;
                            case 1:
                                if (((mic.Read_RAM(393) >> 2) & 1) == 1) //ANSELH
                                    continue;
                                break;
                            case 2:
                                if ((mic.Read_RAM(393) & 1) == 1) //ANSELH
                                    continue;
                                break;
                            case 3:
                                if (((mic.Read_RAM(393) >> 1) & 1) == 1) //ANSELH
                                    continue;
                                break;
                            case 4:
                                if (((mic.Read_RAM(393) >> 3) & 1) == 1) //ANSELH
                                    continue;
                                break;
                            case 5:
                                if (((mic.Read_RAM(393) >> 5) & 1) == 1) //ANSELH
                                    continue;
                                break;
                        }
                        break;

                    case 7:
                        if (((mic.Read_RAM(135) >> e.bit) & 1) == 0)
                            continue;
                        break;
                    case 8:
                        if (((mic.Read_RAM(136) >> e.bit) & 1) == 0)
                            continue;
                        break;
                    case 9:
                        if (((mic.Read_RAM(137) >> e.bit) & 1) == 0)
                            continue;
                        break;
                }
                if (e.mode)
                    mic.Write_RAM(e.port, (byte)(mic.Read_RAM(e.port) | (1 << e.bit)));
                else
                    mic.Write_RAM(e.port, (byte)(mic.Read_RAM(e.port) & ~(1 << e.bit)));
            }
        }
        static public void Run_command(PIC16f887 mic)
        {
            cycle = 1;
            Update_data(mic);
            data_result_alu result;
            result.NOP_flg = false;
            ushort instruction_reg = Reading_command(mic);
            byte contents_register;
            int adde_register;
            switch (instruction_reg)
            {
                case 8: //RETURN
                case 9: //RETFIE
                    if (instruction_reg == 9)
                        mic.Write_RAM(11, (byte)(mic.Read_RAM(11) | 128));
                    ushort PC = mic.Pop();
                    mic.Write_RAM(2, (byte)PC);
                    mic.Write_RAM(10, (byte)(PC >> 8));
                    cycle = 2;
                    break;

                case 99: //SLEEP //потом реализовать
                case 100: //CLRWDT
                    mic.CLRWDT();
                    if (instruction_reg == 100)
                        mic.Write_RAM(3, (byte)(mic.Read_RAM(3) | 24));
                    else
                        mic.Write_RAM(3, (byte)((mic.Read_RAM(3) & ~8) | 16));
                    break;
                default:
                    switch (instruction_reg >> 12)
                    {
                        case 0: //BYTE-ORIENTED FILE REGISTER OPERATIONS
                            adde_register = Adde_MUX(mic, (byte)(instruction_reg & 127));
                            contents_register = mic.Read_RAM(adde_register);
                            result = ALU_BYTE(mic, (byte)((instruction_reg >> 8) & 15), contents_register);
                            if (((instruction_reg >> 7) & 1) == 1)
                                mic.Write_RAM(adde_register, result.result);
                            else
                                 mic.Wreg = result.result;

                            mic.Write_RAM(3, result.new_status);
                            break;

                        case 1: //BIT-ORIENTED FILE REGISTER OPERATIONS
                            adde_register = Adde_MUX(mic, (byte)(instruction_reg & 127));
                            contents_register = mic.Read_RAM(adde_register);
                            result = ALU_BITE((byte)((instruction_reg >> 10) & 3), (byte)((instruction_reg >> 7) & 7), contents_register);
                            mic.Write_RAM(adde_register, result.result);
                            break;

                        case 2: //LITERAL AND CONTROL OPERATIONS
                            ALU_transitions(mic, instruction_reg); //2 цикла
                            break;

                        case 3:
                            result = ALU_other(mic, instruction_reg, (byte)(instruction_reg & 255));
                            mic.Wreg = result.result;
                            break;
                    }
                    break;
            }
            if (result.NOP_flg)
            {
                cycle++;
                Reading_command(mic);
            }
            Time_of_running += mic.Time_of_1_cycle(cycle);
            if (Check_inclusion(mic))
            {
                Time_of_running += mic.Time_of_1_cycle(2);
            }
            //MUX
        }
        static private ushort Reading_command(PIC16f887 mic)
        {
            ushort PCL = mic.Read_RAM(2);
            ushort PCLATH = mic.Read_RAM(10);
            ushort PC = (ushort)((PCLATH & 31) << 8 | PCL);
            ushort cmd = mic.Read_ROM(PC);
            PC++;
            if (PC == mic.Take_numb_cmd())
                PC = 0;
            mic.Write_RAM(2, (byte)PC);
            mic.Write_RAM(10, (byte)(PC >> 8));
            return cmd;
        }
        static private void ALU_transitions(PIC16f887 mic, ushort cmd)
        {
            ushort PC, PCL;
            ushort PCLATH = mic.Read_RAM(10);
            if ((cmd >> 11 & 1) == 0) //CALL
            {
                PCL = mic.Read_RAM(2);
                PC = (ushort)(((PCLATH & 31) << 8) | PCL);
                mic.Push(PC);
            }
            PC = (ushort)(((PCLATH & 24) << 8) | (cmd & 2047)); //GOTO
            mic.Write_RAM(2, (byte)PC);
            mic.Write_RAM(10, (byte)(PC >> 8));
            cycle = 2;
        }
        static private data_result_alu ALU_other(PIC16f887 mic, ushort cmd, byte operand)
        {
            switch (cmd >> 8)
            {
                case 62: //ADDLW
                    return new data_result_alu((byte)(operand + mic.Wreg), (byte)(mic.Read_RAM(3) & 248 | Create_Status(operand + mic.Wreg, operand & 15 + mic.Wreg & 15) & 7));
                case 57: //ANDLW
                    return new data_result_alu((byte)(operand & mic.Wreg), (byte)(mic.Read_RAM(3) & 251 | Create_Status(operand & mic.Wreg) & 4));
                case 56: //IORLW
                    return new data_result_alu((byte)(operand | mic.Wreg), (byte)(mic.Read_RAM(3) & 251 | Create_Status(operand | mic.Wreg) & 4));
                case 48: //MOVLW
                    return new data_result_alu(operand, mic.Read_RAM(3));
                case 52: //RETLW
                    mic.Wreg = operand;
                    ushort PC = mic.Pop();
                    mic.Write_RAM(2, (byte)PC);
                    mic.Write_RAM(10, (byte)(PC >> 8));
                    cycle = 2;
                    return new data_result_alu(operand, mic.Read_RAM(3));
                case 60: //SUBLW
                    return new data_result_alu((byte)(operand - mic.Wreg), (byte)(mic.Read_RAM(3) & 248 | Create_Status(operand - mic.Wreg, operand & 15 - mic.Wreg & 15) & 7));
                case 58: //XORLW
                    return new data_result_alu((byte)(operand ^ mic.Wreg), (byte)(mic.Read_RAM(3) & 251 | Create_Status(operand ^ mic.Wreg) & 4));
            }
            return new data_result_alu(0, 0);
        }
        static private data_result_alu ALU_BYTE(PIC16f887 mic, byte cmd, byte contents_register)
        {
            switch (cmd)
            {
                case 0: //MOVWF/NOP
                    return new data_result_alu(mic.Wreg, mic.Read_RAM(3));

                case 1: //CLRF/CLRW
                    return new data_result_alu(0, (byte)(mic.Read_RAM(3) & 251));

                case 2: //SUBWF
                    return new data_result_alu((byte)(contents_register - mic.Wreg), (byte)(mic.Read_RAM(3) & 248 | Create_Status(contents_register - mic.Wreg, contents_register & 15 - mic.Wreg & 15) & 7));

                case 3: //DECF
                    return new data_result_alu((byte)(contents_register - 1), (byte)(mic.Read_RAM(3) & 251 | Create_Status(contents_register - 1) & 4));

                case 4: //IORWF
                    return new data_result_alu((byte)(contents_register | mic.Wreg), (byte)(mic.Read_RAM(3) & 251 | Create_Status(contents_register | mic.Wreg) & 4));

                case 5: //ANDWF
                    return new data_result_alu((byte)(contents_register & mic.Wreg), (byte)(mic.Read_RAM(3) & 251 | Create_Status(contents_register & mic.Wreg) & 4));

                case 6: //XORWF
                    return new data_result_alu((byte)(contents_register ^ mic.Wreg), (byte)(mic.Read_RAM(3) & 251 | Create_Status(contents_register ^ mic.Wreg) & 4));

                case 7: //ADDWF
                    return new data_result_alu((byte)(contents_register + mic.Wreg), (byte)(mic.Read_RAM(3) & 248 | Create_Status(contents_register + mic.Wreg, contents_register & 15 + mic.Wreg & 15) & 7));

                case 8: //MOVF
                    return new data_result_alu((byte)(contents_register), (byte)(mic.Read_RAM(3) & 251 | Create_Status(contents_register) & 4));

                case 9: //COMF
                    return new data_result_alu((byte)(~contents_register), (byte)(mic.Read_RAM(3) & 251 | Create_Status(~contents_register) & 4));

                case 10: //INCF
                    return new data_result_alu((byte)(contents_register + 1), (byte)(mic.Read_RAM(3) & 251 | Create_Status(contents_register + 1) & 4));

                case 11: //DECFSZ
                    if (contents_register - 1 == 0)
                        return new data_result_alu((byte)(contents_register - 1), mic.Read_RAM(3), true);
                    else
                        return new data_result_alu((byte)(contents_register - 1), mic.Read_RAM(3));

                case 12: //RRF
                    return new data_result_alu((byte)((contents_register >> 1) | ((mic.Read_RAM(3) & 1) << 7)), (byte)(mic.Read_RAM(3) & 254 | contents_register & 1));

                case 13: //RLF
                    return new data_result_alu((byte)((contents_register << 1) | (mic.Read_RAM(3) & 1)), (byte)(mic.Read_RAM(3) & 254 | (contents_register >> 7)));

                case 14: //SWAPF
                    return new data_result_alu((byte)(((contents_register << 4) | (contents_register >> 4))), mic.Read_RAM(3));

                case 15: //INCFSZ
                    if (contents_register + 1 == 0)
                        return new data_result_alu((byte)(contents_register + 1), mic.Read_RAM(3), true); //добавить NOP потом
                    else
                        return new data_result_alu((byte)(contents_register + 1), mic.Read_RAM(3));
            }
            return new data_result_alu(0, 0);
        }
        static private data_result_alu ALU_BITE(byte cmd, byte Nbit, byte contents_register)
        {
            switch (cmd)
            {
                case 0: //BCF
                    return new data_result_alu((byte)(contents_register & ~(1 << Nbit)), 0);

                case 1: //BSF
                    return new data_result_alu((byte)(contents_register | (1 << Nbit)), 0);

                case 2: //BTFSC
                    return new data_result_alu(contents_register, 0, (((contents_register >> Nbit) & 1) == 0) ? true : false);

                case 3: //BTFSS
                    return new data_result_alu(contents_register, 0, (((contents_register >> Nbit) & 1) == 1) ? true : false);
            }
            return new data_result_alu(0, 0);
        }
        static private byte Create_Status(int result_operation, int low_order = 0)
        {
            byte Status = 0;

            if (result_operation == 0) //Z
                Status = (byte)(Status | 4);

            if (low_order < 0 || low_order > 255) //DC
                Status = (byte)(Status | 2);

            if (result_operation < 0 || result_operation > 15)//C
                Status = (byte)(Status | 1);
            return Status;
        }//составить новый статус
        static private ushort Adde_MUX(PIC16f887 mic, byte addr)
        {
            if (addr != 0)
                return (ushort)(addr | ((mic.Read_RAM(3) & 96) << 2)); // прямая
            return (ushort)(addr | ((mic.Read_RAM(4) & 128) << 1)); // косвенная
        }//адресация
        static public void Input_values_from_buttons(PIC16f887 mic, int nub_pin, bool mode)
        {
            int numb_bite = Convert.ToInt32(mic.pins[nub_pin].Remove(0, 2)) % 8;
            int pin = Convert.ToInt32(mic.Take_addres_registers("PORT" + mic.pins[nub_pin].Substring(1, 1)), 16);

            mutexObj.WaitOne();
            Events.Add(new Event(pin, numb_bite, mode));
            mutexObj.ReleaseMutex();
        }//добавить событие на входе
        static public int Output_pin_digital_request(PIC16f887 mic, int port, int pin)
        {
            int TRIS = mic.Read_RAM(port + 128);
            int PORT = mic.Read_RAM(port);
            if (((TRIS >> pin) & 1) == 0 || (PORT == 9 && pin > 3))
                return ((PORT >> pin) & 1);
            return -1;
        }
        static public int Find_out_the_register_status(PIC16f887 mic, int addres)
        {
            switch (addres)
            {
                case 512:
                    return mic.WDT | (8 << 16);
                case 513:
                    return mic.Wreg | (8 << 16);
                case 514:
                    return mic.Prescaler_8b | (8 << 16);
                case 515:
                    return mic.Prescaler_16b | (16 << 16);
                default:
                    if(addres >= 0 && addres < 512) 
                        return mic.Read_RAM(addres) | (8 << 16);
                    else
                        return -1;
            }
        }  //состояние по адресу
        static public string Find_out_the_register_name(PIC16f887 mic, int addres)
        {
            switch (addres)
            {
                case 512:
                    return "WDT";
                case 513:
                    return "WREG";
                case 514:
                    return "PRESCALER_8B";
                case 515:
                    return "PRESCALER_16B";
                default:
                    if(addres >= 0 && addres < 512) { 
                    string name = mic.Determine_register_name(addres);
                    if (name != "") 
                        return name;
                    else
                        return "0x" + Convert.ToString(addres, 16).PadLeft(3, '0');
                    }
                    break;
            }
            return "";
        } //название по адресу
        static public int Find_out_the_register_addres(PIC16f887 mic, string name)
        {
            name = name.ToUpper();
            if (!Regex.IsMatch(name, "^\\s*0X([0-9]|A|B|C|D|E|F)+\\s*$") && Array.IndexOf(mic.Get_adrres_registers(),name) == -1)
                return -1;
            switch (name)
            {
                case "WDT":
                    return 512;
                case "WREG":
                    return 513;
                case "PRESCALER_8B":
                    return 514;
                case "PRESCALER_16B":
                    return 515;
                default:
                    if(mic.Key_designations(name) == "name_registers")
                        return Convert.ToInt32(mic.Take_addres_registers(name), 16);
                    return Convert.ToInt32(name.Substring(2), 16);
            }
        } //адрес по названию
        static public bool Check_inclusion(PIC16f887 mic)
        {
            //переферийные устройства
            bool OSFI =   (((mic.Read_RAM(13) >> 7) & 1) == 1) & (((mic.Read_RAM(141) >> 7) & 1) == 1);  //
            bool C2I =    (((mic.Read_RAM(13) >> 6) & 1) == 1) & (((mic.Read_RAM(141) >> 6) & 1) == 1);  // 
            bool C1I =    (((mic.Read_RAM(13) >> 5) & 1) == 1) & (((mic.Read_RAM(141) >> 5) & 1) == 1);  // 
            bool EEI =    (((mic.Read_RAM(13) >> 4) & 1) == 1) & (((mic.Read_RAM(141) >> 4) & 1) == 1);  //
            bool BCLI =   (((mic.Read_RAM(13) >> 3) & 1) == 1) & (((mic.Read_RAM(141) >> 3) & 1) == 1);  //Bus Collision
            bool ULPWUI = (((mic.Read_RAM(13) >> 2) & 1) == 1) & (((mic.Read_RAM(141) >> 2) & 1) == 1);  //
            bool CCP2I =  (((mic.Read_RAM(13) >> 0) & 1) == 1) & (((mic.Read_RAM(141) >> 0) & 1) == 1);  //
            
            bool ADI =    (((mic.Read_RAM(12) >> 6) & 1) == 1) & (((mic.Read_RAM(140) >> 6) & 1) == 1);  //
            bool RCI =    (((mic.Read_RAM(12) >> 5) & 1) == 1) & (((mic.Read_RAM(140) >> 5) & 1) == 1);  //
            bool TXI =    (((mic.Read_RAM(12) >> 4) & 1) == 1) & (((mic.Read_RAM(140) >> 4) & 1) == 1);  //
            bool SSPI =   (((mic.Read_RAM(12) >> 3) & 1) == 1) & (((mic.Read_RAM(140) >> 3) & 1) == 1);  //MSSP interrupt
            bool CCP1I =  (((mic.Read_RAM(12) >> 2) & 1) == 1) & (((mic.Read_RAM(140) >> 2) & 1) == 1);  //
            bool TMR2I =  (((mic.Read_RAM(12) >> 1) & 1) == 1) & (((mic.Read_RAM(140) >> 1) & 1) == 1);  // TMR2
            bool TMR1I =  (((mic.Read_RAM(12) >> 0) & 1) == 1) & (((mic.Read_RAM(140) >> 0) & 1) == 1);  // TMR1

            bool PEI = (((mic.Read_RAM(11) >> 6) & 1) == 1) & (OSFI || C2I || C1I || EEI || BCLI || ULPWUI || CCP2I || ADI || RCI || TXI || SSPI || CCP1I || TMR2I || TMR1I); //любое внешние прерывания


            bool T0I = (((mic.Read_RAM(11) >> 5) & 1) == 1) & (((mic.Read_RAM(11) >> 2) & 1) == 1); //tmr0

            bool INT = (((mic.Read_RAM(11) >> 4) & 1) == 1) & (((mic.Read_RAM(11) >> 1) & 1) == 1); //внешние прерывания

            bool RBI = (((mic.Read_RAM(11) >> 3) & 1) == 1) & (((mic.Read_RAM(11) >> 0) & 1) == 1); //любое внешние прерывания
            bool INTERRUPT = (((mic.Read_RAM(11) >> 7) & 1) == 1) & (PEI | T0I | INT | RBI);
            if (INTERRUPT) { 
                mic.Write_RAM(11, (byte)(mic.Read_RAM(11) & ~128));
                ushort PCL = mic.Read_RAM(2);
                ushort PCLATH = mic.Read_RAM(10);
                ushort PC = (ushort)(((PCLATH & 31) << 8) | PCL);
                mic.Push(PC);

                PC = 4;
                mic.Write_RAM(2, (byte)PC);
                mic.Write_RAM(10, (byte)(PC >> 8));
            }

            return (((mic.Read_RAM(11) >> 7) & 1) == 1) & (PEI | T0I | INT | RBI);
        }
    }
}
