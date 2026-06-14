using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Drawing.Design;
using System.IO;
using System.Linq;
using System.Runtime.Intrinsics.Arm;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Input;
using static System.Net.Mime.MediaTypeNames;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace dip
{
    internal class PIC16f887
    {
        ushort numb_cmd;
        public byte WDT;
        public byte Prescaler_8b;
        public ushort Prescaler_16b;
        public byte Wreg;
        ushort[] Stack;
        int stack_pointer;
        ushort[] ROM;
        byte[] RAM;
        decimal LFINTOSC = 31000;
        decimal HFINTOSC = 8000000;
        decimal time_for_WDT;
        bool T0CKI_previous;
        int time;

        Dictionary<string, ushort> jump_label;
        public string[] pins = new string[] { 
        "RA0", "RA1", "RA2", "RA3", "RA4", "RA5", "RA6", "RA7",
        "RB0", "RB1", "RB2", "RB3", "RB4", "RB5", "RB6", "RB7",
        "RC0", "RC1", "RC2", "RC3", "RC4", "RC5", "RC6", "RC7",
        "RD0", "RD1", "RD2", "RD3", "RD4", "RD5", "RD6", "RD7",
        "RE0", "RE1", "RE2", "RE3"};

        public string[] ports = new string[] {"PORTA", "PORTB", "PORTC", "PORTD", "PORTE"};

        Dictionary<string, string> name_registers = new Dictionary<string, string>() {
            //банк памяти 1
            /*Indirect addr.*/ { "TMR0",   "001"},{ "PCL",    "002"},{ "STATUS", "003"},
            { "FSR",    "004"},{ "PORTA",  "005"},{ "PORTB",  "006"},{ "PORTC",  "007"},
            { "PORTD",  "008"},{ "PORTE",  "009"},{ "PCLATH", "00A"},{ "INTCON", "00B"},
            { "PIR1",   "00C"},{ "PIR2",   "00D"},{ "TMR1L",  "00E"},{ "TMR1H",  "00F"},

            { "T1CON",  "010"},{ "TMR2",   "011"},{ "T2CON",  "012"},{ "SSPBUF", "013"},
            { "SSPCON", "014"},{ "CCPR1L", "015"},{ "CCPR1H", "016"},{ "CCP1CON","017"},
            { "RCSTA",  "018"},{ "TXREG",  "019"},{ "RCREG",  "01A"},{ "CCPR2",  "01B"},
            { "CCPR2H", "01C"},{ "CCP2CON","01D"},{ "ADRESH", "01E"},{ "ADCON0", "01F"},

            //банк памяти 2
            /*Indirect addr.*/ { "OPTION_REG","081"},/*   PCL     */ /*    STATUS    */
            /*      FSR     */ { "TRISA",  "085"},{ "TRISB",  "086"},{ "TRISC",  "087"},
            { "TRISD",  "088"},{ "TRISE",  "089"},/*    PCLATH    */ /*   INTCON     */
            { "PIE1",   "08C"},{ "PIE2",   "08D"},{ "PCON",   "08E"},{ "OSCCON", "08F"},

            { "OSCTUNE","090"},{ "SSPCON2","091"},{ "PR2",    "092"},{ "SSPADD", "093"},
            { "SSPSTAT","094"},{ "WPUB"   ,"095"},{ "IOCB",   "096"},{ "VRCON",  "097"},
            { "TXSTA",  "098"},{ "SPBRG",  "099"},{ "SPBRGH", "09A"},{ "PWM1CON","09B"},
            { "ECCPAS", "09C"},{ "PSTRCON","09D"},{ "ADRESL", "09E"},{ "ADCON1", "09F"},

            //банк памяти 3
            /*Indirect addr.*/ /*     TMR0     */ /*     PCL      */ /*    STATUS    */
            /*     FSR      */ { "WDTCON", "105"},/*     PORTB    */ { "CM1CON0","107"},
            { "CM2CON0","108"},{ "CM2CON1","109"},/*    PCLATH    */ /*    INTCON    */
            { "EEDATA", "10C"},{ "EEADR",  "10D"},{ "EEDATH", "10E"},{ "EEADRH", "10F"},

            //банк памяти 4
            /*Indirect addr.*/ /*     TMR0     */ /*      PCL     */ /*    STATUS    */
            /*     FSR      */ { "SRCON",  "185"},/*     TRISB    */{ "BAUDCTL", "187"},
            { "ANSEL",  "188"},{ "ANSELH", "189"},/*    PCLATH    */ /*    INTCON    */
            { "EECON1", "18C"},{ "EECON2", "18D"} /*            Reserved             */
        };
        Dictionary<string, string> name_bits = new Dictionary<string, string>() {
            { "W",     "0"},
            //STATUS
            { "IRP",   "7"},{ "RP1",   "6"},{ "RP0",   "5"},
                            { "Z",     "2"},{ "DC",    "1"},{ "C",     "0"},
            //PORTA
            { "RA7",   "7"},{ "RA6",   "6"},{ "RA5",   "5"},{ "RA4",   "4"},
            { "RA3",   "3"},{ "RA2",   "2"},{ "RA1",   "1"},{ "RA0",   "0"},

            //PORTB
            { "RB7",   "7"},{ "RB6",   "6"},{ "RB5",   "5"},{ "RB4",   "4"},
            { "RB3",   "3"},{ "RB2",   "2"},{ "RB1",   "1"},{ "RB0",   "0"},

            //PORTC
            { "RC7",   "7"},{ "RC6",   "6"},{ "RC5",   "5"},{ "RC4",   "4"},
            { "RC3",   "3"},{ "RC2",   "2"},{ "RC1",   "1"},{ "RC0",   "0"},

            //PORTD
            { "RD7",   "7"},{ "RD6",   "6"},{ "RD5",   "5"},{ "RD4",   "4"},
            { "RD3",   "3"},{ "RD2",   "2"},{ "RD1",   "1"},{ "RD0",   "0"},

            //PORTE
            { "RE3",   "3"},{ "RE2",   "2"},{ "RE1",   "1"},{ "RE0",   "0"},

            //INTCON
            { "GIE",   "7"},{ "PEIE",  "6"},{ "T0IE",  "5"},{ "INTE",  "4"},
            { "RBIE",  "3"},{ "T0IF",  "2"},{ "INTF",  "1"},{ "RBIF",  "0"},

            //PIR1
                            { "ADIF",  "6"},{ "RCIF",  "5"},{ "TXIF",  "4"},
            { "SSPIF", "3"},{ "CCP1IF","2"},{ "TMR2IF","1"},{ "TMR1IF","0"},

            //PIR2
            { "OSFIF", "7"},{ "C2IF",  "6"},{ "C1IF",  "5"},{ "EEIF",  "4"},
            { "BCLIF", "3"},{ "ULPWUIF","2"},               { "CCP2IF","0"},

            //T1CON
            { "T1GINV", "7"},{ "TMR1GE","6"},{ "T1CKPS1","5"},{ "T1CKPS0","4"},
            { "T1OSCEN","3"},{ "T1SYNC","2"},{ "TMR1CS", "1"},{ "TMR1ON", "0"},

            //T2CON
                              { "TOUTPS3","6"},{ "TOUTPS2","5"},{ "TOUTPS1","4"},
            { "TOUTPS0", "3"},{ "TMR2ON", "2"},{ "T2CKPS1","1"},{ "T2CKPS0","0"},

            //SSPCON
            { "WCOL",    "7"},{ "SSPOV",  "6"},{ "SSPEN",  "5"},{ "CKP",    "4"},
            { "SSPM3",   "3"},{ "SSPM2",  "2"},{ "SSPM1",  "1"},{ "SSPM0",  "0"},

            //CCP1CON
            { "P1M1",    "5"},{ "P1M0",  "5"},{ "DC1B1",   "5"},{ "DC1B0",  "4"},
            { "CCP1M3",  "3"},{ "CCP1M2","2"},{ "CCP1M1",  "1"},{ "CCP1M0", "0"},

            //RCSTA
            { "SPEN",    "7"},{ "RX9",   "6"},{ "SREN",    "5"},{ "CREN",   "4"},
            { "ADDEN",   "3"},{ "FERR",  "2"},{ "OERR",    "1"},{ "RX9D",   "0"},

            //CCP2CON
                                              { "DC2B1",   "5"},{ "DC2B0",  "4"},
            { "CCP2M3",  "3"},{ "CCP2M2","2"},{ "CCP2M1",  "1"},{ "CCP2M0", "0"},

            //ADCON0
            { "ADCS1",   "7"},{ "ADCS0", "6"},{ "CHS3",    "5"},{ "CHS2",   "4"},
            { "CHS1",    "3"},{ "CHS0",  "2"},{"GO/DONE",  "1"},{ "ADON",   "0"},
            //******************************************************************

            //OPTION_REG
            { "RBPU",    "7"},{ "INTEDG","6"},{ "T0CS",    "5"},{ "T0SE",   "4"},
            { "PSA",     "3"},{ "PS2",   "2"},{ "PS1",     "1"},{ "PS0",    "0"},

            //TRISA
            { "TRISA7",  "7"},{ "TRISA6","6"},{ "TRISA5",  "5"},{ "TRISA4", "4"},
            { "TRISA3",  "3"},{ "TRISA2","2"},{ "TRISA1",  "1"},{ "TRISA0", "0"},

            //TRISB
            { "TRISB7",  "7"},{ "TRISB6","6"},{ "TRISB5",  "5"},{ "TRISB4", "4"},
            { "TRISB3",  "3"},{ "TRISB2","2"},{ "TRISB1",  "1"},{ "TRISB0", "0"},

            //TRISC
            { "TRISC7",  "7"},{ "TRISC6","6"},{ "TRISC5",  "5"},{ "TRISC4", "4"},
            { "TRISC3",  "3"},{ "TRISC2","2"},{ "TRISC1",  "1"},{ "TRISC0", "0"},

            //TRISD
            { "TRISD7",  "7"},{ "TRISD6","6"},{ "TRISD5",  "5"},{ "TRISD4", "4"},
            { "TRISD3",  "3"},{ "TRISD2","2"},{ "TRISD1",  "1"},{ "TRISD0", "0"},

            //TRISE
            { "TRISE3",  "3"},{ "TRISE2","2"},{ "TRISE1",  "1"},{ "TRISE0", "0"},


            //PIE1
                              { "ADIE",   "6"},{ "RCIE",    "5"},{ "TXIE",   "4"},
            { "SSPIE",   "3"},{ "CCP1IE", "2"},{ "TMR2IE",  "1"},{ "TMR1IE", "0"},

            //PIE2
            { "OSFIE",   "7"},{ "C2IE",   "6"},{ "C1IE",    "5"},{ "EEIE",   "4"},
            { "BCLIE",   "3"},{ "ULPWUIE","2"},                  { "CCP2IE", "0"},

            //PCON
                                               { "ULPWUE",  "5"},{ "SBOREN", "4"},
                                               { "POR",     "1"},{ "BOR",    "0"},

            //OSCCON
                              { "IRCF2",  "6"},{ "IRCF1",   "5"},{ "IRCF0",  "4"},
            { "OSTS",    "3"},{ "HTS",    "2"},{ "LTS",     "1"},{ "SCS",    "0"},

            //OSCTUNE
                                                                 { "TUN4",   "4"},
            { "TUN3",    "3"},{ "TUN2",   "2"},{ "TUN1",    "1"},{ "TUN0",   "0"},

            //SSPCON2
            { "GCEN",    "7"},{ "ACKSTAT","6"},{ "ACKDT",   "5"},{ "ACKEN",  "4"},
            { "RCEN",    "3"},{ "PEN",    "2"},{ "RSEN",    "1"},{ "SEN",    "0"},

            //SSPMSK
            { "MSK7",    "7"},{ "MSK6",   "6"},{ "MSK5",    "5"},{ "MSK4",   "4"},
            { "MSK3",    "3"},{ "MSK2",   "2"},{ "MSK1",    "1"},{ "MSK0",   "0"},

            //SSPSTAT
            { "SMP",     "7"},{ "CKE",    "6"},{ "D/A",     "5"},{ "P",      "4"},
            { "S",       "3"},{ "R/W",    "2"},{ "UA",      "1"},{ "BF",     "0"},

            //WPUB
            { "WPUB7",   "7"},{ "WPUB6",  "6"},{ "WPUB5",   "5"},{ "WPUB4",  "4"},
            { "WPUB3",   "3"},{ "WPUB2",  "2"},{ "WPUB1",   "1"},{ "WPUB0",  "0"},

            //IOCB
            { "IOCB7",   "7"},{ "IOCB6",  "6"},{ "IOCB5",   "5"},{ "IOCB4",  "4"},
            { "IOCB3",   "3"},{ "IOCB2",  "2"},{ "IOCB1",   "1"},{ "IOCB0",  "0"},

            //VRCON
            { "VREN",    "7"},{ "VROE",   "6"},{ "VRR",     "5"},{ "VRSS",   "4"},
            { "VR3",     "3"},{ "VR2",    "2"},{ "VR1",     "1"},{ "VR0",    "0"},
            
            //TXSTA
            { "CSRC",    "7"},{ "TX9",     "6"},{ "TXEN",    "5"},{ "SYNC",   "4"},
            { "SENDB",   "3"},{ "BRGH",    "2"},{ "TRMT",    "1"},{ "TX9D",   "0"},

            //SPBRG
            { "BRG7",    "7"},{ "BRG6",    "6"},{ "BRG5",    "5"},{ "BRG4",   "4"},
            { "BRG3",    "3"},{ "BRG2",    "2"},{ "BRG1",    "1"},{ "BRG0",   "0"},

            //SPBRGH
            { "BRG15",   "7"},{ "BRG14",   "6"},{ "BRG13",   "5"},{ "BRG12",  "4"},
            { "BRG11",   "3"},{ "BRG10",   "2"},{ "BRG9",    "1"},{ "BRG8",   "0"},

            //PWM1CON
            { "PRSEN",   "7"},{ "PDC6",    "6"},{ "PDC5",    "5"},{ "PDC4",   "4"},
            { "PDC3",    "3"},{ "PDC2",    "2"},{ "PDC1",    "1"},{ "PDC0",   "0"},

            //ECCPAS
            { "ECCPASE", "7"},{ "ECCPAS2", "6"},{ "ECCPAS1", "5"},{ "ECCPAS0","4"},
            { "PSSAC1",  "3"},{ "PSSAC0",  "2"},{ "PSSBD1",  "1"},{ "PSSBD0", "0"},

            //PSTRCON
                                                                  { "STRSYNC", "4"},
            { "STRD",    "3"},{ "STRC",    "2"},{ "STRB",    "1"},{ "STRA",    "0"},

            //ADCON1
            { "ADFM",    "7"},                  { "VCFG1",   "5"},{ "VCFG0",   "4"},
            //******************************************************************

            //WDTCON
                                                                  { "WDTPS3",  "4"},
            { "WDTPS2",  "3"},{ "WDTPS1",  "2"},{ "WDTPS0",  "1"},{ "SWDTEN",  "0"},

            //CM1CON0
            { "C1ON",    "7"},{ "C1OUT",   "6"},{ "C1OE",    "5"},{ "C1POL",   "4"},
                              { "C1R",     "2"},{ "C1CH1",   "1"},{ "C1CH0",   "0"},

            //CM2CON0
            { "C2ON",    "7"},{ "C2OUT",   "6"},{ "C2OE",    "5"},{ "C2POL",   "4"},
                              { "C2R",     "2"},{ "C2CH1",   "1"},{ "C2CH0",   "0"},

            //CM2CON1
            { "MC1OUT",  "7"},{ "MC2OUT",  "6"},{ "C1RSEL",  "5"},{ "C2RSEL",  "4"},
                                                { "T1GSS",   "1"},{ "C2SYNC",  "0"},

            //EEDAT
            { "EEDAT7",  "7"},{ "EEDAT6",  "6"},{ "EEDAT5",  "5"},{ "EEDAT4",  "4"},
            { "EEDAT3",  "3"},{ "EEDAT2",  "2"},{ "EEDAT1",  "1"},{ "EEDAT0",  "0"},

            //EEADR
            { "EEADR7",  "7"},{ "EEADR6",  "6"},{ "EEADR5",  "5"},{ "EEADR4",  "4"},
            { "EEADR3",  "3"},{ "EEADR2",  "2"},{ "EEADR1",  "1"},{ "EEADR0",  "0"},

            //EEADR
                                                { "EEDATH5", "5"},{ "EEDATH4", "4"},
            { "EEDATH3", "3"},{ "EEDATH2", "2"},{ "EEDATH1", "1"},{ "EEDATH0", "0"},

            //EEADRH
                                                                  { "EEADRH4", "4"},
            { "EEADRH3", "3"},{ "EEADRH2", "2"},{ "EEADRH1", "1"},{ "EEADRH0", "0"},

            //******************************************************************

            //SRCON
            { "SR1",     "7"},{ "SR0",     "6"},{ "C1SEN",   "5"},{ "C2REN",   "4"},
            { "PULSS",   "3"},{ "PULSR",   "2"},                  { "FVREN",   "0"},

            //BAUDCTL
            { "ABDOVF",  "7"},{ "RCIDL",   "6"},                  { "SCKP",    "4"},
            { "BRG16",   "3"},                  { "WUE",     "1"},{ "ABDEN",   "0"},

            //ANSEL
            { "ANS7",    "7"},{ "ANS6",    "6"},{ "ANS5",    "5"},{ "ANS4",    "4"},
            { "ANS3",    "3"},{ "ANS2",    "2"},{ "ANS1",    "1"},{ "ANS0",    "0"},

            //ANSELH
                                                { "ANS13",   "5"},{ "ANS12",   "4"},
            { "ANS11",   "3"},{ "ANS10",   "2"},{ "ANS9",    "1"},{ "ANS8",    "0"},

            //EECON1
            { "EEPGD",   "7"},
            { "WRERR",   "3"},{ "WREN",    "2"},{ "WR",      "5"},{ "RD",      "0"}
        };
        Dictionary<string, string> comand = new Dictionary<string, string>(){
            //Байтовые операции
            { "ADDWF",  "000111dfffffff"},
            { "ANDWF",  "000101dfffffff"},
            { "CLRF",   "0000011fffffff"},
            { "CLRW",   "0000010xxxxxxx"},
            { "COMF",   "001001dfffffff"},
            { "DECF",   "000011dfffffff"},
            { "DECFSZ", "001011dfffffff"},
            { "INCF",   "001010dfffffff"},
            { "INCFSZ", "001111dfffffff"},
            { "IORWF",  "000100dfffffff"},
            { "MOVF",   "001000dfffffff"},
            { "MOVWF",  "0000001fffffff"},
            { "NOP",    "0000000xx00000"},
            { "RLF",    "001101dfffffff"},
            { "RRF",    "001100dfffffff"},
            { "SUBWF",  "000010dfffffff"},
            { "SWAPF",  "001110dfffffff"},
            { "XORWF",  "000110dfffffff"},
            //Битовые операции b и f
            { "BCF",    "0100bbbfffffff"},
            { "BSF",    "0101bbbfffffff"},
            { "BTFSC",  "0110bbbfffffff"},
            { "BTFSS",  "0111bbbfffffff"},
            //Операции управления и работы с константами, только X
            { "ADDLW",  "11111xkkkkkkkk"},
            { "ANDLW",  "111001kkkkkkkk"},
            { "CALL",   "100kkkkkkkkkkk"},
            { "CLRWDT", "00000001100100"},
            { "GOTO",   "101kkkkkkkkkkk"},
            { "IORLW",  "111000kkkkkkkk"},
            { "MOVLW",  "1100xxkkkkkkkk"},
            { "RETFIE", "00000000001001"},
            { "RETLW",  "1101xxkkkkkkkk"},
            { "RETURN", "00000000001000"},
            { "SLEEP",  "00000001100011"},
            { "SUBLW",  "11110xkkkkkkkk"},
            { "XORLW",  "111010kkkkkkkk"}
        };
        public PIC16f887()
        {
            T0CKI_previous = false;
            time_for_WDT = 0;
            numb_cmd = 0;
            WDT = 0;
            Prescaler_8b = 0;
            Prescaler_16b = 0;
            Wreg = 0;
            Stack = new ushort[8];
            stack_pointer = 0;
            jump_label = new Dictionary<string, ushort>();
            ROM = new ushort[8191];
            
            RAM = new byte[512];
            RAM[3] = 24;    //STATUS
            RAM[131] = 24; 
            RAM[259] = 24;
            RAM[387] = 24;
            RAM[129] = 255; //OPTION_REG
            RAM[385] = 24;
            RAM[133] = 255; //TRISA
            RAM[134] = 255; //TRISB
            RAM[390] = 255;
            RAM[135] = 255; //TRISC
            RAM[136] = 255; //TRISD
            RAM[137] = 15;  //TRISE
            RAM[142] = 16;  //PCON
            RAM[143] = 96;  //OSCCON
            RAM[146] = 255; //PR2
            RAM[149] = 255; //WPUB
            RAM[152] = 2;   //TXSTA
            RAM[157] = 1;   //PSTRCON
            RAM[157] = 8;   //WDTCON
            RAM[392] = 255; //ANSEL
            RAM[393] = 255;//ANSELH
        } // Power-on
        public PIC16f887(PIC16f887 mic)
        {
            T0CKI_previous = false;
            Prescaler_8b = 0;
            Prescaler_16b = 0;
            time_for_WDT = 0;
            jump_label = new Dictionary<string, ushort>();
            numb_cmd = 0;
            ROM = new ushort[8191];
            Stack = mic.Stack;
            stack_pointer = 0;
            Wreg = mic.Wreg;

            RAM = new byte[512];
            RAM[0] = mic.RAM[0];                       //INDF
            RAM[128] = mic.RAM[128];
            RAM[256] = mic.RAM[256];
            RAM[384] = mic.RAM[384];
            RAM[1] = mic.RAM[1];                       //TMR0
            RAM[257] = mic.RAM[257];
            RAM[3] = (byte)((mic.RAM[3] & 7) | 24);    //STATUS
            RAM[131] = (byte)((mic.RAM[131] & 7) | 24);
            RAM[259] = (byte)((mic.RAM[259] & 7) | 24);
            RAM[387] = (byte)((mic.RAM[387] & 7) | 24);
            RAM[4] = mic.RAM[4];                       //FSR
            RAM[132] = mic.RAM[132];
            RAM[260] = mic.RAM[260];
            RAM[388] = mic.RAM[388];
            RAM[5] = (byte)(mic.RAM[5] & 16);          //PORTA
            RAM[6] = mic.RAM[6];                       //PORTB
            RAM[262] = mic.RAM[262];
            RAM[7] = mic.RAM[7];                       //PORTC
            RAM[8] = mic.RAM[8];                       //PORTD
            RAM[9] = (byte)(mic.RAM[9] & 15);           //PORTE
            RAM[11] = (byte)(mic.RAM[11] & 1);         //INTCON
            RAM[139] = (byte)(mic.RAM[139] & 1);
            RAM[267] = (byte)(mic.RAM[267] & 1);
            RAM[395] = (byte)(mic.RAM[395] & 1);
            RAM[14] = mic.RAM[14];                     //TMR1L
            RAM[15] = mic.RAM[15];                     //TMR1H
            RAM[19] = mic.RAM[19];                     //SSPBUF
            RAM[21] = mic.RAM[21];                     //CCPR1L
            RAM[22] = mic.RAM[22];                     //CCPR1H
            RAM[24] = (byte)(mic.RAM[24] & 1);         //RCSTA
            RAM[27] = mic.RAM[27];                     //CCPR2L
            RAM[28] = mic.RAM[28];                     //CCPR2H
            RAM[30] = mic.RAM[30];                     //ADRESH
            RAM[129] = 255;                            //OPTION_REG
            RAM[385] = 255;                            //OPTION_REG
            RAM[133] = 255;                            //TRISA
            RAM[134] = 255;                            //TRISB
            RAM[135] = 255;                            //TRISC
            RAM[136] = 255;                            //TRISD
            RAM[137] = 15;                             //TRISE
            RAM[142] = (byte)(16 | (mic.RAM[142] & 1));//PCON
            RAM[143] = 96;                             //OSCCON                              //обратить внимание
            RAM[146] = 255;                            //PR2
            RAM[149] = 255;                            //WPUB
            RAM[152] = 2;                              //TXSTA
            RAM[152] = 1;                              //PSTRCON
            RAM[158] = mic.RAM[158];                   //ADRESL
            RAM[261] = 8;                              //WDTCON
            RAM[391] = 64;                             //BAUDCTL
            RAM[392] = mic.RAM[392];                   //ANSEL
            RAM[393] = mic.RAM[393];                   //ANSELH
        } //Reset
        public bool Push(ushort data)
        {
            bool result = true;
            if (stack_pointer > 7) { 
                stack_pointer = 0;
                result = false;
            }
            Stack[stack_pointer] = data;
            stack_pointer++;

            return result;
        }
        public ushort Pop()
        {
            stack_pointer--;
            if (stack_pointer < 0) stack_pointer = 7;
            return Stack[stack_pointer];
        }
        public void CLRWDT()
        {
            WDT = 0;
            if ((RAM[129] & 8) != 0)
                Prescaler_8b = 0;
        }
        public decimal Time_of_1_cycle(int cycle)
        {
            // расчет времени выполнения
            byte OSCCON = RAM[143];
            decimal frequency = 1;
            if (((OSCCON >> 3) & 1) == 0) //Device is running from the internal oscillator (HFINTOSC or LFINTOSC)
            {
                if ((OSCCON >> 4) == 0)
                    frequency = LFINTOSC;
                else
                {
                    decimal t = 1 << (~(OSCCON >> 4) & 7);
                    frequency = HFINTOSC / t;
                }
            }
            decimal Time = 1 / frequency * 4;
            // работа WDT
            if ((RAM[261] & 1) == 1) // включение WDT
            {
                for (int i = 0; i < cycle; i++)
                {
                
                    time_for_WDT += Time * LFINTOSC;
                    while (time_for_WDT >= 1)
                    {
                        Prescaler_16b += (ushort)(1 << (11 - (RAM[261] & 15)));
                        if (Prescaler_16b == 0) // 16 битный предделитель
                            if (((RAM[129] >> 3) & 1) == 1)
                            {
                                Prescaler_8b += (byte)(256 >> (RAM[129] & 7));
                                if (Prescaler_8b == 0)// 8 битный предделитель
                                    WDT++; //сделать переполнение
                            }
                            else
                                WDT++;
                        time_for_WDT = time_for_WDT - 1;
                    }
                }
            }
            // работа Timer0
            if (((RAM[129] >> 5) & 1) == 1) //T0CS = 1
            {
                if ((((RAM[129] >> 4) & 1) == 1 && T0CKI_previous && ((RAM[5] >> 4) & 1) == 0) || (((RAM[129] >> 4) & 1) == 0 && !T0CKI_previous && ((RAM[5] >> 4) & 1) == 1)) // T0SE: 1 RA4: 1 > 0 / T0SE: 0 RA4: 0 > 1
                    Timer0_inc(1);
            }
            else
                Timer0_inc(cycle); //T0CS = 0
            T0CKI_previous = ((RAM[5] >> 4) & 1) == 1;
            
            return Time * cycle;
        }
        private void Timer0_inc(int cycle)
        {
            while (cycle != 0)
            {
                if (((RAM[129] >> 3) & 1) == 0)
                {
                    Prescaler_8b += (byte)(128 >> (RAM[129] & 7));
                    if (Prescaler_8b == 0)
                    {
                        Write_RAM(1, ++RAM[1]);
                    }
                }
                else
                    Write_RAM(1, ++RAM[1]);
                if (RAM[1] == 0) { 
                    Write_RAM(11, (byte)(RAM[11] | 4));
                    return;
                }
                cycle--;
            }
        }
        public bool Save_command(ushort cmd, int addr)
        {
            if (numb_cmd < 8192)
            {
                ROM[addr] = cmd;
                numb_cmd++;
                return true;
            }
            return false;
        }
        public void Write_RAM(int n, byte result)
        {
            switch (n)
            {
                case 0: //INDF
                case 128:
                case 256:
                case 384:
                    Write_RAM(RAM[2], result);
                    break;

                case 1: //TMR0
                case 257:
                    RAM[1] = result;
                    RAM[257] = result;
                    break;

                case 2: //PCL
                case 130:
                case 258:
                case 386:
                    RAM[2] = result;
                    RAM[130] = result;
                    RAM[258] = result;
                    RAM[386] = result;
                    break;

                case 3: //STATUS
                case 131:
                case 259:
                case 387:
                    RAM[3] = result;
                    RAM[131] = result;
                    RAM[259] = result;
                    RAM[387] = result;
                    break;

                case 4: //FSR
                case 132:
                case 260:
                case 388:
                    RAM[4] = result;
                    RAM[132] = result;
                    RAM[260] = result;
                    RAM[388] = result;
                    break;

                case 6: //PORTB
                case 262:


                    RAM[6] = result;
                    RAM[262] = result;
                    break;

                case 9: //PORTE
                    RAM[9] = (byte)(result & 15);
                    break;

                case 10: //PCLATH
                case 138:
                case 266:
                case 394:
                    RAM[10] = (byte)(result & 31);
                    RAM[138] = (byte)(result & 31);
                    RAM[266] = (byte)(result & 31);
                    RAM[394] = (byte)(result & 31);
                    break;

                case 11: //INTCON
                case 139:
                case 267:
                case 395:
                    RAM[11] = result;
                    RAM[139] = result;
                    RAM[267] = result;
                    RAM[395] = result;
                    break;

                case 29: //CCP2CON
                    RAM[29] = (byte)(result & 63);
                    break;

                case 31: //ADCON0
                    RAM[31] = (byte)(result & 223);
                    break;

                case 129: //OPTION_REG
                case 385:
                    RAM[129] = result;
                    RAM[385] = result;
                    break;

                case 134: //TRISB
                case 390:
                    RAM[134] = result;
                    RAM[390] = result;
                    break;

                case 137: //TRISE
                    RAM[137] = (byte)(result & 15);
                    break;

                case 142: //PCON
                    RAM[142] = (byte)(result & 51);
                    break;

                case 143: //OSCCON
                    RAM[143] = (byte)(result & 127);
                    break;

                case 144: //OSCTUNE
                    RAM[144] = (byte)(result & 31);
                    break;

                case 157: //PSTRCON
                    RAM[157] = (byte)(result & 31);
                    break;

                case 159: //ADCON1
                    RAM[159] = (byte)(result & 176);
                    break;

                case 261: //WDTCON
                    RAM[261] = (byte)(result & 31);
                    break;

                case 263: //CM1CON0
                    RAM[263] = (byte)(result & 251);
                    break;

                case 264: //CM2CON0
                    RAM[264] = (byte)(result & 251);
                    break;

                case 265: //CM2CON1
                    RAM[265] = (byte)(result & 249);
                    break;

                case 270: //EEDATH
                    RAM[270] = (byte)(result & 63);
                    break;

                case 271: //EEADRH
                    RAM[271] = (byte)(result & 31);
                    break;

                case 389: //SRCON
                    RAM[389] = (byte)(result & 253);
                    break;

                case 391: //BAUDCTL
                    RAM[391] = (byte)(result & 219);
                    break;

                case 396: //EECON1
                    RAM[396] = (byte)(result & 15);
                    break;

                case 397: //EECON2
                    RAM[397] = (byte)(result & 0);
                    break;

                default:
                    if(n >= 112 & n <= 127)
                    {
                        RAM[n] = result;
                        RAM[n + 128] = result;
                        RAM[n + 256] = result;
                        RAM[n + 384] = result;
                        break;
                    }
                    if ( n >= 240 & n <= 255)
                    {
                        RAM[n - 128] = result;
                        RAM[n] = result;
                        RAM[n + 128] = result;
                        RAM[n + 256] = result;
                        break;
                    }
                    if (n >= 368 & n <= 383)
                    {
                        RAM[n - 256] = result;
                        RAM[n - 128] = result;
                        RAM[n] = result;
                        RAM[n + 128] = result;
                        break;
                    }
                    if (n >= 496 & n <= 511)
                    {
                        RAM[n - 384] = result;
                        RAM[n - 256] = result;
                        RAM[n - 128] = result;
                        RAM[n] = result;
                        break;
                    }
                    RAM[n] = result;
                    break;
            }
        }
        public byte Read_RAM(int n)
        {
            return RAM[n];
        }
        public ushort Read_ROM(int n)
        {
            return ROM[n];
        }
        public string[] Get_adrres_registers()
        {
            string[] result = new string[name_registers.Count + 4];
            int n = 0;
            foreach (var (key, val) in name_registers) { 
                result[n] = key;
                n++;
            }
            result[name_registers.Count] = "WDT";
            result[name_registers.Count + 1] = "WREG";
            result[name_registers.Count + 2] = "PRESCALER_8B";
            result[name_registers.Count + 3] = "PRESCALER_16B";
            return result;
        }  //список всех регистров
        public string Determine_register_name(int value) //название по адресу
        {
            foreach (var (key, val) in name_registers)
            {
                if (Convert.ToInt32(val, 16) == value)
                    return key;
            }
            return "";
        }
        public string Key_designations(string str)
        {
            if (name_registers.ContainsKey(str))
                return "name_registers";
            if (name_bits.ContainsKey(str))
                return "name_bits";
            if (comand.ContainsKey(str))
                return "comand"; 
                if (jump_label.ContainsKey(str))
                return "jump_label";
            return "absent";
        } //определить принадлежность к списку
        public string Take_addres_registers(string str) //адрес по названию
        {
            return name_registers[str]; 
        }
        public string Take_name_bits(string str)
        {
            return name_bits[str];
        }
        public string Take_comand(string str)
        {
            return comand[str];
        }
        public ushort Take_numb_cmd()
        {
            return numb_cmd;
        }
        public ushort Take_jump_label(string str)
        {
            return jump_label[str];
        }
        public bool TryAdd_jump_label(string cmd, ushort numb_cmd)
        {
            if (jump_label.TryAdd(cmd, numb_cmd))
                return true;
            return false;
        }
    }
}
