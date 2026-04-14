using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Threading;

namespace CPU_Emulator
{

    public partial class Form1 : Form
    {
        String[] MM = new string[9999];   //主存
        int PC = 32;                    //16进制的1000，PC从1000开始
        int X;                            //变址寻址的位移量  /*HSVNZC*/
        string[] s1 = { "NOP", "ADD", "SUB", "MUL", "INC", "DEC", "NEC", "JMP", "JC", "MOV", "LDI", "LD", "ST", "", "", "" };
        string[] s2 = { "0000", "0001", "0010", "0011", "0100", "0101", "0110", "0111", "1000", "1001", "1010", "1011", "1100", "1101", "1110", "1111" };
        string[] s3 = { "R0", "R1", "R2", "R3", "R4", "R5", "R6", "R7" };
        string[] s4 = { "000", "001", "010", "011", "100", "101", "110", "111" };
        public Form1()
        {

            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            for (int count = 0; count < 256; count++)    //将“内存”全格式化为00
            {
                MM[count] = "00000000";
                listBoxMemory.Items.Add(count.ToString("X4") + ":" + "00");
            }
            textBox_PC.Text = string.Format("{0:X4}", PC); //初始化PC显示框
        }
        /*---------------- listbox1和listbox2选中同步------------------*/
        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            listBoxMachineInst.SelectedIndex = listBoxAssemInst.SelectedIndex;
        }
        private void listBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            listBoxAssemInst.SelectedIndex = listBoxMachineInst.SelectedIndex;
        }
        private void Setpsw(int v, int c, int n, int z)
        {
            textBox_PSW.Text = "     " + v + "    " + c + "    " + n + "    " + z;
        }
        /*------------------------运算方法---------------------------*/
        private void operation(int i)
        {
            if (i > listBoxAssemInst.Items.Count - 1)
            {
                return;
            }
            X = PC;
            TextBox[] textBoxes = new TextBox[] { textBox_R0, textBox_R1, textBox_R2, textBox_R3, textBox_R4, textBox_R5, textBox_R6, textBox_R7 };
            listBoxAssemInst.SelectedIndex = i;
            listBoxMachineInst.SelectedIndex = i;
            string temp = listBoxMachineInst.Items[i].ToString();
            temp = temp.Replace(" ", "");
            string[] strArray = { temp.Substring(0, 4), temp.Substring(4, 3), temp.Substring(7, 3), temp.Substring(10, 3), temp.Substring(13, 3) };
            int num = 0;                                                  //表示运算结果，用于显示于“内存单元”
            char[] hsvnzc = textBox_PSW.Text.ToCharArray();
            int v = hsvnzc[5] - 48;
            int c = hsvnzc[10] - 48;
            int n = hsvnzc[15] - 48;
            int z = hsvnzc[20] - 48;
            if (strArray[0] != "1010" && strArray[0] != "1011" && strArray[0] != "0000") //不适用于LDI/LD/NOP
            {
                int num1 = Convert.ToInt32(strArray[2], 2);               //源操作数寄存器 索引值，方便操作数组
                int num1_num = Convert.ToInt32(textBoxes[num1].Text, 16); //源寄存器显示框 16进制数值的 10进制表示
                int num2 = Convert.ToInt32(strArray[4], 2);               //目的操作数寄存器 索引值，方便操作数组
                int num2_num = Convert.ToInt32(textBoxes[num2].Text, 16); //目的寄存器显示框 16进制数值的 10进制表示
                /*------------ ADD -----------------*/
                if (strArray[0] == "0001")
                {
                    if (strArray[1] == "001")                            //源操作数(R)
                    {
                        string num1_in_MM;
                        int adr_dec = Convert.ToInt32(MM[num1], 2);
                        num1_in_MM = MM[adr_dec];
                        num1_num = Convert.ToInt32(num1_in_MM, 2);      //得到源操作数
                    }
                    else if (strArray[1] == "010")                      //源操作数(R)+
                    {
                        string num1_in_MM;
                        int adr_dec = Convert.ToInt32(MM[num1], 2);
                        num1_in_MM = MM[adr_dec];
                        num1_num = Convert.ToInt32(num1_in_MM, 2);      //得到源操作数
                        listBoxMemory.Items[num1] = num1.ToString("X4") + ":" + String.Format("{0:X2}", Convert.ToInt32(MM[num1], 2) + 1);
                        MM[num1] = DecimalToBinary(Convert.ToInt32(MM[num1], 2) + 1);
                        textBoxes[num1].Text = string.Format("{0:X4}", Convert.ToInt32(textBoxes[num1].Text, 16) + 1);
                    }
                    else if (strArray[1] == "011")                       //源操作数@(R)+
                    {
                        string num1_in_MM;
                        int adr_dec = Convert.ToInt32(MM[num1], 2);
                        adr_dec = Convert.ToInt32(MM[Convert.ToInt32(MM[num1], 2)], 2);
                        num1_in_MM = MM[adr_dec];
                        num1_num = Convert.ToInt32(num1_in_MM, 2);//得到源操作数
                        listBoxMemory.Items[num1] = num1.ToString("X4") + ":" + String.Format("{0:X2}", Convert.ToInt32(MM[num1], 2) + 1);
                        MM[num1] = DecimalToBinary(Convert.ToInt32(MM[num1], 2) + 1);
                        textBoxes[num1].Text = string.Format("{0:X4}", Convert.ToInt32(textBoxes[num1].Text, 16) + 1);
                    }
                    else if (strArray[1] == "100")                      //源操作数X(R)
                    {
                        string num1_in_MM;
                        int adr_dec = Convert.ToInt32(MM[num1], 2) + X;
                        num1_in_MM = MM[adr_dec];
                        num1_num = Convert.ToInt32(num1_in_MM, 2);//得到源操作数
                        PC += 2;
                        textBox_PC.Text = string.Format("{0:X4}", PC);
                    }

                    if (strArray[3] == "000")                            //目的操作数 R
                    {
                        num = num2_num + num1_num;
                        MM[num2] = DecimalToBinary(num);
                        listBoxMemory.Items[num2] = num2.ToString("X4") + ":" + String.Format("{0:X2}", num);
                        textBoxes[num2].Text = string.Format("{0:X4}", num);
                        textBox_BUS.Text = string.Format("{0:X4}", num);
                    }
                    else if (strArray[3] == "001")                       //目的操作数(R)
                    {
                        string num2_in_MM;
                        int adr_dec = Convert.ToInt32(MM[num2], 2);
                        num2_in_MM = MM[adr_dec];
                        num2_num = Convert.ToInt32(num2_in_MM, 2); //得到目的操作数
                        num = num2_num + num1_num;
                        MM[adr_dec] = DecimalToBinary(num);
                        listBoxMemory.Items[adr_dec] = adr_dec.ToString("X4") + ":" + String.Format("{0:X2}", num);
                        if (adr_dec < 8)
                        {
                            textBoxes[adr_dec].Text = String.Format("{0:X4}", num);
                        }
                        textBox_BUS.Text = String.Format("{0:X4}", num);

                    }
                    else if (strArray[3] == "010")                       //目的操作数(R)+
                    {
                        string num2_in_MM;
                        int adr_dec = Convert.ToInt32(MM[num2], 2);
                        num2_in_MM = MM[adr_dec];
                        num2_num = Convert.ToInt32(num2_in_MM, 2);//得到目的操作数
                        num = num2_num + num1_num;
                        listBoxMemory.Items[num2] = num2.ToString("X4") + ":" + String.Format("{0:X2}", Convert.ToInt32(MM[num2], 2) + 1);
                        MM[adr_dec] = DecimalToBinary(num);
                        MM[num2] = DecimalToBinary(Convert.ToInt32(MM[num2], 2) + 1);
                        listBoxMemory.Items[adr_dec] = adr_dec.ToString("X4") + ":" + String.Format("{0:X2}", num);
                        textBoxes[num2].Text = string.Format("{0:X4}", Convert.ToInt32(textBoxes[num2].Text, 16) + 1);
                        if (adr_dec < 8)
                        {
                            textBoxes[adr_dec].Text = String.Format("{0:X4}", num);
                        }
                        textBox_BUS.Text = String.Format("{0:X4}", num);

                    }
                    else if (strArray[3] == "011")                       //目的操作数@(R)+
                    {
                        string num2_in_MM;
                        int adr_dec = Convert.ToInt32(MM[num2], 2);
                        adr_dec = Convert.ToInt32(MM[Convert.ToInt32(MM[num2], 2)], 2);
                        num2_in_MM = MM[adr_dec];
                        num2_num = Convert.ToInt32(num2_in_MM, 2);//得到目的操作数
                        num = num2_num + num1_num;
                        listBoxMemory.Items[num2] = num2.ToString("X4") + ":" + String.Format("{0:X2}", Convert.ToInt32(MM[num2], 2) + 1);
                        MM[adr_dec] = DecimalToBinary(num);
                        MM[num2] = DecimalToBinary(Convert.ToInt32(MM[num2], 2) + 1);
                        listBoxMemory.Items[adr_dec] = adr_dec.ToString("X4") + ":" + String.Format("{0:X2}", num);
                        textBoxes[num2].Text = string.Format("{0:X4}", Convert.ToInt32(textBoxes[num2].Text, 16) + 1);
                        if (adr_dec < 8)
                        {
                            textBoxes[adr_dec].Text = String.Format("{0:X4}", num);
                        }
                        textBox_BUS.Text = String.Format("{0:X4}", num);
                    }
                    else if (strArray[3] == "100")                       //目的操作数X(R)
                    {
                        string num2_in_MM;
                        int adr_dec = Convert.ToInt32(MM[num2], 2) + X;
                        num2_in_MM = MM[adr_dec];
                        num2_num = Convert.ToInt32(num2_in_MM, 2);//得到目的操作数
                        num = num2_num + num1_num;
                        MM[adr_dec] = DecimalToBinary(num);
                        listBoxMemory.Items[adr_dec] = adr_dec.ToString("X4") + ":" + String.Format("{0:X2}", num);
                        PC += 2;
                        textBox_PC.Text = string.Format("{0:X4}", PC);
                        if (adr_dec < 8)
                        {
                            textBoxes[adr_dec].Text = String.Format("{0:X4}", num);
                        }
                        textBox_BUS.Text = String.Format("{0:X4}", num);
                    }
                    if (num < 0)
                    {
                        n = 1;
                    }
                    else
                    {
                        n = 0;
                    }
                    if (num == 0)
                    {
                        z = 1;
                    }
                    else
                    {
                        z = 0;
                    }
                    if (num > 127 && num < -128)
                    {
                        v = 1;
                    }
                    else
                    {
                        v = 0;
                    }
                    if (num > 255)
                    {
                        c = 1;
                        num -= 256;
                    }
                    else
                    {
                        c = 0;
                    }
                    Setpsw(v, c, n, z);

                }
                /*---------------- SUB ----------------------*/
                else if (strArray[0] == "0010")
                {
                    if (strArray[1] == "001")                           //源操作数(R)
                    {
                        string num1_in_MM;
                        int adr_dec = Convert.ToInt32(MM[num1], 2);
                        num1_in_MM = MM[adr_dec];
                        num1_num = Convert.ToInt32(num1_in_MM, 2);//得到源操作数
                    }
                    else if (strArray[1] == "010")                      //源操作数(R)+
                    {
                        string num1_in_MM;
                        int adr_dec = Convert.ToInt32(MM[num1], 2);
                        num1_in_MM = MM[adr_dec];
                        num1_num = Convert.ToInt32(num1_in_MM, 2);//得到源操作数
                        listBoxMemory.Items[num1] = num1.ToString("X4") + ":" + String.Format("{0:X2}", Convert.ToInt32(MM[num1], 2) + 1);
                        MM[num1] = DecimalToBinary(Convert.ToInt32(MM[num1], 2) + 1);
                        textBoxes[num1].Text = string.Format("{0:X4}", Convert.ToInt32(textBoxes[num1].Text, 16) + 1);
                    }
                    else if (strArray[1] == "011")                      //源操作数@(R)+
                    {
                        string num1_in_MM;
                        int adr_dec = Convert.ToInt32(MM[num1], 2);
                        adr_dec = Convert.ToInt32(MM[Convert.ToInt32(MM[num1], 2)], 2);
                        num1_in_MM = MM[adr_dec];
                        num1_num = Convert.ToInt32(num1_in_MM, 2);//得到源操作数
                        listBoxMemory.Items[num1] = num1.ToString("X4") + ":" + String.Format("{0:X2}", Convert.ToInt32(MM[num1], 2) + 1);
                        MM[num1] = DecimalToBinary(Convert.ToInt32(MM[num1], 2) + 1);
                        textBoxes[num1].Text = string.Format("{0:X4}", Convert.ToInt32(textBoxes[num1].Text, 16) + 1);
                    }
                    else if (strArray[1] == "100")                      //源操作数X(R)
                    {
                        string num1_in_MM;
                        int adr_dec = Convert.ToInt32(MM[num1], 2) + X;
                        num1_in_MM = MM[adr_dec];
                        num1_num = Convert.ToInt32(num1_in_MM, 2);//得到源操作数
                        PC += 2;
                        textBox_PC.Text = string.Format("{0:X4}", PC);
                    }

                    if (strArray[3] == "000")                           //目的操作数 R
                    {
                        num = num2_num - num1_num;
                        MM[num2] = DecimalToBinary(num);
                        listBoxMemory.Items[num2] = num2.ToString("X4") + ":" + String.Format("{0:X2}", num);
                        textBoxes[num2].Text = string.Format("{0:X4}", num);
                        textBox_BUS.Text = String.Format("{0:X4}", num);
                    }
                    if (strArray[3] == "001")                           //目的操作数(R)
                    {
                        string num2_in_MM;
                        int adr_dec = Convert.ToInt32(MM[num2], 2);
                        num2_in_MM = MM[adr_dec];
                        num2_num = Convert.ToInt32(num2_in_MM, 2);//得到目的操作数
                        num = num2_num - num1_num;
                        MM[adr_dec] = DecimalToBinary(num);
                        listBoxMemory.Items[adr_dec] = adr_dec.ToString("X4") + ":" + String.Format("{0:X2}", num);
                        if (adr_dec < 8)
                        {
                            textBoxes[adr_dec].Text = String.Format("{0:X4}", num);
                        }
                        textBox_BUS.Text = String.Format("{0:X4}", num);
                    }
                    else if (strArray[3] == "010")                      //目的操作数(R)+
                    {
                        string num2_in_MM;
                        int adr_dec = Convert.ToInt32(MM[num2], 2);
                        num2_in_MM = MM[adr_dec];
                        num2_num = Convert.ToInt32(num2_in_MM, 2);//得到目的操作数
                        num = num2_num - num1_num;
                        listBoxMemory.Items[num2] = num2.ToString("X4") + ":" + String.Format("{0:X2}", Convert.ToInt32(MM[num2], 2) + 1);
                        MM[adr_dec] = DecimalToBinary(num);
                        MM[num2] = DecimalToBinary(Convert.ToInt32(MM[num2], 2) + 1);
                        listBoxMemory.Items[adr_dec] = adr_dec.ToString("X4") + ":" + String.Format("{0:X2}", num);
                        textBoxes[num2].Text = string.Format("{0:X4}", Convert.ToInt32(textBoxes[num2].Text, 16) + 1);
                        if (adr_dec < 8)
                        {
                            textBoxes[adr_dec].Text = String.Format("{0:X4}", num);
                        }
                        textBox_BUS.Text = String.Format("{0:X4}", num);
                    }
                    else if (strArray[3] == "011")                      //目的操作数@(R)+
                    {
                        string num2_in_MM;
                        int adr_dec = Convert.ToInt32(MM[num2], 2);
                        adr_dec = Convert.ToInt32(MM[Convert.ToInt32(MM[num2], 2)], 2);
                        num2_in_MM = MM[adr_dec];
                        num2_num = Convert.ToInt32(num2_in_MM, 2);//得到目的操作数
                        num = num2_num - num1_num;
                        listBoxMemory.Items[num2] = num2.ToString("X4") + ":" + String.Format("{0:X2}", Convert.ToInt32(MM[num2], 2) + 1);
                        MM[adr_dec] = DecimalToBinary(num);
                        MM[num2] = DecimalToBinary(Convert.ToInt32(MM[num2], 2) + 1);
                        listBoxMemory.Items[adr_dec] = adr_dec.ToString("X4") + ":" + String.Format("{0:X2}", num);
                        textBoxes[num2].Text = string.Format("{0:X4}", Convert.ToInt32(textBoxes[num2].Text, 16) + 1);
                        if (adr_dec < 8)
                        {
                            textBoxes[adr_dec].Text = String.Format("{0:X4}", num);
                        }
                        textBox_BUS.Text = String.Format("{0:X4}", num);
                    }
                    else if (strArray[3] == "100")                     //目的操作数X(R)
                    {
                        string num2_in_MM;
                        int adr_dec = Convert.ToInt32(MM[num2], 2) + X;
                        num2_in_MM = MM[adr_dec];
                        num2_num = Convert.ToInt32(num2_in_MM, 2);//得到目的操作数
                        num = num2_num - num1_num;
                        MM[adr_dec] = DecimalToBinary(num);
                        listBoxMemory.Items[adr_dec] = adr_dec.ToString("X4") + ":" + String.Format("{0:X2}", num);
                        PC += 2;
                        textBox_PC.Text = string.Format("{0:X4}", PC);
                        if (adr_dec < 8)
                        {
                            textBoxes[adr_dec].Text = String.Format("{0:X4}", num);
                        }
                        textBox_BUS.Text = String.Format("{0:X4}", num);
                    }
                    if (num < 0)
                    {
                        n = 1;
                    }
                    else
                    {
                        n = 0;
                    }
                    if (num == 0)
                    {
                        z = 1;
                    }
                    else
                    {
                        z = 0;
                    }
                    if (num > 127 && num < -128)
                    {
                        v = 1;
                    }
                    else
                    {
                        v = 0;
                    }
                    if (num > 255)
                    {
                        c = 1;
                        num -= 256;
                    }
                    else
                    {
                        c = 0;
                    }
                    Setpsw(v, c, n, z);
                }
                /*------------- MUL -------------------*/
                else if (strArray[0] == "0011")
                {
                    if (strArray[1] == "001")                           //源操作数(R)
                    {
                        string num1_in_MM;
                        int adr_dec = Convert.ToInt32(MM[num1], 2);
                        num1_in_MM = MM[adr_dec];
                        num1_num = Convert.ToInt32(num1_in_MM, 2);//得到源操作数
                    }
                    else if (strArray[1] == "010")                      //源操作数(R)+
                    {
                        string num1_in_MM;
                        int adr_dec = Convert.ToInt32(MM[num1], 2);
                        num1_in_MM = MM[adr_dec];
                        num1_num = Convert.ToInt32(num1_in_MM, 2);//得到源操作数
                        listBoxMemory.Items[num1] = num1.ToString("X4") + ":" + String.Format("{0:X2}", Convert.ToInt32(MM[num1], 2) + 1);
                        MM[num1] = DecimalToBinary(Convert.ToInt32(MM[num1], 2) + 1);

                        textBoxes[num1].Text = string.Format("{0:X4}", Convert.ToInt32(textBoxes[num1].Text, 16) + 1);
                    }
                    else if (strArray[1] == "011")                      //源操作数@(R)+
                    {
                        string num1_in_MM;
                        int adr_dec = Convert.ToInt32(MM[num1], 2);
                        adr_dec = Convert.ToInt32(MM[Convert.ToInt32(MM[num1], 2)], 2);
                        num1_in_MM = MM[adr_dec];
                        num1_num = Convert.ToInt32(num1_in_MM, 2);//得到源操作数
                        listBoxMemory.Items[num1] = num1.ToString("X4") + ":" + String.Format("{0:X2}", Convert.ToInt32(MM[num1], 2) + 1);
                        MM[num1] = DecimalToBinary(Convert.ToInt32(MM[num1], 2) + 1);

                        textBoxes[num1].Text = string.Format("{0:X4}", Convert.ToInt32(textBoxes[num1].Text, 16) + 1);
                    }
                    else if (strArray[1] == "100")                      //源操作数X(R)
                    {
                        string num1_in_MM;
                        int adr_dec = Convert.ToInt32(MM[num1], 2) + X;
                        num1_in_MM = MM[adr_dec];
                        num1_num = Convert.ToInt32(num1_in_MM, 2);//得到源操作数
                        PC += 2;
                        textBox_PC.Text = string.Format("{0:X4}", PC);
                    }

                    if (strArray[3] == "000")                           //目的操作数 R
                    {
                        num = num2_num * num1_num;
                        MM[num2] = DecimalToBinary(num);
                        listBoxMemory.Items[num2] = num2.ToString("X4") + ":" + String.Format("{0:X2}", num);
                        textBoxes[num2].Text = string.Format("{0:X4}", num);
                        textBox_BUS.Text = String.Format("{0:X4}", num);
                    }
                    if (strArray[3] == "001")                           //目的操作数(R)
                    {
                        string num2_in_MM;
                        int adr_dec = Convert.ToInt32(MM[num2], 2);
                        num2_in_MM = MM[adr_dec];
                        num2_num = Convert.ToInt32(num2_in_MM, 2);//得到目的操作数
                        num = num2_num * num1_num;
                        MM[adr_dec] = DecimalToBinary(num);
                        listBoxMemory.Items[adr_dec] = adr_dec.ToString("X4") + ":" + String.Format("{0:X2}", num);
                        if (adr_dec < 8)
                        {
                            textBoxes[adr_dec].Text = String.Format("{0:X4}", num);
                        }
                        textBox_BUS.Text = String.Format("{0:X4}", num);

                    }
                    else if (strArray[3] == "010")                      //目的操作数(R)+
                    {
                        string num2_in_MM;
                        int adr_dec = Convert.ToInt32(MM[num2], 2);
                        num2_in_MM = MM[adr_dec];
                        num2_num = Convert.ToInt32(num2_in_MM, 2);//得到目的操作数
                        num = num2_num * num1_num;
                        listBoxMemory.Items[num2] = num2.ToString("X4") + ":" + String.Format("{0:X2}", Convert.ToInt32(MM[num2], 2) + 1);
                        MM[adr_dec] = DecimalToBinary(num);
                        MM[num2] = DecimalToBinary(Convert.ToInt32(MM[num2], 2) + 1);
                        listBoxMemory.Items[adr_dec] = adr_dec.ToString("X4") + ":" + String.Format("{0:X2}", num);
                        textBoxes[num2].Text = string.Format("{0:X4}", Convert.ToInt32(textBoxes[num2].Text, 16) + 1);
                        if (adr_dec < 8)
                        {
                            textBoxes[adr_dec].Text = String.Format("{0:X4}", num);
                        }
                        textBox_BUS.Text = String.Format("{0:X4}", num);
                    }
                    else if (strArray[3] == "011")                      //目的操作数@(R)+
                    {
                        string num2_in_MM;
                        int adr_dec = Convert.ToInt32(MM[num2], 2);
                        adr_dec = Convert.ToInt32(MM[Convert.ToInt32(MM[num2], 2)], 2);
                        num2_in_MM = MM[adr_dec];
                        num2_num = Convert.ToInt32(num2_in_MM, 2);//得到目的操作数
                        num = num2_num * num1_num;
                        listBoxMemory.Items[num2] = num2.ToString("X4") + ":" + String.Format("{0:X2}", Convert.ToInt32(MM[num2], 2) + 1);
                        MM[adr_dec] = DecimalToBinary(num);
                        MM[num2] = DecimalToBinary(Convert.ToInt32(MM[num2], 2) + 1);
                        listBoxMemory.Items[adr_dec] = adr_dec.ToString("X4") + ":" + String.Format("{0:X2}", num);
                        textBoxes[num2].Text = string.Format("{0:X4}", Convert.ToInt32(textBoxes[num2].Text, 16) + 1);
                        if (adr_dec < 8)
                        {
                            textBoxes[adr_dec].Text = String.Format("{0:X4}", num);
                        }
                        textBox_BUS.Text = String.Format("{0:X4}", num);
                    }
                    else if (strArray[3] == "100")                     //目的操作数X(R)
                    {
                        string num2_in_MM;
                        int adr_dec = Convert.ToInt32(MM[num2], 2) + X;
                        num2_in_MM = MM[adr_dec];
                        num2_num = Convert.ToInt32(num2_in_MM, 2);//得到目的操作数
                        num = num2_num * num1_num;
                        MM[adr_dec] = DecimalToBinary(num);
                        listBoxMemory.Items[adr_dec] = adr_dec.ToString("X4") + ":" + String.Format("{0:X2}", num);
                        PC += 2;
                        if (adr_dec < 8)
                        {
                            textBoxes[adr_dec].Text = String.Format("{0:X4}", num);
                        }
                        textBox_PC.Text = string.Format("{0:X4}", PC);
                        textBox_BUS.Text = String.Format("{0:X4}", num);
                    }
                    if (num == 0)
                    {
                        z = 1;
                    }
                    else
                    {
                        z = 0;
                    }
                    if (num > 255)
                    {
                        c = 1;
                        num -= 256;
                    }
                    else
                    {
                        c = 0;
                    }
                    Setpsw(v, c, n, z);

                }/*--------------- MOV --------------------*/
                else if (strArray[0] == "1001")
                {
                    if (strArray[1] == "001")                    //源操作数 (R)
                    {
                        string num1_in_MM;
                        int adr_dec = Convert.ToInt32(MM[num1], 2);
                        num1_in_MM = MM[adr_dec];
                        num1_num = Convert.ToInt32(num1_in_MM, 2);
                    }
                    else if (strArray[1] == "010")                    //源操作数 (R)+
                    {
                        string num1_in_MM;
                        int adr_dec = Convert.ToInt32(MM[num1], 2);
                        num1_in_MM = MM[adr_dec];
                        num1_num = Convert.ToInt32(num1_in_MM, 2);//得到源操作数
                        listBoxMemory.Items[num1] = num1.ToString("X4") + ":" + String.Format("{0:X2}", Convert.ToInt32(MM[num1], 2) + 1);
                        MM[num1] = DecimalToBinary(Convert.ToInt32(MM[num1], 2) + 1);
                        textBoxes[num1].Text = string.Format("{0:X4}", Convert.ToInt32(textBoxes[num1].Text, 16) + 1);
                    }
                    else if (strArray[1] == "011")                    //源操作数 @(R)+
                    {
                        string num1_in_MM;
                        int adr_dec = Convert.ToInt32(MM[num1], 2);
                        adr_dec = Convert.ToInt32(MM[Convert.ToInt32(MM[num1], 2)], 2);
                        num1_in_MM = MM[adr_dec];
                        num1_num = Convert.ToInt32(num1_in_MM, 2);//得到源操作数
                        listBoxMemory.Items[num1] = num1.ToString("X4") + ":" + String.Format("{0:X2}", Convert.ToInt32(MM[num1], 2) + 1);
                        MM[num1] = DecimalToBinary(Convert.ToInt32(MM[num1], 2) + 1);
                        textBoxes[num1].Text = string.Format("{0:X4}", Convert.ToInt32(textBoxes[num1].Text, 16) + 1);
                    }
                    else if (strArray[1] == "100")                   //源操作数X(R)
                    {
                        string num1_in_MM;
                        int adr_dec = Convert.ToInt32(MM[num1], 2) + X;
                        num1_in_MM = MM[adr_dec];
                        num1_num = Convert.ToInt32(num1_in_MM, 2);//得到源操作数
                        PC += 2;
                        textBox_PC.Text = string.Format("{0:X4}", PC);
                    }

                    if (strArray[3] == "000")                        //目的操作数 R
                    {
                        MM[num2] = DecimalToBinary(num1_num);
                        listBoxMemory.Items[num2] = num2.ToString("X4") + ":" + String.Format("{0:X2}", num1_num);
                        textBoxes[num2].Text = string.Format("{0:X4}", num1_num);
                        num = num1_num;
                        textBox_BUS.Text = String.Format("{0:X4}", num);
                    }
                    else if (strArray[3] == "001")                   //目的操作数(R)
                    {
                        int adr_dec = Convert.ToInt32(MM[num2], 2);
                        MM[adr_dec] = Convert.ToString(num1_num, 2);
                        listBoxMemory.Items[adr_dec] = adr_dec.ToString("X4") + ":" + String.Format("{0:X2}", num1_num);
                        num = num1_num;
                        textBoxMemUnit.Text = String.Format("{0:X2}", num1_num);
                        textBox_BUS.Text = String.Format("{0:X4}", num);
                    }
                    else if (strArray[3] == "010")                  //目的操作数(R)+
                    {
                        int adr_dec = Convert.ToInt32(MM[num2], 2);
                        MM[adr_dec] = Convert.ToString(num1_num, 2);
                        num = num1_num;
                        listBoxMemory.Items[num2] = num2.ToString("X4") + ":" + String.Format("{0:X2}", Convert.ToInt32(MM[num2], 2) + 1);
                        MM[num2] = DecimalToBinary(Convert.ToInt32(MM[num2], 2) + 1);
                        listBoxMemory.Items[adr_dec] = adr_dec.ToString("X4") + ":" + String.Format("{0:X2}", num1_num);
                        textBoxes[num2].Text = string.Format("{0:X4}", Convert.ToInt32(textBoxes[num2].Text, 16) + 1);
                        textBoxMemUnit.Text = String.Format("{0:X2}", num1_num);
                        if (adr_dec < 8)
                        {
                            textBoxes[adr_dec].Text = String.Format("{0:X4}", num1_num);
                        }
                        textBox_BUS.Text = String.Format("{0:X4}", num);
                    }
                    else if (strArray[3] == "011")                  //目的操作数@(R)+
                    {
                        int adr_dec = Convert.ToInt32(MM[num2], 2);
                        adr_dec = Convert.ToInt32(MM[Convert.ToInt32(MM[num2], 2)], 2);
                        MM[adr_dec] = Convert.ToString(num1_num, 2);
                        num = num1_num;
                        listBoxMemory.Items[num2] = num2.ToString("X4") + ":" + String.Format("{0:X2}", Convert.ToInt32(MM[num2], 2) + 1);
                        MM[num2] = DecimalToBinary(Convert.ToInt32(MM[num2], 2) + 1);
                        listBoxMemory.Items[adr_dec] = adr_dec.ToString("X4") + ":" + String.Format("{0:X2}", num1_num);
                        textBoxes[num2].Text = string.Format("{0:X4}", Convert.ToInt32(textBoxes[num2].Text, 16) + 1);
                        textBoxMemUnit.Text = String.Format("{0:X2}", num1_num);
                        if (adr_dec < 8)
                        {
                            textBoxes[adr_dec].Text = String.Format("{0:X4}", num1_num);
                        }
                        textBox_BUS.Text = String.Format("{0:X4}", num);
                    }
                    else if (strArray[3] == "100")                  //目的操作数X(R)
                    {
                        int adr_dec = Convert.ToInt32(MM[num2], 2) + X;
                        MM[adr_dec] = Convert.ToString(num1_num, 2);
                        listBoxMemory.Items[adr_dec] = adr_dec.ToString("X4") + ":" + String.Format("{0:X2}", num1_num);
                        num = num1_num;
                        PC += 2;
                        textBox_PC.Text = string.Format("{0:X4}", PC);
                        textBoxMemUnit.Text = String.Format("{0:X2}", num1_num);
                        if (adr_dec < 8)
                        {
                            textBoxes[adr_dec].Text = String.Format("{0:X4}", num1_num);
                        }
                        textBox_BUS.Text = String.Format("{0:X4}", num);
                    }
                }

                /*--------------- JMP --------------------------*/
                else if (strArray[0] == "0111")
                {
                    if (strArray[3] == "000")
                    {
                        PC = Convert.ToInt32(num2_num.ToString(), 10);
                        num = PC;
                        textBox_PC.Text = string.Format("{0:X4}", PC);
                        textBox_BUS.Text = String.Format("{0:X4}", PC);
                    }
                    else if (strArray[3] == "001") //(R)
                    {
                        PC = Convert.ToInt32(MM[Convert.ToInt32(MM[num2], 2)], 2);
                        num = PC;
                        textBox_PC.Text = string.Format("{0:X4}", PC);
                        textBox_BUS.Text = String.Format("{0:X4}", PC);
                    }
                    else if (strArray[3] == "010") //(R)+
                    {
                        PC = Convert.ToInt32(MM[Convert.ToInt32(MM[num2], 2)], 2);
                        textBox_PC.Text = string.Format("{0:X4}", PC);
                        textBox_BUS.Text = String.Format("{0:X4}", PC);
                        listBoxMemory.Items[num2] = num2.ToString("X4") + ":" + String.Format("{0:X2}", Convert.ToInt32(MM[num2], 2) + 1);
                        MM[num2] = DecimalToBinary(Convert.ToInt32(MM[num2], 2) + 1);
                        num = PC;
                        textBoxes[num2].Text = string.Format("{0:X2}", Convert.ToInt32(textBoxes[num2].Text, 16) + 1);
                    }
                    else if (strArray[3] == "011") //@(R)+
                    {
                        PC = Convert.ToInt32(MM[Convert.ToInt32(MM[Convert.ToInt32(MM[num2], 2)], 2)], 2);
                        textBox_PC.Text = string.Format("{0:X4}", PC);
                        textBox_BUS.Text = String.Format("{0:X4}", PC);
                        listBoxMemory.Items[num2] = num2.ToString("X4") + ":" + String.Format("{0:X2}", Convert.ToInt32(MM[num2], 2) + 1);
                        MM[num2] = DecimalToBinary(Convert.ToInt32(MM[num2], 2) + 1);
                        num = PC;
                        textBoxes[num2].Text = string.Format("{0:X2}", Convert.ToInt32(textBoxes[num2].Text, 16) + 1);
                    }
                    else if (strArray[3] == "100") //X(R)
                    {
                        PC = Convert.ToInt32(MM[Convert.ToInt32(MM[num2], 2) + X], 2);
                        textBox_PC.Text = string.Format("{0:X4}", PC);
                        textBox_BUS.Text = String.Format("{0:X4}", PC);
                        num = PC;
                    }
                }
                /*---------------- JC -------------------*/
                else if (strArray[0] == "1000")
                {
                    if (strArray[4] == "010")     //N
                    {
                        if (n == 1)
                        {
                            PC = Convert.ToInt32(num1_num.ToString(), 10);
                            num = PC;
                            textBox_PC.Text = string.Format("{0:X4}", PC);
                            textBox_BUS.Text = String.Format("{0:X4}", PC);
                        }
                        else
                        {
                            textBox_BUS.Text = "0000";
                        }
                    }
                    else if (strArray[4] == "001") //Z
                    {
                        if (z == 1)
                        {

                            PC = Convert.ToInt32(num1_num.ToString(), 10);
                            num = PC;
                            textBox_PC.Text = string.Format("{0:X4}", PC);
                            textBox_BUS.Text = String.Format("{0:X4}", PC);
                        }
                        else
                        {
                            textBox_BUS.Text = "0000";
                        }
                    }

                }
                /*-------------- DEC ------------------*/
                if (strArray[0] == "0101")
                {
                    if (strArray[3] == "000")
                    {
                        num = num2_num - 1;
                        textBoxes[num2].Text = string.Format("{0:X4}", num);
                        MM[num2] = DecimalToBinary(num);
                        listBoxMemory.Items[num2] = num2.ToString("X4") + ":" + String.Format("{0:X2}", num);
                        textBox_BUS.Text = String.Format("{0:X4}", num);
                    }
                    else if (strArray[3] == "001")  //DEC (R)
                    {
                        string num2_in_MM;
                        int adr_dec = Convert.ToInt32(MM[num2], 2);
                        num2_in_MM = MM[adr_dec];
                        num2_num = Convert.ToInt32(num2_in_MM, 2);
                        num = num2_num - 1;
                        MM[adr_dec] = DecimalToBinary(num);
                        listBoxMemory.Items[adr_dec] = adr_dec.ToString("X4") + ":" + String.Format("{0:X2}", num);
                        if (adr_dec < 8)
                        {
                            textBoxes[adr_dec].Text = String.Format("{0:X4}", num1_num);
                        }
                        textBox_BUS.Text = String.Format("{0:X4}", num);
                    }
                    else if (strArray[3] == "010")  //DEC (R)+
                    {
                        string num2_in_MM;
                        int adr_dec = Convert.ToInt32(MM[num2], 2);
                        num2_in_MM = MM[adr_dec];
                        num2_num = Convert.ToInt32(num2_in_MM, 2);
                        num = num2_num - 1;
                        listBoxMemory.Items[num2] = num2.ToString("X4") + ":" + String.Format("{0:X2}", Convert.ToInt32(MM[num2], 2) + 1);
                        MM[adr_dec] = DecimalToBinary(num);
                        MM[num2] = DecimalToBinary(Convert.ToInt32(MM[num2], 2) + 1);
                        listBoxMemory.Items[adr_dec] = adr_dec.ToString("X4") + ":" + String.Format("{0:X2}", num);
                        textBoxes[num2].Text = string.Format("{0:X4}", Convert.ToInt32(textBoxes[num2].Text, 16) + 1);
                        if (adr_dec < 8)
                        {
                            textBoxes[adr_dec].Text = String.Format("{0:X4}", num1_num);
                        }
                        textBox_BUS.Text = String.Format("{0:X4}", num);
                    }
                    else if (strArray[3] == "011")   //DEC @(R)+
                    {
                        string num2_in_MM;
                        int adr_dec = Convert.ToInt32(MM[num2], 2);
                        adr_dec = Convert.ToInt32(MM[adr_dec], 2);
                        num2_in_MM = MM[adr_dec];
                        num2_num = Convert.ToInt32(num2_in_MM, 2);
                        num = num2_num - 1;
                        listBoxMemory.Items[num2] = num2.ToString("X4") + ":" + String.Format("{0:X2}", Convert.ToInt32(MM[num2], 2) + 1);
                        MM[adr_dec] = DecimalToBinary(num);
                        MM[num2] = DecimalToBinary(Convert.ToInt32(MM[num2], 2) + 1);
                        listBoxMemory.Items[adr_dec] = adr_dec.ToString("X4") + ":" + String.Format("{0:X2}", num);
                        textBoxes[num2].Text = string.Format("{0:X4}", Convert.ToInt32(MM[num2], 2));
                        if (adr_dec < 8)
                        {
                            textBoxes[adr_dec].Text = String.Format("{0:X4}", num1_num);
                        }
                        textBox_BUS.Text = String.Format("{0:X4}", num);
                    }
                    else if (strArray[3] == "100")   //DEC X(R)
                    {
                        string num2_in_MM;
                        int adr_dec = Convert.ToInt32(MM[num2], 2) + X;
                        num2_in_MM = MM[adr_dec];
                        num2_num = Convert.ToInt32(num2_in_MM, 2);
                        num = num2_num - 1;
                        MM[adr_dec] = DecimalToBinary(num);
                        listBoxMemory.Items[adr_dec] = adr_dec.ToString("X4") + ":" + String.Format("{0:X2}", num);
                        PC += 2;
                        textBox_PC.Text = string.Format("{0:X4}", PC);
                        if (adr_dec < 8)
                        {
                            textBoxes[adr_dec].Text = String.Format("{0:X4}", num1_num);
                        }
                        textBox_BUS.Text = String.Format("{0:X4}", num);
                    }
                    if (num < 0)
                    {
                        n = 1;
                    }
                    else
                    {
                        n = 0;
                    }
                    if (num == 0)
                    {
                        z = 1;
                    }
                    else
                    {
                        z = 0;
                    }
                    if (num > 127 && num < -128)
                    {
                        v = 1;
                    }
                    else
                    {
                        v = 0;
                    }
                    if (num > 255)
                    {
                        c = 1;
                        num -= 256;
                    }
                    else
                    {
                        c = 0;
                    }
                    Setpsw(v, c, n, z);

                }

                /*************** INC ***************/
                if (strArray[0] == "0100")
                {
                    if (strArray[3] == "000")       //INC R
                    {
                        num = num2_num + 1;
                        textBoxes[num2].Text = string.Format("{0:X4}", num);
                        MM[num2] = DecimalToBinary(num);
                        listBoxMemory.Items[num2] = num2.ToString("X4") + ":" + String.Format("{0:X2}", num);
                        textBox_BUS.Text = String.Format("{0:X4}", num);
                    }
                    else if (strArray[3] == "001")  //INC (R)
                    {
                        string num2_in_MM;
                        int adr_dec = Convert.ToInt32(MM[num2], 2);
                        num2_in_MM = MM[adr_dec];
                        num2_num = Convert.ToInt32(num2_in_MM, 2);
                        num = num2_num + 1;
                        MM[adr_dec] = DecimalToBinary(num);
                        listBoxMemory.Items[adr_dec] = adr_dec.ToString("X4") + ":" + String.Format("{0:X2}", num);
                        if (adr_dec < 8)
                        {
                            textBoxes[adr_dec].Text = String.Format("{0:X4}", num1_num);
                        }
                        textBox_BUS.Text = String.Format("{0:X4}", num);
                    }
                    else if (strArray[3] == "010")  //INC (R)+
                    {
                        string num2_in_MM;
                        int adr_dec = Convert.ToInt32(MM[num2], 2);
                        num2_in_MM = MM[adr_dec];
                        num2_num = Convert.ToInt32(num2_in_MM, 2);
                        num = num2_num + 1;
                        listBoxMemory.Items[num2] = num2.ToString("X4") + ":" + String.Format("{0:X2}", Convert.ToInt32(MM[num2], 2) + 1);
                        MM[adr_dec] = DecimalToBinary(num);
                        MM[num2] = DecimalToBinary(Convert.ToInt32(MM[num2], 2) + 1);
                        listBoxMemory.Items[adr_dec] = adr_dec.ToString("X4") + ":" + String.Format("{0:X2}", num);
                        textBoxes[num2].Text = string.Format("{0:X4}", Convert.ToInt32(textBoxes[num2].Text, 16) + 1);
                        if (adr_dec < 8)
                        {
                            textBoxes[adr_dec].Text = String.Format("{0:X4}", num1_num);
                        }
                        textBox_BUS.Text = String.Format("{0:X4}", num);
                    }
                    else if (strArray[3] == "011")   //INC @(R)+
                    {
                        string num2_in_MM;
                        int adr_dec = Convert.ToInt32(MM[num2], 2);
                        adr_dec = Convert.ToInt32(MM[adr_dec], 2);
                        num2_in_MM = MM[adr_dec];
                        num2_num = Convert.ToInt32(num2_in_MM, 2);
                        num = num2_num + 1;
                        listBoxMemory.Items[num2] = num2.ToString("X4") + ":" + String.Format("{0:X2}", Convert.ToInt32(MM[num2], 2) + 1);
                        MM[adr_dec] = DecimalToBinary(num);
                        MM[num2] = DecimalToBinary(Convert.ToInt32(MM[num2], 2) + 1);
                        listBoxMemory.Items[adr_dec] = adr_dec.ToString("X4") + ":" + String.Format("{0:X2}", num);
                        textBoxes[num2].Text = string.Format("{0:X4}", Convert.ToInt32(MM[num2], 2));
                        if (adr_dec < 8)
                        {
                            textBoxes[adr_dec].Text = String.Format("{0:X4}", num1_num);
                        }
                        textBox_BUS.Text = String.Format("{0:X4}", num);
                    }
                    else if (strArray[3] == "100")   //INC X(R)
                    {
                        string num2_in_MM;
                        int adr_dec = Convert.ToInt32(MM[num2], 2) + X;
                        num2_in_MM = MM[adr_dec];
                        num2_num = Convert.ToInt32(num2_in_MM, 2);
                        num = num2_num + 1;
                        MM[adr_dec] = DecimalToBinary(num);
                        listBoxMemory.Items[adr_dec] = adr_dec.ToString("X4") + ":" + String.Format("{0:X2}", num);
                        PC += 2;
                        textBox_PC.Text = string.Format("{0:X4}", PC);
                        if (adr_dec < 8)
                        {
                            textBoxes[adr_dec].Text = String.Format("{0:X4}", num1_num);
                        }
                        textBox_BUS.Text = String.Format("{0:X4}", num);
                    }
                    if (num < 0)
                    {
                        n = 1;
                    }
                    else
                    {
                        n = 0;
                    }
                    if (num == 0)
                    {
                        z = 1;
                    }
                    else
                    {
                        z = 0;
                    }
                    if (num > 127 && num < -128)
                    {
                        v = 1;
                    }
                    else
                    {
                        v = 0;
                    }
                    if (num > 255)
                    {
                        c = 1;
                        num -= 256;
                    }
                    else
                    {
                        c = 0;
                    }
                    Setpsw(v, c, n, z);
                }
                /***************** ST ******************/
                if (strArray[0] == "1100")
                {
                    if (strArray[1] == "000")
                    {
                        num = num1_num;
                        int adr_dec1 = Convert.ToInt32(MM[7], 2);
                        MM[adr_dec1] = DecimalToBinary(num);
                        listBoxMemory.Items[adr_dec1] = adr_dec1.ToString("X4") + ":" + String.Format("{0:X2}", num);
                        textBox_BUS.Text = String.Format("{0:X4}", num);
                    }
                    else if (strArray[1] == "001")  //ST (R)
                    {
                        string num2_in_MM;
                        int adr_dec = Convert.ToInt32(MM[num1], 2);
                        num2_in_MM = MM[adr_dec];
                        num2_num = Convert.ToInt32(num2_in_MM, 2);
                        num = num2_num;
                        int adr_dec1 = Convert.ToInt32(MM[7], 2);
                        MM[adr_dec1] = DecimalToBinary(num);
                        listBoxMemory.Items[adr_dec1] = adr_dec1.ToString("X4") + ":" + String.Format("{0:X2}", num);
                        textBox_BUS.Text = String.Format("{0:X4}", num);
                    }
                    else if (strArray[1] == "010")  //ST (R)+
                    {
                        string num2_in_MM;
                        int adr_dec = Convert.ToInt32(MM[num1], 2);
                        num2_in_MM = MM[adr_dec];
                        num2_num = Convert.ToInt32(num2_in_MM, 2);
                        num = num2_num;
                        listBoxMemory.Items[num2] = num2.ToString("X4") + ":" + String.Format("{0:X2}", Convert.ToInt32(MM[num2], 2) + 1);
                        MM[num2] = DecimalToBinary(Convert.ToInt32(MM[num2], 2) + 1);
                        textBoxes[num2].Text = string.Format("{0:X4}", Convert.ToInt32(textBoxes[num2].Text, 16) + 1);
                        int adr_dec1 = Convert.ToInt32(MM[7], 2);
                        MM[adr_dec1] = DecimalToBinary(num);
                        listBoxMemory.Items[adr_dec1] = adr_dec1.ToString("X4") + ":" + String.Format("{0:X2}", num);
                        textBox_BUS.Text = String.Format("{0:X4}", num);
                    }
                    else if (strArray[1] == "011")   //ST @(R)+
                    {
                        string num2_in_MM;
                        int adr_dec = Convert.ToInt32(MM[num1], 2);
                        adr_dec = Convert.ToInt32(MM[adr_dec], 2);
                        num2_in_MM = MM[adr_dec];
                        num2_num = Convert.ToInt32(num2_in_MM, 2);
                        num = num2_num;
                        listBoxMemory.Items[num2] = num2.ToString("X4") + ":" + String.Format("{0:X2}", Convert.ToInt32(MM[num2], 2) + 1);
                        MM[num2] = DecimalToBinary(Convert.ToInt32(MM[num2], 2) + 1);
                        textBoxes[num2].Text = string.Format("{0:X4}", Convert.ToInt32(MM[num2], 2));
                        int adr_dec1 = Convert.ToInt32(MM[7], 2);
                        MM[adr_dec1] = DecimalToBinary(num);
                        listBoxMemory.Items[adr_dec1] = adr_dec1.ToString("X4") + ":" + String.Format("{0:X2}", num);
                        textBox_BUS.Text = String.Format("{0:X4}", num);
                    }
                }
                textBoxMemUnit.Text = string.Format("{0:X2}", num);           //显示主存单元            
            }
            /*************** LDI ***************/
            if (strArray[0] == "1010")
            {
                string temp1 = listBoxMachineInst.Items[i].ToString();
                string[] strArray1 = { temp.Substring(0, 4), temp.Substring(4, 4), temp.Substring(8, 8) };
                int RD_index = Convert.ToInt32(strArray1[1], 2);
                MM[RD_index] = strArray1[2];
                textBoxes[RD_index].Text = string.Format("{0:X4}", Convert.ToInt32(strArray1[2], 2)).ToUpper();
                num = Convert.ToInt32(strArray1[2], 2);
                textBoxMemUnit.Text = string.Format("{0:X2}", num);
                textBox_BUS.Text = String.Format("{0:X4}", num);
                listBoxMemory.Items[RD_index] = RD_index.ToString("X4") + ":" + String.Format("{0:X2}", num);
            }
            /*************** LD ****************/
            else if (strArray[0] == "1011")    //LD
            {
                int adr = Convert.ToInt32(MM[7], 2);   //把KKKKKKKK转成10进制→adr
                textBoxMemUnit.Text = string.Format("{0:X2}", Convert.ToInt32(MM[adr], 2));
                textBoxes[Convert.ToInt32(strArray[4], 2)].Text = string.Format("{0:X4}", Convert.ToInt32(MM[adr], 2));
                textBox_BUS.Text = String.Format("{0:X4}", Convert.ToInt32(MM[adr], 2));
                MM[Convert.ToInt32(strArray[4], 2)] = DecimalToBinary(Convert.ToInt32(MM[adr], 2));
                listBoxMemory.Items[Convert.ToInt32(strArray[4], 2)] = Convert.ToInt32(strArray[4], 2).ToString("X4") + ":" + String.Format("{0:X2}", Convert.ToInt32(MM[adr], 2));
            }
        }
        /*------------------------求补方法--------------------------------*/
        private String GetBM(String num)
        {
            String num_com = null;
            int[] arr = new int[8];
            for (int i = 0; i < 8; i++)
            {
                if (num[i] == '1') arr[i] = 0;
                if (num[i] == '0') arr[i] = 1;
                num_com += arr[i];
            }
            int jinwei = 0;
            String num_Plus1 = "00000001"; //取反后的八位二进制数加上00000001
            for (int i = 7; i >= 0; i--)
            {
                arr[i] = num_com[i] ^ num_Plus1[i] ^ jinwei;
                jinwei = 0;
                if (arr[i] == 0)
                {
                    if (num_com[i] == '1' && num_Plus1[i] == '0' || num_com[i] == '0' && num_Plus1[i] == '1')
                    {
                        jinwei = 1;
                    }
                    else if (num_com[i] == '1' && num_Plus1[i] == '1')
                    {
                        jinwei = 1;
                    }
                    else jinwei = 0;
                }
                else if (arr[i] == 1)
                {
                    if (num_com[i] == '1' && num_Plus1[i] == '1')
                        jinwei = 1;
                }
                else jinwei = 0;
            }
            num_com = null;
            for (int i = 0; i < 8; i++)
                num_com += arr[i];
            return num_com;
        }
        /******************复位方法****************/
        private void ResetData()
        {
            //寄存器组复位 遍历
            foreach (Control i in groupBoxGenericRegister.Controls)
            {
                if (i is TextBox)
                {
                    if (i == textBox_PC) i.Text = "0020";
                    else if (i == textBox_SR) i.Text = "0000";
                    else i.Text = "0000";
                }
            }
            //其他寄存器组复位 遍历
            foreach (Control i in groupBoxOtherRegister.Controls)
            {
                if (i is TextBox)
                {
                    if (i == textBox_PC) i.Text = "0020";
                    else if (i == textBox_IR) i.Text = "0000000000000000";
                    else if (i == textBox_PSW) i.Text = "     0    0    0    0 ";
                    else i.Text = "0000";
                }
            }
            for (int count = 0; count < 9999; count++)         //将“内存”全格式化为0F
            {
                MM[count] = "00000000";
            }
            listBoxInstCycle.SelectedIndex = 0;
            listBoxAssemInst.SelectedIndex = 0;
            listBoxMachineInst.SelectedIndex = 0;
            textBoxMemUnit.Text = null;
            listBoxMicroInst.Items.Clear();
            for (int count = 0; count < 256; count++)    //将“内存”全格式化为00
            {
                MM[count] = "00000000";
                listBoxMemory.Items.Add(count.ToString("X4") + ":" + "00");
            }
            times = 0;
            circle = 0;
            PC = 32;
        }
        /*************十进制转二进制并补零至8位****************/
        public string DecimalToBinary(int decimalNum)
        {
            string binaryNum = Convert.ToString(decimalNum, 2);
            int n = binaryNum.Length;
            if (binaryNum.Length < 8)
            {
                for (int i = 0; i < 8 - n; i++)
                {
                    binaryNum = '0' + binaryNum;
                }
            }
            return binaryNum;
        }
        //打开文件
        private void lzbtn_open_Click(object sender, EventArgs e)
        {
            FileStream fs2 = new FileStream("运行过程.txt", FileMode.Append, FileAccess.Write);
            StreamWriter sw1 = new StreamWriter(fs2);
            sw1.WriteLine("导入汇编指令文件");
            sw1.Close();
            fs2.Close();
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Multiselect = false;                     //该值确定是否可以选择多个文件
            dialog.Title = "请选择.data文件";
            dialog.Filter = "data文件(*.data)|*.data";
            dialog.InitialDirectory = System.Windows.Forms.Application.StartupPath;
            if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                string file = dialog.FileName;
                StreamReader sr = new StreamReader(file, Encoding.Default);
                String line;
                while ((line = sr.ReadLine()) != null)       //按行读取 line为每行的数据
                {
                    listBoxAssemInst.Items.Add(line.ToUpper());
                }
            }
            if (listBoxAssemInst.Items.Count != 0)
            {
                for (int i = 0; i < listBoxAssemInst.Items.Count; i++)
                {
                    string temp = listBoxAssemInst.Items[i].ToString();
                    string FinMacCode = null;
                    string[] MachineCode = new string[5];
                    string[] strArray = new string[3];
                    strArray = temp.Split(new char[] { ' ', ',', '，' }); //将汇编指令分割开，存进strArray数组
                    string[] s2 = { "0000", "0001", "0010", "0011", "0100", "0101", "0110", "0111", "1000", "1001", "1010", "1011", "1100", "1101", "1110", "1111" };
                    if (temp != null && strArray[0].ToUpper() != "NOP")    //根据strArray数组的元素来判断
                    {                                                     //来翻译成机器码
                        switch (strArray[0].ToUpper())
                        {
                            case "ADD":
                                MachineCode[0] = s2[1];
                                break;
                            case "SUB":
                                MachineCode[0] = s2[2];
                                break;
                            case "MUL":
                                MachineCode[0] = s2[3];
                                break;
                            case "INC":
                                MachineCode[0] = s2[4];
                                break;
                            case "DEC":
                                MachineCode[0] = s2[5];
                                break;
                            case "NEG":
                                MachineCode[0] = s2[6];
                                break;
                            case "JMP":
                                MachineCode[0] = s2[7];
                                break;
                            case "JC":
                                MachineCode[0] = s2[8];
                                break;
                            case "MOV":
                                MachineCode[0] = s2[9];
                                break;
                            case "LDI":
                                MachineCode[0] = s2[10];
                                break;
                            case "LD":
                                MachineCode[0] = s2[11];
                                break;
                            case "ST":
                                MachineCode[0] = s2[12];
                                break;
                        }
                        if (strArray[1].IndexOf('+') != -1)
                        {
                            if (strArray[1].IndexOf('@') != -1)
                            {
                                MachineCode[1] = " 011";
                            }
                            else
                                MachineCode[1] = " 010";
                        }
                        if ((strArray[1].IndexOf('(') != -1 || strArray[1].IndexOf('（') != -1) && strArray[1].IndexOf('+') == -1)
                            MachineCode[1] = " 001";
                        if (strArray[1].IndexOf('X') != -1)
                            MachineCode[1] = " 100";
                        if (strArray[1].IndexOf('(') == -1 && strArray[1].IndexOf('（') == -1)
                            MachineCode[1] = " 000";
                        if (strArray[1].IndexOf("R0") != -1)     //翻译操作码
                        {
                            MachineCode[2] = "000";
                        }
                        else if (strArray[1].IndexOf("R1") != -1)
                        {
                            MachineCode[2] = "001";
                        }
                        else if (strArray[1].IndexOf("R2") != -1)
                        {
                            MachineCode[2] = "010";
                        }
                        else if (strArray[1].IndexOf("R3") != -1)
                        {
                            MachineCode[2] = "011";
                        }
                        else if (strArray[1].IndexOf("R4") != -1)
                        {
                            MachineCode[2] = "100";
                        }
                        else if (strArray[1].IndexOf("R5") != -1)
                        {
                            MachineCode[2] = "101";
                        }
                        else if (strArray[1].IndexOf("R6") != -1)
                        {
                            MachineCode[2] = "110";
                        }
                        else if (strArray[1].IndexOf("R7") != -1)
                        {
                            MachineCode[2] = "111";
                        }

                        if (strArray.Length == 3)
                        {              //strArray==3 说明该条指令为双操作
                            if (strArray[2].IndexOf("R0") != -1) //翻译源操作数
                            {
                                MachineCode[3] = "000";
                            }
                            else if (strArray[2].IndexOf("R1") != -1)
                            {
                                MachineCode[3] = "001";
                            }
                            else if (strArray[2].IndexOf("R2") != -1)
                            {
                                MachineCode[3] = "010";
                            }
                            else if (strArray[2].IndexOf("R3") != -1)
                            {
                                MachineCode[3] = "011";
                            }
                            else if (strArray[2].IndexOf("R4") != -1)
                            {
                                MachineCode[3] = "100";
                            }
                            else if (strArray[2].IndexOf("R5") != -1)
                            {
                                MachineCode[3] = "101";
                            }
                            else if (strArray[2].IndexOf("R6") != -1)
                            {
                                MachineCode[3] = "110";
                            }
                            else if (strArray[2].IndexOf("R7") != -1)
                            {
                                MachineCode[3] = "111";
                            }
                        }
                        if (strArray.Length == 3)     //strArray==3 说明该条指令为双操作
                        {                             //翻译源操作数的寻址方式
                            if (strArray[2].IndexOf('+') != -1)
                            {
                                if (strArray[2].IndexOf('@') != -1)
                                {
                                    MachineCode[4] = " 011";
                                }
                                else
                                    MachineCode[4] = " 010";
                            }
                            if ((strArray[2].IndexOf('(') != -1 || strArray[2].IndexOf('（') != -1) && strArray[2].IndexOf('+') == -1)
                                MachineCode[4] = " 001";
                            if (strArray[2].IndexOf('X') != -1)
                                MachineCode[4] = " 100";
                            if (strArray[2].IndexOf('(') == -1 && strArray[2].IndexOf('（') == -1)
                                MachineCode[4] = " 000";
                        }
                        if (strArray[0].ToUpper() == "INC" || strArray[0].ToUpper() == "DEC"
                            || strArray[0].ToUpper() == "NEG" || strArray[0].ToUpper() == "JMP"
                            || strArray[0].ToUpper() == "LD" || strArray[0].ToUpper() == "LDI")
                        {
                            MachineCode[4] = " 000";
                            MachineCode[3] = "000";
                        }
                        if (strArray[0].ToUpper() == "ST")
                        {
                            MachineCode[1] = " 000";
                            MachineCode[2] = "000";
                        }
                        FinMacCode = MachineCode[0]/*操作码*/ + MachineCode[4]/*源操作数寻址方式*/ +
                            MachineCode[3]/*源操作数*/ + MachineCode[1]/*目的操作数寻址方式*/ + MachineCode[2]/*目的操作数*/;
                        if (strArray[0].ToUpper() == "LDI")    //LDI和LD的机器码显示为特殊格式
                        {
                            String LDI_NUM = Convert.ToString(Convert.ToInt32(strArray[2], 16), 2);
                            int n = LDI_NUM.Length;
                            int a = 0;
                            if (LDI_NUM.Length < 8)
                            {
                                for (; a < 8 - n; a++)
                                {
                                    LDI_NUM = '0' + LDI_NUM;
                                }
                            }
                            String[] ApartOfMacCode = MachineCode[2].Split(new char[] { ' ' });
                            FinMacCode = MachineCode[0] + " 0" + MachineCode[2] + ' ' + LDI_NUM;
                        }
                        if (strArray[0].ToUpper() == "JC")    //LDI和LD的机器码显示为特殊格式
                        {
                            String LDI_NUM = "";
                            if (strArray[2] == "N")
                            {
                                LDI_NUM = " 000010";
                            }
                            if (strArray[2] == "Z")
                            {
                                LDI_NUM = " 000001";
                            }
                            FinMacCode = MachineCode[0]/*操作码*/ + MachineCode[1]/*源操作数寻址方式*/ +
                            MachineCode[2]/*源操作数*/ + LDI_NUM;
                        }
                    }
                    if (strArray[0].ToUpper() == "NOP")      //NOP的机器码
                        FinMacCode = "0000 0000 0000 0000";
                    listBoxMachineInst.Items.Add(FinMacCode);
                    textBox_InstAddr.AppendText(string.Format("{0:X4}", (2 * i + 32)) + "\n");
                    textBox_InstValue.AppendText(FinMacCode.Replace(" ", "") + "\n");
                }
            }
        }
        //单步执行按钮
        int timeso = 0;
        int times = 0;
        int circle = 0;
        public float lz = 0;
        private void lzbtn_danbu_Click(object sender, EventArgs e)
        {
            if (times <= listBoxAssemInst.Items.Count - 1)
            {
                if (times >= 1)
                {
                    string temp = listBoxMachineInst.Items[timeso].ToString();
                    if (temp.Substring(0, 4) == "0111" || (temp.Substring(0, 4) == "1000" && temp.Substring(15, 3) == "010" && textBox_PSW.Text.ToCharArray()[15] == '1') || (temp.Substring(0, 4) == "1000" && temp.Substring(15, 3) == "001" && textBox_PSW.Text.ToCharArray()[20] == '1'))
                    {
                        int a = Convert.ToInt32(((PC - 32) / 2).ToString(), 10);
                        timeso = times;
                        times = a;
                        listBoxAssemInst.SelectedIndex = a;
                        listBoxMachineInst.SelectedIndex = a;
                    }
                    else
                    {
                        listBoxAssemInst.SelectedIndex = times;
                        listBoxMachineInst.SelectedIndex = times;
                    }
                }
                else
                {
                    listBoxAssemInst.SelectedIndex = times;
                    listBoxMachineInst.SelectedIndex = times;
                }
                if (circle == 4) circle = 0;
                listBoxInstCycle.SelectedIndex = circle;
            }
            if (listBoxInstCycle.SelectedIndex == 0)
            {
                PC += 2;        //FT周期 PC自加
                textBox_PC.Text = string.Format("{0:X4}", PC);
                textBox_BUS.Text = string.Format("{0:X4}", PC);
                textBox_MDR.Text = "0000";
                textBox_MAR.Text = "0000";
                string temp = listBoxMachineInst.Items[times].ToString();
                textBox_IR.Text = temp.Replace(" ", "");
            }
            if (listBoxInstCycle.SelectedIndex == 0)
            {
                string temp = listBoxMachineInst.Items[times].ToString();
                listBoxMicroInst.Items.Add(FTzq(temp.Substring(0, 4)));
                FileStream fs = new FileStream("运行过程.txt", FileMode.Append, FileAccess.Write);
                StreamWriter sw = new StreamWriter(fs);
                sw.WriteLine(listBoxAssemInst.Items[times].ToString());
                sw.WriteLine(listBoxMachineInst.Items[times].ToString());
                sw.Close();
                fs.Close();
                WriteDataWJ(0);
            }
            if (listBoxInstCycle.SelectedIndex == 1)
            {
                TextBox[] textBoxes = new TextBox[] { textBox_R0, textBox_R1, textBox_R2, textBox_R3, textBox_R4, textBox_R5, textBox_R6, textBox_R7 };
                string temp = listBoxMachineInst.Items[times].ToString();
                string temp1 = temp.Substring(0, 4);
                string temp2 = temp.Substring(5, 3);
                string temp3 = temp.Substring(8, 3);
                string temp4 = temp.Substring(12, 3);
                string temp5 = temp.Substring(15, 3);
                int num1 = 0;               //源操作数寄存器 索引值，方便操作数组
                int num1_num = 0; //源寄存器显示框 16进制数值的 10进制表示
                int num2 = 0;               //目的操作数寄存器 索引值，方便操作数组
                int num2_num = 0; //目的寄存器显示框 16进制数值的 10进制表示
                if (temp1 != "1010" && temp1 != "0000")
                {
                    num1 = Convert.ToInt32(temp3, 2);               //源操作数寄存器 索引值，方便操作数组
                    num1_num = Convert.ToInt32(textBoxes[num1].Text, 16); //源寄存器显示框 16进制数值的 10进制表示
                    num2 = Convert.ToInt32(temp5, 2);               //目的操作数寄存器 索引值，方便操作数组
                    num2_num = Convert.ToInt32(textBoxes[num2].Text, 16); //目的寄存器显示框 16进制数值的 10进制表示
                }
                if (temp1 == "0000")//nop
                {
                    textBox_SR.Text = "0000";
                    textBox_BUS.Text = "0000";
                    textBox_MDR.Text = "0000";
                    textBox_MAR.Text = "0000";
                }
                else if (temp1 == "0001" || temp1 == "0010" || temp1 == "0011" || temp1 == "1001" || temp1 == "1100" || temp1 == "1000")//add\sub\mul\mov\st\jc
                {
                    if (temp2 == "000")
                    {
                        textBox_SR.Text = String.Format("{0:X4}", num1_num);
                        textBox_BUS.Text = String.Format("{0:X4}", num1_num);
                        textBox_MDR.Text = String.Format("{0:X4}", num1_num);
                        textBox_MAR.Text = String.Format("{0:X4}", num1);
                    }
                    else if (temp2 == "001" || temp2 == "010")  //ST (R)//ST (R)+
                    {
                        string num1_in_MM;
                        int adr_dec = Convert.ToInt32(MM[num1], 2);
                        num1_in_MM = MM[adr_dec];
                        num1_num = Convert.ToInt32(num1_in_MM, 2);
                        textBox_SR.Text = String.Format("{0:X4}", num1_num);
                        textBox_BUS.Text = String.Format("{0:X4}", num1_num);
                        textBox_MDR.Text = String.Format("{0:X4}", num1_num);
                        textBox_MAR.Text = String.Format("{0:X4}", adr_dec);
                    }
                    else if (temp2 == "011")   //ST @(R)+
                    {
                        string num1_in_MM;
                        int adr_dec = Convert.ToInt32(MM[num1], 2);
                        adr_dec = Convert.ToInt32(MM[adr_dec], 2);
                        num1_in_MM = MM[adr_dec];
                        num1_num = Convert.ToInt32(num1_in_MM, 2);
                        textBox_SR.Text = String.Format("{0:X4}", num1_num);
                        textBox_BUS.Text = String.Format("{0:X4}", num1_num);
                        textBox_MDR.Text = String.Format("{0:X4}", num1_num);
                        textBox_MAR.Text = String.Format("{0:X4}", adr_dec);
                    }
                    listBoxMicroInst.Items.Add(STzq(temp2, temp3));
                }
                else if (temp1 == "0100" || temp1 == "0101" || temp1 == "0110" || temp1 == "0111")//inc\dec\neg\jmp
                {
                    if (temp4 == "000")
                    {
                        textBox_SR.Text = String.Format("{0:X4}", num2_num);
                        textBox_BUS.Text = String.Format("{0:X4}", num2_num);
                        textBox_MDR.Text = String.Format("{0:X4}", num2_num);
                        textBox_MAR.Text = String.Format("{0:X4}", num2);
                    }
                    else if (temp4 == "001" || temp4 == "010")  //ST (R)//ST (R)+
                    {
                        string num2_in_MM;
                        int adr_dec = Convert.ToInt32(MM[num2], 2);
                        num2_in_MM = MM[adr_dec];
                        num2_num = Convert.ToInt32(num2_in_MM, 2);
                        textBox_SR.Text = String.Format("{0:X4}", num2_num);
                        textBox_BUS.Text = String.Format("{0:X4}", num2_num);
                        textBox_MDR.Text = String.Format("{0:X4}", num2_num);
                        textBox_MAR.Text = String.Format("{0:X4}", adr_dec);
                    }
                    else if (temp4 == "011")   //ST @(R)+
                    {
                        string num2_in_MM;
                        int adr_dec = Convert.ToInt32(MM[num2], 2);
                        adr_dec = Convert.ToInt32(MM[adr_dec], 2);
                        num2_in_MM = MM[adr_dec];
                        num2_num = Convert.ToInt32(num2_in_MM, 2);
                        textBox_SR.Text = String.Format("{0:X4}", num2_num);
                        textBox_BUS.Text = String.Format("{0:X4}", num2_num);
                        textBox_MDR.Text = String.Format("{0:X4}", num2_num);
                        textBox_MAR.Text = String.Format("{0:X4}", adr_dec);
                    }
                    listBoxMicroInst.Items.Add(STzq(temp4, temp5));
                }
                else if (temp1 == "1010")//ldi
                {
                    string a = temp.Substring(10, 8);
                    textBox_SR.Text = string.Format("{0:X4}", Convert.ToInt32(a, 2));
                    textBox_BUS.Text = string.Format("{0:X4}", Convert.ToInt32(a, 2));
                    textBox_MDR.Text = string.Format("{0:X4}", Convert.ToInt32(a, 2));
                    textBox_MAR.Text = "0000";
                    listBoxMicroInst.Items.Add("Rs->BUS,BUS->SR");
                }
                else if (temp1 == "1011")//ld
                {
                    int adr = Convert.ToInt32(MM[7], 2);   //把KKKKKKKK转成10进制→adr
                    textBox_SR.Text = string.Format("{0:X4}", Convert.ToInt32(MM[adr], 2));
                    textBox_BUS.Text = string.Format("{0:X4}", Convert.ToInt32(MM[adr], 2));
                    textBox_MDR.Text = string.Format("{0:X4}", Convert.ToInt32(MM[adr], 2));
                    textBox_MAR.Text = String.Format("{0:X4}", adr);
                    listBoxMicroInst.Items.Add(STzq("000", "111"));
                }
                WriteDataWJ(1);
            }
            if (listBoxInstCycle.SelectedIndex == 2)
            {
                TextBox[] textBoxes = new TextBox[] { textBox_R0, textBox_R1, textBox_R2, textBox_R3, textBox_R4, textBox_R5, textBox_R6, textBox_R7 };
                string temp = listBoxMachineInst.Items[times].ToString();
                string temp1 = temp.Substring(0, 4);
                string temp2 = temp.Substring(5, 3);
                string temp3 = temp.Substring(8, 3);
                string temp4 = temp.Substring(12, 3);
                string temp5 = temp.Substring(15, 3);
                int num1 = 0;               //源操作数寄存器 索引值，方便操作数组
                int num1_num = 0; //源寄存器显示框 16进制数值的 10进制表示
                int num2 = 0;               //目的操作数寄存器 索引值，方便操作数组
                int num2_num = 0; //目的寄存器显示框 16进制数值的 10进制表示
                if (temp1 != "1010" && temp1 != "0000")
                {
                    num1 = Convert.ToInt32(temp3, 2);               //源操作数寄存器 索引值，方便操作数组
                    num1_num = Convert.ToInt32(textBoxes[num1].Text, 16); //源寄存器显示框 16进制数值的 10进制表示
                    num2 = Convert.ToInt32(temp5, 2);               //目的操作数寄存器 索引值，方便操作数组
                    num2_num = Convert.ToInt32(textBoxes[num2].Text, 16); //目的寄存器显示框 16进制数值的 10进制表示
                }
                if (temp1 == "0000" || temp1 == "1000" || temp1 == "0100" || temp1 == "0101" || temp1 == "0110" || temp1 == "0111")//nop\jc\inc\dec\neg\jmp
                {
                    textBox_DR.Text = "0000";
                    textBox_BUS.Text = "0000";
                    textBox_MDR.Text = "0000";
                    textBox_MAR.Text = "0000";
                }
                else if (temp1 == "0001" || temp1 == "0010" || temp1 == "0011" || temp1 == "1001" || temp1 == "1011")//add\sub\mul\mov\ld
                {
                    if (temp4 == "000")
                    {
                        textBox_DR.Text = String.Format("{0:X4}", num2_num);
                        textBox_BUS.Text = String.Format("{0:X4}", num2_num);
                        textBox_MDR.Text = String.Format("{0:X4}", num2_num);
                        textBox_MAR.Text = String.Format("{0:X4}", num2);
                    }
                    else if (temp4 == "001" || temp4 == "010")  //ST (R)//ST (R)+
                    {
                        string num2_in_MM;
                        int adr_dec = Convert.ToInt32(MM[num2], 2);
                        num2_in_MM = MM[adr_dec];
                        num2_num = Convert.ToInt32(num2_in_MM, 2);
                        textBox_DR.Text = String.Format("{0:X4}", num2_num);
                        textBox_BUS.Text = String.Format("{0:X4}", num2_num);
                        textBox_MDR.Text = String.Format("{0:X4}", num2_num);
                        textBox_MAR.Text = String.Format("{0:X4}", adr_dec);
                    }
                    else if (temp4 == "011")   //ST @(R)+
                    {
                        string num2_in_MM;
                        int adr_dec = Convert.ToInt32(MM[num2], 2);
                        adr_dec = Convert.ToInt32(MM[adr_dec], 2);
                        num2_in_MM = MM[adr_dec];
                        num2_num = Convert.ToInt32(num2_in_MM, 2);
                        textBox_DR.Text = String.Format("{0:X4}", num2_num);
                        textBox_BUS.Text = String.Format("{0:X4}", num2_num);
                        textBox_MDR.Text = String.Format("{0:X4}", num2_num);
                        textBox_MAR.Text = String.Format("{0:X4}", adr_dec);
                    }
                    listBoxMicroInst.Items.Add(DTzq(temp4, temp5));
                }
                else if (temp1 == "1010")//ldi
                {
                    string a = temp.Substring(6, 3);
                    num2 = Convert.ToInt32(a, 2);
                    num2_num = Convert.ToInt32(textBoxes[num2].Text, 16);
                    textBox_DR.Text = string.Format("{0:X4}", num2_num);
                    textBox_BUS.Text = string.Format("{0:X4}", num2_num);
                    textBox_MDR.Text = string.Format("{0:X4}", num2_num);
                    textBox_MAR.Text = String.Format("{0:X4}", num2);
                    listBoxMicroInst.Items.Add("Rd->BUS,BUS->LA");
                }
                else if (temp1 == "1100")//st
                {
                    int adr = Convert.ToInt32(MM[7], 2);   //把KKKKKKKK转成10进制→adr
                    textBox_DR.Text = string.Format("{0:X4}", Convert.ToInt32(MM[adr], 2));
                    textBox_BUS.Text = string.Format("{0:X4}", Convert.ToInt32(MM[adr], 2));
                    textBox_MDR.Text = string.Format("{0:X4}", Convert.ToInt32(MM[adr], 2));
                    textBox_MAR.Text = String.Format("{0:X4}", adr);
                    listBoxMicroInst.Items.Add(DTzq("000", "111"));
                }
                WriteDataWJ(2);
            }
            if (listBoxInstCycle.SelectedIndex == 3)
            {
                textBox_MDR.Text = "0000";
                textBox_MAR.Text = "0000";
                if (times <= listBoxAssemInst.Items.Count - 1)
                {
                    string temp = listBoxMachineInst.Items[times].ToString();
                    string temp1 = temp.Substring(0, 4);
                    string temp2 = temp.Substring(5, 3);
                    string temp3 = temp.Substring(8, 3);
                    string temp4 = temp.Substring(12, 3);
                    string temp5 = temp.Substring(15, 3);
                    listBoxMicroInst.Items.Add(ETzq(temp1, temp5));
                }
            }
            if (circle == 3)
            {
                if (listBoxAssemInst.SelectedIndex <= listBoxAssemInst.Items.Count - 1)
                {
                    operation(times);//运算方法
                    timeso = times;
                    times++;
                    WriteDataWJ(3);
                }
                if (listBoxAssemInst.SelectedIndex == listBoxAssemInst.Items.Count - 1)
                {
                    lzlabel_finish.Text = "已执行完毕！";
                    lzlabel_finish.ForeColor = Color.Transparent;
                    MessageBox.Show("已执行完毕！");
                    lzlabel_finish.ForeColor = Color.Transparent;
                    FileStream fs = new FileStream("运行过程.txt", FileMode.Append, FileAccess.Write);
                    StreamWriter sw = new StreamWriter(fs);
                    sw.WriteLine("汇编指令已执行完毕！");
                    sw.Close();
                    fs.Close();
                }
                else
                {
                    lzlabel_finish.Text = " ";
                }
            }
            circle += 1;
        }
        //开始执行按钮
        private void lzbtn_start_Click(object sender, EventArgs e)
        {
            FileStream fs2 = new FileStream("运行过程.txt", FileMode.Append, FileAccess.Write);
            StreamWriter sw1 = new StreamWriter(fs2);
            sw1.WriteLine("开始执行汇编指令");
            sw1.Close();
            fs2.Close();
            lzbtn_danbu_Click(this, e);
            while (lzlabel_finish.Text != "已执行完毕！")
            {
                lzbtn_danbu_Click(this, e);
            }
        }

        //重置
        private void lzbtn_clear_Click(object sender, EventArgs e)
        {
            FileStream fs2 = new FileStream("运行过程.txt", FileMode.Append, FileAccess.Write);
            StreamWriter sw1 = new StreamWriter(fs2);
            sw1.WriteLine("复位成功");
            sw1.Close();
            fs2.Close();
            ResetData();
            lzlabel_finish.Text = " ";
        }

        public void WriteDataWJ(int a)
        {
            FileStream fs2 = new FileStream("运行过程.txt", FileMode.Append, FileAccess.Write);
            StreamWriter sw1 = new StreamWriter(fs2);
            if (a == 0)
            {
                sw1.WriteLine("[FT]");
                sw1.Write("R0:{0}    R1:{1}    ", textBox_R0.Text, textBox_R1.Text);
                sw1.Write("R2:{0}    R3:{1}    ", textBox_R2.Text, textBox_R3.Text);
                sw1.Write("R4:{0}    R5:{1}    ", textBox_R4.Text, textBox_R5.Text);
                sw1.Write("R6:{0}    R7:{1}    ", textBox_R6.Text, textBox_R7.Text);
                sw1.WriteLine();
                sw1.WriteLine("PC:{0}     BUS:{1}     SR:{2}     DR:{3}", textBox_PC.Text, textBox_BUS.Text, textBox_SR.Text, textBox_DR.Text);
                sw1.WriteLine("\r\n");
            }
            if (a == 1)
            {
                sw1.WriteLine("[ST]");
                sw1.Write("R0:{0}    R1:{1}    ", textBox_R0.Text, textBox_R1.Text);
                sw1.Write("R2:{0}    R3:{1}    ", textBox_R2.Text, textBox_R3.Text);
                sw1.Write("R4:{0}    R5:{1}    ", textBox_R4.Text, textBox_R5.Text);
                sw1.Write("R6:{0}    R7:{1}    ", textBox_R6.Text, textBox_R7.Text);
                sw1.WriteLine();
                sw1.WriteLine("PC:{0}     BUS:{1}     SR:{2}     DR:{3}", textBox_PC.Text, textBox_BUS.Text, textBox_SR.Text, textBox_DR.Text);
                sw1.WriteLine("\r\n");
            }
            else if (a == 2)
            {
                sw1.WriteLine("[DT]");
                sw1.Write("R0:{0}    R1:{1}    ", textBox_R0.Text, textBox_R1.Text);
                sw1.Write("R2:{0}    R3:{1}    ", textBox_R2.Text, textBox_R3.Text);
                sw1.Write("R4:{0}    R5:{1}    ", textBox_R4.Text, textBox_R5.Text);
                sw1.Write("R6:{0}    R7:{1}    ", textBox_R6.Text, textBox_R7.Text);
                sw1.WriteLine();
                sw1.WriteLine("PC:{0}     BUS:{1}     SR:{2}     DR:{3}", textBox_PC.Text, textBox_BUS.Text, textBox_SR.Text, textBox_DR.Text);
                sw1.WriteLine("\r\n");
            }
            else if (a == 3)
            {
                sw1.WriteLine("[ET]");
                sw1.Write("R0:{0}    R1:{1}    ", textBox_R0.Text, textBox_R1.Text);
                sw1.Write("R2:{0}    R3:{1}    ", textBox_R2.Text, textBox_R3.Text);
                sw1.Write("R4:{0}    R5:{1}    ", textBox_R4.Text, textBox_R5.Text);
                sw1.Write("R6:{0}    R7:{1}    ", textBox_R6.Text, textBox_R7.Text);
                sw1.WriteLine();
                sw1.WriteLine("PC:{0}     BUS:{1}     SR:{2}     DR:{3}", textBox_PC.Text, textBox_BUS.Text, textBox_SR.Text, textBox_DR.Text);
                sw1.WriteLine("\r\n");
            }
            sw1.Close();
            fs2.Close();
        }
        public String FTzq(string str1)
        {
            string FT = "PC->BUS,BUS->MAR,READ,CLEAR LA,1->C0,ADD,ALU->LT\r\n" + "LT->BUS,BUS->PC,WAIT\r\n" + "MDR->BUS,BUS->IR\r\n" + "n1->ST\r\n";
            if (str1 == "0000" || str1 == "1001" || str1 == "1011" || str1 == "0111" || str1 == "1000")
                FT = FT.Replace("1->ST", "1->ET");
            if (str1 == "0100" || str1 == "0110" || str1 == "0101")
                FT = FT.Replace("1->ST", "1->DT");
            return FT;
        }
        public String STzq(string str2, string str3)//ST
        {
            string ST = "";
            if (str2 == "000")
            {
                ST = "R0→BUS,BUS→SR,n1→DT\r\n";
                if (str3 == "001")
                    ST = ST.Replace("R0", "R1");
                if (str3 == "010")
                    ST = ST.Replace("R0", "R2");
                if (str3 == "011")
                    ST = ST.Replace("R0", "R3");
                if (str3 == "100")
                    ST = ST.Replace("R0", "R4");
                if (str3 == "101")
                    ST = ST.Replace("R0", "R5");
                if (str3 == "110")
                    ST = ST.Replace("R0", "R6");
                if (str3 == "111")
                    ST = ST.Replace("R0", "R7");
            }
            if (str2 == "001")
            {
                ST = "R0→BUS,BUS→MAR,READ,WAIT,MDR→BUS,BUS→LA,1→DT\r\n";
                if (str3 == "001")
                    ST = ST.Replace("R0", "R1");
                if (str3 == "010")
                    ST = ST.Replace("R0", "R2");
                if (str3 == "011")
                    ST = ST.Replace("R0", "R3");
                if (str3 == "100")
                    ST = ST.Replace("R0", "R4");
                if (str3 == "101")
                    ST = ST.Replace("R0", "R5");
                if (str3 == "110")
                    ST = ST.Replace("R0", "R6");
                if (str3 == "111")
                    ST = ST.Replace("R0", "R7");
            }
            if (str2 == "010")
            {
                ST = "R0→BUS,BUS→MAR,READ,CLEALA,1→C0,ADD,ALU→LT,LT→BUS,BUS→R0,WAIT,MDR→BUS,BUS→SR,1→DT\r\n";
                if (str3 == "001")
                    ST = ST.Replace("R0", "R1");
                if (str3 == "010")
                    ST = ST.Replace("R0", "R2");
                if (str3 == "011")
                    ST = ST.Replace("R0", "R3");
                if (str3 == "100")
                    ST = ST.Replace("R0", "R4");
                if (str3 == "101")
                    ST = ST.Replace("R0", "R5");
                if (str3 == "110")
                    ST = ST.Replace("R0", "R6");
                if (str3 == "111")
                    ST = ST.Replace("R0", "R7");
            }
            if (str2 == "011")
            {
                ST = "R0→BUS,BUS→MAR,READ,CLEARLA,1→C0,ADD,ALU→LT,LT→BUS,BUS→R0,WAIT,MDR→BUS,BUS→TEMP,1→ST,";
                ST += "TEMP→BUS,BUS→MAR,READ,WAIT,MDR→BUS,BUS→DR,1→DT\r\n";
                if (str3 == "001")
                    ST = ST.Replace("R0", "R1");
                if (str3 == "010")
                    ST = ST.Replace("R0", "R2");
                if (str3 == "011")
                    ST = ST.Replace("R0", "R3");
                if (str3 == "100")
                    ST = ST.Replace("R0", "R4");
                if (str3 == "101")
                    ST = ST.Replace("R0", "R5");
                if (str3 == "110")
                    ST = ST.Replace("R0", "R6");
                if (str3 == "111")
                    ST = ST.Replace("R0", "R7");
            }
            if (str2 == "100")
            {
                ST = "PC→BUS,BUS→MAR,READ,CLEARLA,1→C0,ADD,ALU→LT,LT→BUS,BUS→PC,WAIT,MDR→BUS,BUS→LA,1→ST,";
                ST += "R1→BUS,ADD,ALU→LT,LT→BUS,BUS→MAR,READ,WAIT,MDR→BUS,BUS→LA,1→DT\r\n";
                if (str3 == "001")
                    ST = ST.Replace("R0", "R1");
                if (str3 == "010")
                    ST = ST.Replace("R0", "R2");
                if (str3 == "011")
                    ST = ST.Replace("R0", "R3");
                if (str3 == "100")
                    ST = ST.Replace("R0", "R4");
                if (str3 == "101")
                    ST = ST.Replace("R0", "R5");
                if (str3 == "110")
                    ST = ST.Replace("R0", "R6");
                if (str3 == "111")
                    ST = ST.Replace("R0", "R7");
            }
            return ST;
        }

        public String DTzq(string str2, string str3)//DT
        {
            string DT = "";
            if (str2 == "000")
            {
                DT = "R0→BUS,BUS→DR,1→ET\r\n";
                if (str3 == "001")
                    DT = DT.Replace("R0", "R1");
                if (str3 == "010")
                    DT = DT.Replace("R0", "R2");
                if (str3 == "011")
                    DT = DT.Replace("R0", "R3");
                if (str3 == "100")
                    DT = DT.Replace("R0", "R4");
                if (str3 == "101")
                    DT = DT.Replace("R0", "R5");
                if (str3 == "110")
                    DT = DT.Replace("R0", "R6");
                if (str3 == "111")
                    DT = DT.Replace("R0", "R7");
            }
            if (str2 == "001")
            {
                DT = "R0→BUS,BUS→MAR,READ,WAIT,MDR→BUS,BUS→LA,1→ET\r\n";
                if (str3 == "001")
                    DT = DT.Replace("R0", "R1");
                if (str3 == "010")
                    DT = DT.Replace("R0", "R2");
                if (str3 == "011")
                    DT = DT.Replace("R0", "R3");
                if (str3 == "100")
                    DT = DT.Replace("R0", "R4");
                if (str3 == "101")
                    DT = DT.Replace("R0", "R5");
                if (str3 == "110")
                    DT = DT.Replace("R0", "R6");
                if (str3 == "111")
                    DT = DT.Replace("R0", "R7");
            }
            if (str2 == "010")
            {
                DT = "R0→BUS,BUS→MAR,READ,CLEALA,1→C0,ADD,ALU→LT,LT→BUS,BUS→R0,WAIT,MDR→BUS,BUS→SR,1→ET\r\n";
                if (str3 == "001")
                    DT = DT.Replace("R0", "R1");
                if (str3 == "010")
                    DT = DT.Replace("R0", "R2");
                if (str3 == "011")
                    DT = DT.Replace("R0", "R3");
                if (str3 == "100")
                    DT = DT.Replace("R0", "R4");
                if (str3 == "101")
                    DT = DT.Replace("R0", "R5");
                if (str3 == "110")
                    DT = DT.Replace("R0", "R6");
                if (str3 == "111")
                    DT = DT.Replace("R0", "R7");
            }
            if (str2 == "011")
            {
                DT = "R0→BUS,BUS→MAR,READ,CLEAR LA,1→C0,ADD,ALU→LT,LT→BUS,BUS→R0,WAIT,MDR→BUS,BUS→TEMP,1→DT,";
                DT += "TEMP→BUS,BUS→MAR,READ,WAIT,MDR→BUS,BUS→DR,1→ET\r\n";
                if (str3 == "001")
                    DT = DT.Replace("R0", "R1");
                if (str3 == "010")
                    DT = DT.Replace("R0", "R2");
                if (str3 == "011")
                    DT = DT.Replace("R0", "R3");
                if (str3 == "100")
                    DT = DT.Replace("R0", "R4");
                if (str3 == "101")
                    DT = DT.Replace("R0", "R5");
                if (str3 == "110")
                    DT = DT.Replace("R0", "R6");
                if (str3 == "111")
                    DT = DT.Replace("R0", "R7");
            }
            if (str2 == "100")
            {
                DT = "PC→BUS,BUS→MAR,READ,CLEAR LA,1→C0,ADD,ALU→LT,LT→BUS,BUS→PC,WAIT,MDR→BUS,BUS→LA,1→DT,";
                DT += "R1→BUS,ADD,ALU→LT,LT→BUS,BUS→MAR,READ,WAIT,MDR→BUS,BUS→LA,1→ET\r\n";
                if (str3 == "001")
                    DT = DT.Replace("R0", "R1");
                if (str3 == "010")
                    DT = DT.Replace("R0", "R2");
                if (str3 == "011")
                    DT = DT.Replace("R0", "R3");
                if (str3 == "100")
                    DT = DT.Replace("R0", "R4");
                if (str3 == "101")
                    DT = DT.Replace("R0", "R5");
                if (str3 == "110")
                    DT = DT.Replace("R0", "R6");
                if (str3 == "111")
                    DT = DT.Replace("R0", "R7");
            }
            return DT;
        }
        public string ETzq(string str1, string str5)
        {
            string ET = "";
            if (str1 == "0001")//add
                ET = "SR→BUS,ADD,ALU→LT,LT→BUS,BUS→MDR,WRITE,WAIT,END\r\n";
            if (str1 == "0010")//sub
                ET = "SR→BUS,SUB,ALU→LT,LT→BUS,BUS→MDR,WRITE,WAIT,END\r\n";
            if (str1 == "0011")//nul
                ET = "SR→BUS,MUL,ALU→LT,LT→BUS,BUS→MDR,WRITE,WAIT,END\r\n";
            if (str1 == "0100")//inc
                ET = "DR→BUS,CLEAR LA,1→C0,ADD,ALU→LT,LT→BUS,BUS→MDR,WRITE,WAIT,END\r\n";
            if (str1 == "0101")//dbc
                ET = "DR→BUS,CLEAR LA,1→C0,SUB,ALU→LT,LT→BUS,BUS→MDR,WRITE,WAIT,END\r\n";
            if (str1 == "0110")//neg
                ET = "DR→BUS,NEG,ALU→LT,LT→BUS,BUS→MDR,WRITE,WAIT,END\r\n";
            if (str1 == "0111")//jmp
            {
                ET = "R0→BUS,BUS→PC,END";
                if (str5 == "001")
                    ET = ET.Replace("R0", "R1");
                if (str5 == "010")
                    ET = ET.Replace("R0", "R2");
                if (str5 == "011")
                    ET = ET.Replace("R0", "R3");
                if (str5 == "100")
                    ET = ET.Replace("R0", "R4");
                if (str5 == "101")
                    ET = ET.Replace("R0", "R5");
                if (str5 == "110")
                    ET = ET.Replace("R0", "R6");
                if (str5 == "111")
                    ET = ET.Replace("R0", "R7");
            }
            if (str1 == "1000")//jc
            {
                ET = "R0→BUS,BUS→PC,END";
                if (str5 == "001")
                    ET = ET.Replace("R0", "R1");
                if (str5 == "010")
                    ET = ET.Replace("R0", "R2");
                if (str5 == "011")
                    ET = ET.Replace("R0", "R3");
                if (str5 == "100")
                    ET = ET.Replace("R0", "R4");
                if (str5 == "101")
                    ET = ET.Replace("R0", "R5");
                if (str5 == "110")
                    ET = ET.Replace("R0", "R6");
                if (str5 == "111")
                    ET = ET.Replace("R0", "R7");
            }
            if (str1 == "1011" || str1 == "1100")//ld
                ET = "SR→BUS,BUS→MDR,WRITE,WAIT,END\r\n";
            if (str1 == "1001" || str1 == "1010")//mov ldi
            {
                ET = "DR->R0,END\r\n";
                if (str5 == "001")
                    ET = ET.Replace("R0", "R1");
                if (str5 == "010")
                    ET = ET.Replace("R0", "R2");
                if (str5 == "011")
                    ET = ET.Replace("R0", "R3");
                if (str5 == "100")
                    ET = ET.Replace("R0", "R4");
                if (str5 == "101")
                    ET = ET.Replace("R0", "R5");
                if (str5 == "110")
                    ET = ET.Replace("R0", "R6");
                if (str5 == "111")
                    ET = ET.Replace("R0", "R7");
            }
            if (str1 == "0000")//nop
                ET = "END\r\n";
            return ET;
        }
        private void button1_Click_1(object sender, EventArgs e)
        {
            // MessageBox.Show(textBox_ShouDong.Text);
            if (textBoxManualExe.Text == "")
            {
                MessageBox.Show("请输入指令！");
            }
            else
            {
                FileStream fs2 = new FileStream("运行过程.txt", FileMode.Append, FileAccess.Write);
                StreamWriter sw1 = new StreamWriter(fs2);
                sw1.WriteLine("手动输入汇编指令");
                sw1.Close();
                fs2.Close();
                string temp = textBoxManualExe.Text.ToUpper();
                listBoxAssemInst.Items.Add(temp);
                string FinMacCode = null;
                string[] MachineCode = new string[5];
                string[] strArray = new string[3];
                strArray = temp.Split(new char[] { ' ', ',', '，' }); //将汇编指令分割开，存进strArray数组
                string[] s2 = { "0000", "0001", "0010", "0011", "0100", "0101", "0110", "0111", "1000", "1001", "1010", "1011", "1100", "1101", "1110", "1111" };

                if (temp != null && strArray[0].ToUpper() != "NOP")    //根据strArray数组的元素来判断
                {                                                     //来翻译成机器码
                    switch (strArray[0].ToUpper())
                    {
                        case "ADD":
                            MachineCode[0] = s2[1];
                            break;
                        case "SUB":
                            MachineCode[0] = s2[2];
                            break;
                        case "MUL":
                            MachineCode[0] = s2[3];
                            break;
                        case "INC":
                            MachineCode[0] = s2[4];
                            break;
                        case "DEC":
                            MachineCode[0] = s2[5];
                            break;
                        case "NEG":
                            MachineCode[0] = s2[6];
                            break;
                        case "JMP":
                            MachineCode[0] = s2[7];
                            break;
                        case "JC":
                            MachineCode[0] = s2[8];
                            break;
                        case "MOV":
                            MachineCode[0] = s2[9];
                            break;
                        case "LDI":
                            MachineCode[0] = s2[10];
                            break;
                        case "LD":
                            MachineCode[0] = s2[11];
                            break;
                        case "ST":
                            MachineCode[0] = s2[12];
                            break;
                    }

                    if (strArray[1].IndexOf('+') != -1)
                    {
                        if (strArray[1].IndexOf('@') != -1)
                        {
                            MachineCode[1] = " 011";
                        }
                        else
                            MachineCode[1] = " 010";
                    }
                    if ((strArray[1].IndexOf('(') != -1 || strArray[1].IndexOf('（') != -1) && strArray[1].IndexOf('+') == -1)
                        MachineCode[1] = " 001";
                    if (strArray[1].IndexOf('X') != -1)
                        MachineCode[1] = " 100";
                    if (strArray[1].IndexOf('(') == -1 && strArray[1].IndexOf('（') == -1)
                        MachineCode[1] = " 000";

                    if (strArray[1].IndexOf("R0") != -1)     //翻译操作码
                    {
                        MachineCode[2] = "000";
                    }
                    else if (strArray[1].IndexOf("R1") != -1)
                    {
                        MachineCode[2] = "001";
                    }
                    else if (strArray[1].IndexOf("R2") != -1)
                    {
                        MachineCode[2] = "010";
                    }
                    else if (strArray[1].IndexOf("R3") != -1)
                    {
                        MachineCode[2] = "011";
                    }
                    else if (strArray[1].IndexOf("R4") != -1)
                    {
                        MachineCode[2] = "100";
                    }
                    else if (strArray[1].IndexOf("R5") != -1)
                    {
                        MachineCode[2] = "101";
                    }
                    else if (strArray[1].IndexOf("R6") != -1)
                    {
                        MachineCode[2] = "110";
                    }
                    else if (strArray[1].IndexOf("R7") != -1)
                    {
                        MachineCode[2] = "111";
                    }

                    if (strArray.Length == 3)
                    {              //strArray==3 说明该条指令为双操作
                        if (strArray[2].IndexOf("R0") != -1) //翻译源操作数
                        {
                            MachineCode[3] = "000";
                        }
                        else if (strArray[2].IndexOf("R1") != -1)
                        {
                            MachineCode[3] = "001";
                        }
                        else if (strArray[2].IndexOf("R2") != -1)
                        {
                            MachineCode[3] = "010";
                        }
                        else if (strArray[2].IndexOf("R3") != -1)
                        {
                            MachineCode[3] = "011";
                        }
                        else if (strArray[2].IndexOf("R4") != -1)
                        {
                            MachineCode[3] = "100";
                        }
                        else if (strArray[2].IndexOf("R5") != -1)
                        {
                            MachineCode[3] = "101";
                        }
                        else if (strArray[2].IndexOf("R6") != -1)
                        {
                            MachineCode[3] = "110";
                        }
                        else if (strArray[2].IndexOf("R7") != -1)
                        {
                            MachineCode[3] = "111";
                        }
                    }

                    if (strArray.Length == 3)     //strArray==3 说明该条指令为双操作
                    {                             //翻译源操作数的寻址方式
                        if (strArray[2].IndexOf('+') != -1)
                        {
                            if (strArray[2].IndexOf('@') != -1)
                            {
                                MachineCode[4] = " 011";
                            }
                            else
                                MachineCode[4] = " 010";
                        }
                        if ((strArray[2].IndexOf('(') != -1 || strArray[2].IndexOf('（') != -1) && strArray[2].IndexOf('+') == -1)
                            MachineCode[4] = " 001";
                        if (strArray[2].IndexOf('X') != -1)
                            MachineCode[4] = " 100";
                        if (strArray[2].IndexOf('(') == -1 && strArray[2].IndexOf('（') == -1)
                            MachineCode[4] = " 000";
                    }


                    if (strArray[0].ToUpper() == "INC" || strArray[0].ToUpper() == "DEC"
                        || strArray[0].ToUpper() == "NEG" || strArray[0].ToUpper() == "JMP"
                        || strArray[0].ToUpper() == "LD" || strArray[0].ToUpper() == "LDI")
                    {
                        MachineCode[4] = " 000";
                        MachineCode[3] = "000";
                    }

                    if (strArray[0].ToUpper() == "ST")
                    {
                        MachineCode[1] = " 000";
                        MachineCode[2] = "000";
                    }

                    FinMacCode = MachineCode[0]/*操作码*/ + MachineCode[4]/*源操作数寻址方式*/ +
                        MachineCode[3]/*源操作数*/ + MachineCode[1]/*目的操作数寻址方式*/ + MachineCode[2]/*目的操作数*/;

                    if (strArray[0].ToUpper() == "LDI")    //LDI和LD的机器码显示为特殊格式
                    {
                        String LDI_NUM = Convert.ToString(Convert.ToInt32(strArray[2], 16), 2);
                        int n = LDI_NUM.Length;
                        int a = 0;
                        if (LDI_NUM.Length < 8)
                        {
                            for (; a < 8 - n; a++)
                            {
                                LDI_NUM = '0' + LDI_NUM;
                            }
                        }
                        String[] ApartOfMacCode = MachineCode[2].Split(new char[] { ' ' });
                        //                            FinMacCode = MachineCode[0] + " 0" + ApartOfMacCode[1] + ' ' + LDI_NUM;
                        FinMacCode = MachineCode[0] + " 0" + MachineCode[2] + ' ' + LDI_NUM;
                    }
                    if (strArray[0].ToUpper() == "JC")    //LDI和LD的机器码显示为特殊格式
                    {
                        String LDI_NUM = "";
                        if (strArray[2] == "N")
                        {
                            LDI_NUM = " 000010";
                        }
                        if (strArray[2] == "Z")
                        {
                            LDI_NUM = " 000001";
                        }
                        FinMacCode = MachineCode[0]/*操作码*/ + MachineCode[1]/*源操作数寻址方式*/ +
                        MachineCode[2]/*源操作数*/ + LDI_NUM;
                    }


                }
                if (strArray[0].ToUpper() == "NOP")      //NOP的机器码
                    FinMacCode = "0000 0000 0000 0000";

                listBoxMachineInst.Items.Add(FinMacCode);
                textBox_InstAddr.AppendText(string.Format("{0:X4}", (2 * listBoxAssemInst.Items.Count + 32)) + "\n");
                textBox_InstValue.AppendText(FinMacCode.Replace(" ", "") + "\n");
                textBoxManualExe.Clear();
            }
        }
        private void textBox_ShouDong_TextChanged(object sender, EventArgs e)
        {

        }

    }
}
