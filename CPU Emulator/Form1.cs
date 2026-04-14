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
        // 在Form1类中添加私有字段
        private bool isFirstStep = true;
        String[] MM = new string[65536];   //主存
        int PC = 32;                    //16进制的1000，PC从1000开始
        int X;                            //变址寻址的位移量  /*HSVNZC*/
        string[] s1 = { "NOP", "ADD", "SUB", "MUL", "INC", "DEC", "NEG", "JMP", "JC", "MOV", "LDI", "LD", "ST" };
        string[] s2 = { "0000", "0001", "0010", "0011", "0100", "0101", "0110", "0111", "1000", "1010", "1110", "1001", "1111" };
        string[] s3 = { "R0", "R1", "R2", "R3", "R4", "R5", "R6", "R7" };
        string[] s4 = { "000", "001", "010", "011", "100", "101", "110", "111" };

        // 在类中添加定时器变量
        private System.Windows.Forms.Timer autoTimer;
        private bool isAutoExecuting = false;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // 初始化全部65536个存储单元
            for (int count = 0; count < 65536; count++)
            {
                MM[count] = "00000000";
                // 只在前256项添加到列表框（避免性能问题）
                if (count < 256)
                {
                    listBoxMemory.Items.Add(count.ToString("X4") + ":" + "00000000");
                }

            }

            // 初始化指令存储器显示
            listBoxInstMemory.Items.Clear();

            // 初始化微指令文本框
            textBoxMicroInst.Multiline = true;
            textBoxMicroInst.ScrollBars = ScrollBars.Vertical;
            textBoxMicroInst.WordWrap = true;
            textBoxMicroInst.ReadOnly = true;

            textBox_PC.Text = string.Format("{0:X4}", PC);
            // 初始化定时器
            autoTimer = new System.Windows.Forms.Timer();
            autoTimer.Interval = 300; // 300毫秒 = 0.3秒
            autoTimer.Tick += new EventHandler(AutoTimer_Tick);

            // 初始化流水线面板
            panelPipeline.Paint += (s, args) => DrawPipeline();
            // 初始化流水线状态
            pipelineGrid.Clear();
            for (int i = 0; i < 4; i++) // 4个功能段
            {
                pipelineGrid.Add(new List<int>());
            }
            currentCycle = 0;
            DrawPipeline(); // 绘制初始状态
                            // 在Form1_Load中初始化isFirstStep
            isFirstStep = true; // 添加到Form1_Load方法末尾
        }
        // 定时器的Tick事件处理
        private void AutoTimer_Tick(object sender, EventArgs e)
        {
            // 如果还没有执行完毕
            if (lzlabel_finish.Text != "已执行完毕！")
            {
                btnOneStep_Click(this, EventArgs.Empty);
            }
            else
            {
                autoTimer.Stop();
                isAutoExecuting = false;
                //MessageBox.Show("已执行完毕！");
            }
        }

        /******************通用复位函数****************/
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
            for (int count = 0; count < 65536; count++)//将“内存”全格式化为0F
            {
                MM[count] = "00000000";
            }
            listBoxInstCycle.SelectedIndex = 0;
            listBoxAssemInst.SelectedIndex = 0;
            listBoxMachineInst.SelectedIndex = 0;
            listBoxInstMemory.SelectedIndex = 0;
            textBoxMemUnit.Text = null;

            textBoxMicroInst.Clear();

            // 清空并重新添加前256项到列表框
            listBoxMemory.Items.Clear();
            for (int count = 0; count < 256; count++)
            {
                listBoxMemory.Items.Add(count.ToString("X4") + ":" + "00000000");
            }
            times = 0;
            circle = 0;
            PC = 32;

            // 初始化流水线状态
            pipelineGrid.Clear();
            for (int i = 0; i < 4; i++) // 4个功能段
            {
                pipelineGrid.Add(new List<int>());
            }
            currentCycle = 0;
            DrawPipeline(); // 绘制初始状态
        }

        /*---------------- 汇编指令和机器指令同步选中状态------------------*/
        private void listBoxAssemInst_SelectedIndexChanged(object sender, EventArgs e)
        {
            listBoxMachineInst.SelectedIndex = listBoxAssemInst.SelectedIndex;
        }
        private void listBoxMachineInst_SelectedIndexChanged(object sender, EventArgs e)
        {
            listBoxAssemInst.SelectedIndex = listBoxMachineInst.SelectedIndex;
        }
        private void listBoxInstMemory_SelectedIndexChanged(object sender, EventArgs e)
        {
            listBoxInstMemory.SelectedIndex = listBoxMachineInst.SelectedIndex;
        }


        /*************打开汇编指令文件****************/
        //打开文件
        private void btnOpenFile_Click(object sender, EventArgs e)
        {
            FileStream fs2 = new FileStream("运行过程.txt", FileMode.Append, FileAccess.Write);
            StreamWriter sw1 = new StreamWriter(fs2);
            sw1.WriteLine("导入汇编指令文件");
            sw1.Close();
            fs2.Close();
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Multiselect = false;                     //该值确定是否可以选择多个文件
            dialog.Title = "选择.data文件";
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

                    string machineCode = AssemToMachineCode(temp);


                    listBoxMachineInst.Items.Add(machineCode);
                    // 替换原来的textBox_InstAddr和textBox_InstValue的添加代码
                    string instAddr = string.Format("{0:X4}", (2 * i + 32));
                    string instValue = machineCode.Replace(" ", "");
                    listBoxInstMemory.Items.Add(instAddr + ":" + instValue);
                }
            }
        }

        //手动输入指令
        private void btnManualExe_Click(object sender, EventArgs e)
        {
            // MessageBox.Show(textBox_ShouDong.Text);
            if (textBoxManualExe.Text == "")
            {
                MessageBox.Show("输入指令！");
            }
            else
            {
                FileStream fs2 = new FileStream("运行过程.txt", FileMode.Append, FileAccess.Write);
                StreamWriter sw1 = new StreamWriter(fs2);
                sw1.WriteLine("手动输入汇编指令");
                sw1.Close();
                fs2.Close();

                string assemblyInstruction = textBoxManualExe.Text;
                listBoxAssemInst.Items.Add(assemblyInstruction);

                string machineCode = AssemToMachineCode(assemblyInstruction);

                listBoxMachineInst.Items.Add(machineCode);

                // 替换原来的textBox_InstAddr和textBox_InstValue的添加代码
                string instAddr = string.Format("{0:X4}", (2 * listBoxAssemInst.Items.Count + 32));
                string instValue = machineCode.Replace(" ", "");
                listBoxInstMemory.Items.Add(instAddr + ":" + instValue);

                textBoxManualExe.Clear();

            }
        }

        /*************单步执行汇编代码****************/
        //单步执行按钮
        int timeso = 0;
        int times = 0;
        int circle = 0;
        public float lz = 0;
        private void btnOneStep_Click(object sender, EventArgs e)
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
                        listBoxInstMemory.SelectedIndex = a;
                    }
                    else
                    {
                        listBoxAssemInst.SelectedIndex = times;
                        listBoxMachineInst.SelectedIndex = times;
                        listBoxInstMemory.SelectedIndex = times;
                    }
                }
                else
                {
                    listBoxAssemInst.SelectedIndex = times;
                    listBoxMachineInst.SelectedIndex = times;
                    listBoxInstMemory.SelectedIndex = times;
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
                //新增输出修改
                // 添加地址前缀的指令输出
                FileStream fs = new FileStream("运行过程.txt", FileMode.Append, FileAccess.Write);
                StreamWriter sw = new StreamWriter(fs);
                sw.WriteLine((PC - 2).ToString("X4") + " " + listBoxAssemInst.Items[times].ToString());
                sw.Close();
                fs.Close();
                SaveData(0);  // 注意：实际不会输出内容（只处理a=3）
            }
            if (listBoxInstCycle.SelectedIndex == 0)
            {
                string temp = listBoxMachineInst.Items[times].ToString();
                // 修改：使用文本框替换列表框
                textBoxMicroInst.AppendText(FT_MicroInst(temp.Substring(0, 4)) + Environment.NewLine);
                FileStream fs = new FileStream("运行过程.txt", FileMode.Append, FileAccess.Write);
                StreamWriter sw = new StreamWriter(fs);
                sw.WriteLine(listBoxAssemInst.Items[times].ToString());
                sw.WriteLine(listBoxMachineInst.Items[times].ToString());
                sw.Close();
                fs.Close();
                SaveData(0);
            }
            if (listBoxInstCycle.SelectedIndex == 1)
            {
                TextBox[] textBoxes = new TextBox[] { textBox_R0, textBox_R1, textBox_R2, textBox_R3, textBox_R4, textBox_R5, textBox_R6, textBox_R7 };
                string temp = listBoxMachineInst.Items[times].ToString();
                /*string temp1 = temp.Substring(0, 4);
                string temp2 = temp.Substring(5, 3);
                string temp3 = temp.Substring(8, 3);
                string temp4 = temp.Substring(12, 3);
                string temp5 = temp.Substring(15, 3);*/

                string temp1 = temp.Substring(0, 4);
                string temp2 = temp.Substring(12, 3);
                string temp3 = temp.Substring(15, 3);
                string temp4 = temp.Substring(5, 3);
                string temp5 = temp.Substring(8, 3);

                int num1 = 0;               //源操作数寄存器 索引值，方便操作数组
                int num1_num = 0; //源寄存器显示框 16进制数值的 10进制表示
                int num2 = 0;               //目的操作数寄存器 索引值，方便操作数组
                int num2_num = 0; //目的寄存器显示框 16进制数值的 10进制表示
                if (temp1 != "1110" && temp1 != "0000")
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
                else if (temp1 == "0001" || temp1 == "0010" || temp1 == "0011" || temp1 == "1010" || temp1 == "1111")//add\sub\mul\mov\st\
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
                    // 修改：使用文本框替换列表框
                    textBoxMicroInst.AppendText(ST_MicroInst(temp2, temp3) + Environment.NewLine);
                }
                else if (temp1 == "1000")//jc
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
                    // 修改：使用文本框替换列表框
                    textBoxMicroInst.AppendText(ST_MicroInst(temp4, temp5) + Environment.NewLine);
                }
                else if (temp1 == "0100" || temp1 == "0101" || temp1 == "0110" )//inc\dec\neg\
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
                    // 修改：使用文本框替换列表框
                    textBoxMicroInst.AppendText(ST_MicroInst(temp4, temp5) + Environment.NewLine);
                }
                else if (temp1 == "0111")//JMP
                {
                    if (temp2 == "000")
                    {
                        textBox_SR.Text = String.Format("{0:X4}", num2_num);
                        textBox_BUS.Text = String.Format("{0:X4}", num2_num);
                        textBox_MDR.Text = String.Format("{0:X4}", num2_num);
                        textBox_MAR.Text = String.Format("{0:X4}", num2);
                    }
                    // 修改：使用文本框替换列表框
                    textBoxMicroInst.AppendText(ST_MicroInst(temp2, temp3) + Environment.NewLine);
                }
                else if (temp1 == "1110")//ldi
                {
                    string a = temp.Substring(5, 8);
                    textBox_SR.Text = string.Format("{0:X4}", Convert.ToInt32(a, 2));
                    textBox_BUS.Text = string.Format("{0:X4}", Convert.ToInt32(a, 2));
                    textBox_MDR.Text = string.Format("{0:X4}", Convert.ToInt32(a, 2));
                    textBox_MAR.Text = "0000";
                    // 修改：使用文本框替换列表框
                    textBoxMicroInst.AppendText("ST:\r\nRs->BUS,BUS->SR\r\n" + Environment.NewLine);
                }
                else if (temp1 == "1001")//ld
                {
                    int adr = Convert.ToInt32(MM[7], 2);   //把KKKKKKKK转成10进制→adr
                    textBox_SR.Text = string.Format("{0:X4}", Convert.ToInt32(MM[adr], 2));
                    textBox_BUS.Text = string.Format("{0:X4}", Convert.ToInt32(MM[adr], 2));
                    textBox_MDR.Text = string.Format("{0:X4}", Convert.ToInt32(MM[adr], 2));
                    textBox_MAR.Text = String.Format("{0:X4}", adr);
                    // 修改：使用文本框替换列表框
                    textBoxMicroInst.AppendText(ST_MicroInst("000", "111") + Environment.NewLine);
                }
                SaveData(1);
            }
            if (listBoxInstCycle.SelectedIndex == 2)
            {
                TextBox[] textBoxes = new TextBox[] { textBox_R0, textBox_R1, textBox_R2, textBox_R3, textBox_R4, textBox_R5, textBox_R6, textBox_R7 };
                string temp = listBoxMachineInst.Items[times].ToString();

                /*string temp1 = temp.Substring(0, 4);
                string temp2 = temp.Substring(5, 3);
                string temp3 = temp.Substring(8, 3);
                string temp4 = temp.Substring(12, 3);
                string temp5 = temp.Substring(15, 3);*/

                string temp1 = temp.Substring(0, 4);
                string temp2 = temp.Substring(12, 3);
                string temp3 = temp.Substring(15, 3);
                string temp4 = temp.Substring(5, 3);
                string temp5 = temp.Substring(8, 3);

                int num1 = 0;               //源操作数寄存器 索引值，方便操作数组
                int num1_num = 0; //源寄存器显示框 16进制数值的 10进制表示
                int num2 = 0;               //目的操作数寄存器 索引值，方便操作数组
                int num2_num = 0; //目的寄存器显示框 16进制数值的 10进制表示
                if (temp1 != "1110" && temp1 != "0000")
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
                else if (temp1 == "0001" || temp1 == "0010" || temp1 == "0011" || temp1 == "1010" || temp1 == "1001")//add\sub\mul\mov\ld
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
                    // 修改：使用文本框替换列表框
                    textBoxMicroInst.AppendText(DT_MicroInst(temp4, temp5) + Environment.NewLine);
                }
                else if (temp1 == "1001")//ld
                {
                   // if (temp2 == "000")
                    //{
                        textBox_DR.Text = String.Format("{0:X4}", num2_num);
                        textBox_BUS.Text = String.Format("{0:X4}", num2_num);
                        textBox_MDR.Text = String.Format("{0:X4}", num2_num);
                        textBox_MAR.Text = String.Format("{0:X4}", num2);
                   // }
                    // 修改：使用文本框替换列表框
                    textBoxMicroInst.AppendText(DT_MicroInst(temp4, temp3) + Environment.NewLine);
                }
                else if (temp1 == "1110")//ldi
                {
                    string a = temp.Substring(6, 3);
                    num2 = Convert.ToInt32(a, 2);
                    num2_num = Convert.ToInt32(textBoxes[num2].Text, 16);
                    textBox_DR.Text = string.Format("{0:X4}", num2_num);
                    textBox_BUS.Text = string.Format("{0:X4}", num2_num);
                    textBox_MDR.Text = string.Format("{0:X4}", num2_num);
                    textBox_MAR.Text = String.Format("{0:X4}", num2);
                    // 修改：使用文本框替换列表框
                    textBoxMicroInst.AppendText("DT:\r\nRd->BUS,BUS->LA\r\n" + Environment.NewLine);
                }
                else if (temp1 == "1111")//st
                {
                    int adr = Convert.ToInt32(MM[7], 2);   //把KKKKKKKK转成10进制→adr
                    textBox_DR.Text = string.Format("{0:X4}", Convert.ToInt32(MM[adr], 2));
                    textBox_BUS.Text = string.Format("{0:X4}", Convert.ToInt32(MM[adr], 2));
                    textBox_MDR.Text = string.Format("{0:X4}", Convert.ToInt32(MM[adr], 2));
                    textBox_MAR.Text = String.Format("{0:X4}", adr);
                    // 修改：使用文本框替换列表框
                    textBoxMicroInst.AppendText(DT_MicroInst("000", "111") + Environment.NewLine);
                }
                SaveData(2);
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
                    if (temp1 == "1110" || temp1 == "0111")//ldi\jmp\
                    {
                        // 修改：使用文本框替换列表框
                        textBoxMicroInst.AppendText(ET_MicroInst(temp1, temp5) + Environment.NewLine);
                    }
                    else
                    {
                        // 修改：使用文本框替换列表框
                        textBoxMicroInst.AppendText(ET_MicroInst(temp1, temp3) + Environment.NewLine);
                    }
                        
                }
            }
            if (circle == 3)
            {
                if (listBoxAssemInst.SelectedIndex <= listBoxAssemInst.Items.Count - 1)
                {
                    Operation(times);//运算方法
                    timeso = times;
                    times++;
                    SaveData(3);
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

            // 扩展流水线网格到当前周期
            for (int i = 0; i < 4; i++)
            {
                while (pipelineGrid[i].Count <= currentCycle)
                {
                    pipelineGrid[i].Add(-1); // -1 表示空闲
                }
            }

            // 如果是第一次执行，确保在T0周期记录
            if (isFirstStep)
            {
                pipelineGrid[circle][currentCycle] = times;
                isFirstStep = false;
            }
            else
            {
                // 记录当前指令在当前功能段
                pipelineGrid[circle][currentCycle] = times;
            }

            // 增加时钟周期计数
            currentCycle++;

            // 使用Invalidate代替直接绘制
            panelPipeline.Invalidate();

            circle += 1;
        }
        //开始执行按钮
        private void btnAutoStart_Click(object sender, EventArgs e)
        {
            FileStream fs2 = new FileStream("运行过程.txt", FileMode.Append, FileAccess.Write);
            StreamWriter sw1 = new StreamWriter(fs2);
            sw1.WriteLine("开始执行汇编指令");
            sw1.Close();
            fs2.Close();

            // 启动定时器
            if (!isAutoExecuting)
            {
                isAutoExecuting = true;
                autoTimer.Start();
            }

        }

        //重置
        private void btnReset_Click(object sender, EventArgs e)
        {
            // 停止定时器
            autoTimer.Stop();
            isAutoExecuting = false;
            FileStream fs2 = new FileStream("运行过程.txt", FileMode.Append, FileAccess.Write);
            StreamWriter sw1 = new StreamWriter(fs2);
            sw1.WriteLine("复位成功");
            sw1.Close();
            fs2.Close();
            ResetData();
            lzlabel_finish.Text = " ";
            DrawPipeline(); // 确保重置后重绘
        }

        //保存文件
        /*public void SaveData(int a)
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
        }*/

        // 修改SaveData方法，只保留ET阶段的寄存器状态输出
        public void SaveData(int a)
        {
            if (a != 3) return;  // 只在ET阶段输出

            FileStream fs2 = new FileStream("运行过程.txt", FileMode.Append, FileAccess.Write);
            StreamWriter sw1 = new StreamWriter(fs2);

            // 输出寄存器状态（4位十六进制格式）
            sw1.Write("R0:{0}  R1:{1}  R2:{2}  R3:{3}  ",
                textBox_R0.Text.PadLeft(4, '0'),
                textBox_R1.Text.PadLeft(4, '0'),
                textBox_R2.Text.PadLeft(4, '0'),
                textBox_R3.Text.PadLeft(4, '0'));

            sw1.Write("R4:{0}  R5:{1}  R6:{2}  R7:{3}",
                textBox_R4.Text.PadLeft(4, '0'),
                textBox_R5.Text.PadLeft(4, '0'),
                textBox_R6.Text.PadLeft(4, '0'),
                textBox_R7.Text.PadLeft(4, '0'));

            sw1.WriteLine();
            sw1.WriteLine();
            sw1.Close();
            fs2.Close();
        }

        //FT
        public String FT_MicroInst(string str1)
        {
            string FT = "FT:\r\nPC->BUS,BUS->MAR,READ,CLEAR LA,1->C0,ADD,ALU->LT\r\n" + "LT->BUS,BUS->PC,WAIT\r\n" + "MDR->BUS,BUS->IR\r\n" + "n1->ST\r\n";
            if (str1 == "0000" || str1 == "1010" || str1 == "1001" || str1 == "0111" || str1 == "1000")
                FT = FT.Replace("1->ST", "1->ET");
            if (str1 == "0100" || str1 == "0110" || str1 == "0101")
                FT = FT.Replace("1->ST", "1->DT");
            return FT;
        }
        public String ST_MicroInst(string str2, string str3)//ST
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
            return "ST:\r\n"+ST;
        }

        public String DT_MicroInst(string str2, string str3)//DT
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
            return "DT:\r\n"+DT;
        }
        public string ET_MicroInst(string str1, string str5)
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
            if (str1 == "1001" || str1 == "1111")//ld
                ET = "SR→BUS,BUS→MDR,WRITE,WAIT,END\r\n";
            if (str1 == "1010" || str1 == "1110")//mov ldi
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
            return "ET:\r\n"+ET;
        }

        
        //通用汇编代码编译机器码函数
        private string AssemToMachineCode(string AssemInst)
        {
            string temp = AssemInst.ToUpper();
            string FinMacCode = null;
            string[] MachineCode = new string[5];
            string[] strArray = new string[3];
            strArray = temp.Split(new char[] { ' ', ',', '，' }); //将汇编指令分割开，存进strArray数组
            string[] s2 = { "0000", "0001", "0010", "0011", "0100", "0101", "0110", "0111", "1000", "1010", "1110", "1001", "1111", "1101", "1110", "1111" };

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
                    || strArray[0].ToUpper() == "NEG"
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
                //FinMacCode = MachineCode[0]/*操作码*/ + MachineCode[4]/*源操作数寻址方式*/ + MachineCode[3]/*源操作数*/ + MachineCode[1]/*目的操作数寻址方式*/ + MachineCode[2]/*目的操作数*/;
                FinMacCode = MachineCode[0]/*操作码*/ + MachineCode[1]/*目的操作数寻址方式*/ + MachineCode[2]/*目的操作数*/ + MachineCode[4]/*源操作数寻址方式*/ + MachineCode[3]/*源操作数*/;
                if (strArray[0].ToUpper() == "LD")
                {
                    FinMacCode = MachineCode[0]/*操作码*/ + MachineCode[4]/*源操作数寻址方式*/ + MachineCode[3]/*源操作数*/ + " 001" + MachineCode[2]/*目的操作数*/;
                }
                if (strArray[0].ToUpper() == "JMP")
                {
                    MachineCode[4] = " 000";
                    MachineCode[3] = "000";
                    FinMacCode = MachineCode[0]/*操作码*/ + MachineCode[4]/*源操作数寻址方式*/ + MachineCode[3]/*源操作数*/ + MachineCode[1]/*目的操作数寻址方式*/ + MachineCode[2]/*目的操作数*/;
                }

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
                    //String[] ApartOfMacCode = MachineCode[2].Split(new char[] { ' ' });
                    //FinMacCode = MachineCode[0] + " 0" + MachineCode[2] + ' ' + LDI_NUM;
                    FinMacCode = MachineCode[0] + ' ' + LDI_NUM + " 0" + MachineCode[2];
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

            // NOP指令处理
            if (strArray[0].ToUpper() == "NOP")
            {
                FinMacCode = "0000 0000 0000 0000";
            }

            return FinMacCode;
        }

        /*------------------------运算方法---------------------------*/
        private void Operation(int i)
        {
            if (i > listBoxAssemInst.Items.Count - 1)
            {
                return;
            }

            X = PC;

            TextBox[] textBoxes = new TextBox[] { textBox_R0, textBox_R1, textBox_R2, textBox_R3, textBox_R4, textBox_R5, textBox_R6, textBox_R7 };

            listBoxAssemInst.SelectedIndex = i;
            listBoxMachineInst.SelectedIndex = i;
            listBoxInstMemory.SelectedIndex = i;
            string temp = listBoxMachineInst.Items[i].ToString();
            temp = temp.Replace(" ", "");
            //string[] strArray = { temp.Substring(0, 4), temp.Substring(4, 3), temp.Substring(7, 3), temp.Substring(10, 3), temp.Substring(13, 3) };
            string[] strArray = { temp.Substring(0, 4), temp.Substring(10, 3), temp.Substring(13, 3), temp.Substring(4, 3), temp.Substring(7, 3) };
            int num = 0;                                                  //表示运算结果，用于显示于“内存单元”
            char[] hsvnzc = textBox_PSW.Text.ToCharArray();
            int v = hsvnzc[5] - 48;
            int c = hsvnzc[10] - 48;
            int n = hsvnzc[15] - 48;
            int z = hsvnzc[20] - 48;

            if (strArray[0] != "1110" && strArray[0] != "1001" && strArray[0] != "0000") //不适用于LDI/LD/NOP
            {
                int num1 = Convert.ToInt32(strArray[2], 2);               //源操作数寄存器 索引值，方便操作数组
                int num1_num = Convert.ToInt32(textBoxes[num1].Text, 16); //源寄存器显示框 16进制数值的 10进制表示
                int num2 = Convert.ToInt32(strArray[4], 2);               //目的操作数寄存器 索引值，方便操作数组
                int num2_num = Convert.ToInt32(textBoxes[num2].Text, 16); //目的寄存器显示框 16进制数值的 10进制表示

                /*------------ ADD -----------------*/
                if (strArray[0] == "0001")
                {
                    // 获取源操作数
                    int srcValue = 0;
                    if (strArray[1] != "100") // 非变址寻址
                    {
                        var src = GetOperand(num1, strArray[1], textBoxes, true);
                        srcValue = src.value;
                    }
                    else // 变址寻址
                    {
                        var srcAddr = Convert.ToInt32(MM[num1], 2) + X;
                        srcValue = Convert.ToInt32(MM[srcAddr], 2);
                        PC += 2;
                        textBox_PC.Text = string.Format("{0:X4}", PC);
                    }

                    // 获取目的操作数
                    int destValue = 0;
                    int destAddress = -1;
                    if (strArray[3] != "100") // 非变址寻址
                    {
                        var dest = GetOperand(num2, strArray[3], textBoxes, false);
                        destValue = dest.value;
                        destAddress = dest.address;
                    }
                    else // 变址寻址
                    {
                        destAddress = Convert.ToInt32(MM[num2], 2) + X;
                        destValue = Convert.ToInt32(MM[destAddress], 2);
                        PC += 2;
                        textBox_PC.Text = string.Format("{0:X4}", PC);
                    }

                    // 执行加法
                    num = destValue + srcValue;

                    // 存储结果
                    if (strArray[3] == "000") // 寄存器直接
                    {
                        MM[num2] = DecToBin(num);
                        // listBoxMemory.Items[num2] = num2.ToString("X4") + ":" + String.Format("{0:X2}", num);
                        // 修改这里：十六进制 -> 二进制
                        listBoxMemory.Items[num2] = num2.ToString("X4") + ":" + Convert.ToString(num & 0xFF, 2).PadLeft(8, '0');
                        textBoxes[num2].Text = string.Format("{0:X4}", num);
                        if (num2 < listBoxMemory.Items.Count)
                        {
                            listBoxMemory.SelectedIndex = num2;
                        }
                    }
                    else // 其他寻址方式
                    {
                        MM[destAddress] = DecToBin(num);
                        //listBoxMemory.Items[destAddress] = destAddress.ToString("X4") + ":" + String.Format("{0:X2}", num);
                        // 修改这里：十六进制 -> 二进制
                        listBoxMemory.Items[destAddress] = destAddress.ToString("X4") + ":" + Convert.ToString(num & 0xFF, 2).PadLeft(8, '0');
                        if (destAddress < 8)
                        {
                            textBoxes[destAddress].Text = string.Format("{0:X4}", num);
                        }
                        if (destAddress < listBoxMemory.Items.Count)
                        {
                            listBoxMemory.SelectedIndex = destAddress;
                        }
                    }
                    textBox_BUS.Text = string.Format("{0:X4}", num);

                    // 更新标志位
                    UpdatePSW(num, ref v, ref c, ref n, ref z);
                }

                /*---------------- SUB ----------------------*/
                else if (strArray[0] == "0010")
                {
                    // 获取源操作数
                    int srcValue = 0;
                    if (strArray[1] != "100")
                    {
                        var src = GetOperand(num1, strArray[1], textBoxes, true);
                        srcValue = src.value;
                    }
                    else
                    {
                        var srcAddr = Convert.ToInt32(MM[num1], 2) + X;
                        srcValue = Convert.ToInt32(MM[srcAddr], 2);
                        PC += 2;
                        textBox_PC.Text = string.Format("{0:X4}", PC);
                    }

                    // 获取目的操作数
                    int destValue = 0;
                    int destAddress = -1;
                    if (strArray[3] != "100")
                    {
                        var dest = GetOperand(num2, strArray[3], textBoxes, false);
                        destValue = dest.value;
                        destAddress = dest.address;
                    }
                    else
                    {
                        destAddress = Convert.ToInt32(MM[num2], 2) + X;
                        destValue = Convert.ToInt32(MM[destAddress], 2);
                        PC += 2;
                        textBox_PC.Text = string.Format("{0:X4}", PC);
                    }

                    // 执行减法
                    num = destValue - srcValue;

                    // 存储结果
                    if (strArray[3] == "000")
                    {
                        MM[num2] = DecToBin(num);
                        //listBoxMemory.Items[num2] = num2.ToString("X4") + ":" + String.Format("{0:X2}", num);
                        // 修改这里：十六进制 -> 二进制
                        listBoxMemory.Items[num2] = num2.ToString("X4") + ":" + Convert.ToString(num & 0xFF, 2).PadLeft(8, '0');
                        textBoxes[num2].Text = string.Format("{0:X4}", num);
                        if (num2 < listBoxMemory.Items.Count)
                        {
                            listBoxMemory.SelectedIndex = num2;
                        }
                    }
                    else
                    {
                        MM[destAddress] = DecToBin(num);
                        //listBoxMemory.Items[destAddress] = destAddress.ToString("X4") + ":" + String.Format("{0:X2}", num);
                        // 修改这里：十六进制 -> 二进制
                        listBoxMemory.Items[destAddress] = destAddress.ToString("X4") + ":" + Convert.ToString(num & 0xFF, 2).PadLeft(8, '0');
                        if (destAddress < 8)
                        {
                            textBoxes[destAddress].Text = string.Format("{0:X4}", num);
                        }
                        if (destAddress < listBoxMemory.Items.Count)
                        {
                            listBoxMemory.SelectedIndex = destAddress;
                        }
                    }
                    textBox_BUS.Text = string.Format("{0:X4}", num);

                    // 更新标志位
                    UpdatePSW(num, ref v, ref c, ref n, ref z);
                }

                /*------------- MUL -------------------*/
                else if (strArray[0] == "0011")
                {
                    // 获取源操作数
                    int srcValue = 0;
                    if (strArray[1] != "100")
                    {
                        var src = GetOperand(num1, strArray[1], textBoxes, true);
                        srcValue = src.value;
                    }
                    else
                    {
                        var srcAddr = Convert.ToInt32(MM[num1], 2) + X;
                        srcValue = Convert.ToInt32(MM[srcAddr], 2);
                        PC += 2;
                        textBox_PC.Text = string.Format("{0:X4}", PC);
                    }

                    // 获取目的操作数
                    int destValue = 0;
                    int destAddress = -1;
                    if (strArray[3] != "100")
                    {
                        var dest = GetOperand(num2, strArray[3], textBoxes, false);
                        destValue = dest.value;
                        destAddress = dest.address;
                    }
                    else
                    {
                        destAddress = Convert.ToInt32(MM[num2], 2) + X;
                        destValue = Convert.ToInt32(MM[destAddress], 2);
                        PC += 2;
                        textBox_PC.Text = string.Format("{0:X4}", PC);
                    }

                    // 执行乘法
                    num = destValue * srcValue;

                    // 存储结果
                    if (strArray[3] == "000")
                    {
                        MM[num2] = DecToBin(num);
                        //listBoxMemory.Items[num2] = num2.ToString("X4") + ":" + String.Format("{0:X2}", num);
                        // 修改这里：十六进制 -> 二进制
                        listBoxMemory.Items[num2] = num2.ToString("X4") + ":" + Convert.ToString(num & 0xFF, 2).PadLeft(8, '0');
                        textBoxes[num2].Text = string.Format("{0:X4}", num);
                        if (num2 < listBoxMemory.Items.Count)
                        {
                            listBoxMemory.SelectedIndex = num2;
                        }
                    }
                    else
                    {
                        MM[destAddress] = DecToBin(num);
                        // listBoxMemory.Items[destAddress] = destAddress.ToString("X4") + ":" + String.Format("{0:X2}", num);
                        // 修改这里：十六进制 -> 二进制
                        listBoxMemory.Items[destAddress] = destAddress.ToString("X4") + ":" + Convert.ToString(num & 0xFF, 2).PadLeft(8, '0');
                        if (destAddress < 8)
                        {
                            textBoxes[destAddress].Text = string.Format("{0:X4}", num);
                        }
                        if (destAddress < listBoxMemory.Items.Count)
                        {
                            listBoxMemory.SelectedIndex = destAddress;
                        }
                    }
                    textBox_BUS.Text = string.Format("{0:X4}", num);

                    // 更新标志位
                    z = num == 0 ? 1 : 0;
                    c = num > 255 ? 1 : 0;
                    if (c == 1) num -= 256;
                    SetPSW(v, c, n, z);
                }

                /*--------------- MOV --------------------*/
                else if (strArray[0] == "1010")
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
                        MM[num1] = DecToBin(Convert.ToInt32(MM[num1], 2) + 1);
                        textBoxes[num1].Text = string.Format("{0:X4}", Convert.ToInt32(textBoxes[num1].Text, 16) + 1);
                        if (num1 < listBoxMemory.Items.Count)
                        {
                            listBoxMemory.SelectedIndex = num1;
                        }
                    }
                    else if (strArray[1] == "011")                    //源操作数 @(R)+
                    {
                        string num1_in_MM;
                        int adr_dec = Convert.ToInt32(MM[num1], 2);
                        adr_dec = Convert.ToInt32(MM[Convert.ToInt32(MM[num1], 2)], 2);
                        num1_in_MM = MM[adr_dec];
                        num1_num = Convert.ToInt32(num1_in_MM, 2);//得到源操作数
                        listBoxMemory.Items[num1] = num1.ToString("X4") + ":" + String.Format("{0:X2}", Convert.ToInt32(MM[num1], 2) + 1);
                        MM[num1] = DecToBin(Convert.ToInt32(MM[num1], 2) + 1);
                        textBoxes[num1].Text = string.Format("{0:X4}", Convert.ToInt32(textBoxes[num1].Text, 16) + 1);
                        if (num1 < listBoxMemory.Items.Count)
                        {
                            listBoxMemory.SelectedIndex = num1;
                        }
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
                        MM[num2] = DecToBin(num1_num);
                        //listBoxMemory.Items[num2] = num2.ToString("X4") + ":" + String.Format("{0:X2}", num1_num);
                        // 修改这里：十六进制 -> 二进制
                        listBoxMemory.Items[num2] = num2.ToString("X4") + ":" + Convert.ToString(num1_num & 0xFF, 2).PadLeft(8, '0');
                        textBoxes[num2].Text = string.Format("{0:X4}", num1_num);
                        num = num1_num;
                        textBox_BUS.Text = String.Format("{0:X4}", num);
                        if (num2 < listBoxMemory.Items.Count)
                        {
                            listBoxMemory.SelectedIndex = num2;
                        }
                    }
                    else if (strArray[3] == "001")                   //目的操作数(R)
                    {
                        int adr_dec = Convert.ToInt32(MM[num2], 2);
                        MM[adr_dec] = Convert.ToString(num1_num, 2);
                        //listBoxMemory.Items[adr_dec] = adr_dec.ToString("X4") + ":" + String.Format("{0:X2}", num1_num);
                        // 修改这里：十六进制 -> 二进制
                        listBoxMemory.Items[adr_dec] = adr_dec.ToString("X4") + ":" + Convert.ToString(num1_num & 0xFF, 2).PadLeft(8, '0');
                        num = num1_num;
                        textBoxMemUnit.Text = String.Format("{0:X2}", num1_num);
                        textBox_BUS.Text = String.Format("{0:X4}", num);
                        if (adr_dec < listBoxMemory.Items.Count)
                        {
                            listBoxMemory.SelectedIndex = adr_dec;
                        }
                    }
                    else if (strArray[3] == "010")                  //目的操作数(R)+
                    {
                        int adr_dec = Convert.ToInt32(MM[num2], 2);
                        // 更新寄存器（自增）
                        int newRegValue = Convert.ToInt32(MM[num2], 2) + 1;
                        MM[num2] = DecToBin(newRegValue);
                        textBoxes[num2].Text = string.Format("{0:X4}", newRegValue);
                        listBoxMemory.Items[num2] = num2.ToString("X4") + ":" + String.Format("{0:X2}", Convert.ToInt32(MM[num2], 2) + 1);
                        if (num2 < 256)
                        {
                            // 修复：寄存器值更新后也要显示为二进制
                            listBoxMemory.Items[num2] = num2.ToString("X4") + ":" + DecToBin(newRegValue);
                        }
                        if (num2 < listBoxMemory.Items.Count)
                        {
                            listBoxMemory.SelectedIndex = num2;
                        }

                        textBoxMemUnit.Text = String.Format("{0:X2}", num1_num);

                        listBoxMemory.Items[adr_dec] = adr_dec.ToString("X4") + ":" + Convert.ToString(num1_num & 0xFF, 2).PadLeft(8, '0');
                        if (adr_dec < 8)
                        {
                            textBoxes[adr_dec].Text = String.Format("{0:X4}", num1_num);
                        }
                        if (adr_dec < listBoxMemory.Items.Count)
                        {
                            listBoxMemory.SelectedIndex = adr_dec;
                        }

                        num = num1_num;
                        textBox_BUS.Text = String.Format("{0:X4}", num);
                    }
                    else if (strArray[3] == "011")                  //目的操作数@(R)+
                    {
                        int adr_dec = Convert.ToInt32(MM[num2], 2);
                        adr_dec = Convert.ToInt32(MM[Convert.ToInt32(MM[num2], 2)], 2);
                        MM[adr_dec] = Convert.ToString(num1_num, 2);
                        num = num1_num;
                        listBoxMemory.Items[num2] = num2.ToString("X4") + ":" + String.Format("{0:X2}", Convert.ToInt32(MM[num2], 2) + 1);
                        MM[num2] = DecToBin(Convert.ToInt32(MM[num2], 2) + 1);
                        if (num2 < listBoxMemory.Items.Count)
                        {
                            listBoxMemory.SelectedIndex = num2;
                        }
                        listBoxMemory.Items[adr_dec] = adr_dec.ToString("X4") + ":" + Convert.ToString(num1_num & 0xFF, 2).PadLeft(8, '0');
                        if (adr_dec < listBoxMemory.Items.Count)
                        {
                            listBoxMemory.SelectedIndex = adr_dec;
                        }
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
                        listBoxMemory.Items[adr_dec] = adr_dec.ToString("X4") + ":" + Convert.ToString(num1_num & 0xFF, 2).PadLeft(8, '0');
                        num = num1_num;
                        PC += 2;
                        textBox_PC.Text = string.Format("{0:X4}", PC);
                        textBoxMemUnit.Text = String.Format("{0:X2}", num1_num);
                        if (adr_dec < 8)
                        {
                            textBoxes[adr_dec].Text = String.Format("{0:X4}", num1_num);
                        }
                        textBox_BUS.Text = String.Format("{0:X4}", num);
                        if (adr_dec < listBoxMemory.Items.Count)
                        {
                            listBoxMemory.SelectedIndex = adr_dec;
                        }
                    }
                }

                /*--------------- JMP --------------------------*/
                else if (strArray[0] == "0111")
                {
                    if (strArray[1] == "000")
                    {
                        PC = Convert.ToInt32(num1_num.ToString(), 10);
                        num = PC;
                        textBox_PC.Text = string.Format("{0:X4}", PC);
                        textBox_BUS.Text = String.Format("{0:X4}", PC);
                    }
                    else if (strArray[1] == "001") //(R)
                    {
                        PC = Convert.ToInt32(MM[Convert.ToInt32(MM[num1], 2)], 2);
                        num = PC;
                        textBox_PC.Text = string.Format("{0:X4}", PC);
                        textBox_BUS.Text = String.Format("{0:X4}", PC);
                    }
                    else if (strArray[1] == "010") //(R)+
                    {
                        PC = Convert.ToInt32(MM[Convert.ToInt32(MM[num1], 2)], 2);
                        textBox_PC.Text = string.Format("{0:X4}", PC);
                        textBox_BUS.Text = String.Format("{0:X4}", PC);
                        listBoxMemory.Items[num1] = num1.ToString("X4") + ":" + String.Format("{0:X2}", Convert.ToInt32(MM[num1], 2) + 1);
                        MM[num1] = DecToBin(Convert.ToInt32(MM[num1], 2) + 1);
                        num = PC;
                        textBoxes[num1].Text = string.Format("{0:X2}", Convert.ToInt32(textBoxes[num1].Text, 16) + 1);
                        if (num1 < listBoxMemory.Items.Count)
                        {
                            listBoxMemory.SelectedIndex = num1;
                        }
                    }
                    else if (strArray[1] == "011") //@(R)+
                    {
                        PC = Convert.ToInt32(MM[Convert.ToInt32(MM[Convert.ToInt32(MM[num1], 2)], 2)], 2);
                        textBox_PC.Text = string.Format("{0:X4}", PC);
                        textBox_BUS.Text = String.Format("{0:X4}", PC);
                        listBoxMemory.Items[num1] = num1.ToString("X4") + ":" + String.Format("{0:X2}", Convert.ToInt32(MM[num1], 2) + 1);
                        MM[num1] = DecToBin(Convert.ToInt32(MM[num1], 2) + 1);
                        num = PC;
                        textBoxes[num1].Text = string.Format("{0:X2}", Convert.ToInt32(textBoxes[num1].Text, 16) + 1);
                        if (num1 < listBoxMemory.Items.Count)
                        {
                            listBoxMemory.SelectedIndex = num1;
                        }
                    }
                    else if (strArray[1] == "100") //X(R)
                    {
                        PC = Convert.ToInt32(MM[Convert.ToInt32(MM[num1], 2) + X], 2);
                        textBox_PC.Text = string.Format("{0:X4}", PC);
                        textBox_BUS.Text = String.Format("{0:X4}", PC);
                        num = PC;
                    }
                }
                /*---------------- JC -------------------*/
                else if (strArray[0] == "1000")
                {
                    if (strArray[2] == "010")     //N
                    {
                        if (n == 1)
                        {
                            PC = Convert.ToInt32(num2_num.ToString(), 10);
                            num = PC;
                            textBox_PC.Text = string.Format("{0:X4}", PC);
                            textBox_BUS.Text = String.Format("{0:X4}", PC);
                        }
                        else
                        {
                            textBox_BUS.Text = "0000";
                        }
                    }
                    else if (strArray[2] == "001") //Z
                    {
                        if (z == 1)
                        {
                            PC = Convert.ToInt32(num2_num.ToString(), 10);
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
                    int destValue = 0;
                    int destAddress = -1;

                    if (strArray[3] != "100")
                    {
                        var dest = GetOperand(num2, strArray[3], textBoxes, false);
                        destValue = dest.value;
                        destAddress = dest.address;
                    }
                    else
                    {
                        destAddress = Convert.ToInt32(MM[num2], 2) + X;
                        destValue = Convert.ToInt32(MM[destAddress], 2);
                        PC += 2;
                        textBox_PC.Text = string.Format("{0:X4}", PC);
                    }

                    num = destValue - 1;

                    // 存储结果
                    if (strArray[3] == "000")
                    {
                        MM[num2] = DecToBin(num);
                        listBoxMemory.Items[num2] = num2.ToString("X4") + ":" + Convert.ToString(num & 0xFF, 2).PadLeft(8, '0');
                        textBoxes[num2].Text = string.Format("{0:X4}", num);
                        if (num2 < listBoxMemory.Items.Count)
                        {
                            listBoxMemory.SelectedIndex = num2;
                        }
                    }
                    else
                    {
                        MM[destAddress] = DecToBin(num);
                        listBoxMemory.Items[destAddress] = destAddress.ToString("X4") + ":" + Convert.ToString(num & 0xFF, 2).PadLeft(8, '0');
                        if (destAddress < 8)
                        {
                            textBoxes[destAddress].Text = string.Format("{0:X4}", num);
                        }
                        if (destAddress < listBoxMemory.Items.Count)
                        {
                            listBoxMemory.SelectedIndex = destAddress;
                        }
                    }
                    textBox_BUS.Text = string.Format("{0:X4}", num);

                    // 更新标志位
                    UpdatePSW(num, ref v, ref c, ref n, ref z);
                }

                /*************** INC ***************/
                if (strArray[0] == "0100")
                {
                    int destValue = 0;
                    int destAddress = -1;

                    if (strArray[3] != "100")
                    {
                        var dest = GetOperand(num2, strArray[3], textBoxes, false);
                        destValue = dest.value;
                        destAddress = dest.address;
                    }
                    else
                    {
                        destAddress = Convert.ToInt32(MM[num2], 2) + X;
                        destValue = Convert.ToInt32(MM[destAddress], 2);
                        PC += 2;
                        textBox_PC.Text = string.Format("{0:X4}", PC);
                    }

                    num = destValue + 1;

                    // 存储结果
                    if (strArray[3] == "000")
                    {
                        MM[num2] = DecToBin(num);
                        listBoxMemory.Items[num2] = num2.ToString("X4") + ":" + Convert.ToString(num & 0xFF, 2).PadLeft(8, '0');
                        textBoxes[num2].Text = string.Format("{0:X4}", num);
                        if (num2 < listBoxMemory.Items.Count)
                        {
                            listBoxMemory.SelectedIndex = num2;
                        }
                    }
                    else
                    {
                        MM[destAddress] = DecToBin(num);
                        listBoxMemory.Items[destAddress] = destAddress.ToString("X4") + ":" + Convert.ToString(num & 0xFF, 2).PadLeft(8, '0');
                        if (destAddress < 8)
                        {
                            textBoxes[destAddress].Text = string.Format("{0:X4}", num);
                        }
                        if (destAddress < listBoxMemory.Items.Count)
                        {
                            listBoxMemory.SelectedIndex = destAddress;
                        }
                    }
                    textBox_BUS.Text = string.Format("{0:X4}", num);

                    // 更新标志位
                    UpdatePSW(num, ref v, ref c, ref n, ref z);
                }

                /***************** ST ******************/
                if (strArray[0] == "1111")
                {
                    if (strArray[1] == "000")
                    {
                        num = num1_num;
                        int adr_dec1 = Convert.ToInt32(MM[7], 2);
                        MM[adr_dec1] = DecToBin(num);
                        listBoxMemory.Items[adr_dec1] = adr_dec1.ToString("X4") + ":" + Convert.ToString(num & 0xFF, 2).PadLeft(8, '0');
                        textBox_BUS.Text = String.Format("{0:X4}", num);
                        if (adr_dec1 < listBoxMemory.Items.Count)
                        {
                            listBoxMemory.SelectedIndex = adr_dec1;
                        }
                    }
                    else if (strArray[1] == "001")  //ST (R)
                    {
                        string num2_in_MM;
                        int adr_dec = Convert.ToInt32(MM[num1], 2);
                        num2_in_MM = MM[adr_dec];
                        num2_num = Convert.ToInt32(num2_in_MM, 2);
                        num = num2_num;
                        int adr_dec1 = Convert.ToInt32(MM[7], 2);
                        MM[adr_dec1] = DecToBin(num);
                        listBoxMemory.Items[adr_dec1] = adr_dec1.ToString("X4") + ":" + Convert.ToString(num & 0xFF, 2).PadLeft(8, '0');
                        textBox_BUS.Text = String.Format("{0:X4}", num);
                        if (adr_dec1 < listBoxMemory.Items.Count)
                        {
                            listBoxMemory.SelectedIndex = adr_dec1;
                        }
                    }
                    else if (strArray[1] == "010")  //ST (R)+
                    {
                        string num2_in_MM;
                        int adr_dec = Convert.ToInt32(MM[num1], 2);
                        num2_in_MM = MM[adr_dec];
                        num2_num = Convert.ToInt32(num2_in_MM, 2);
                        num = num2_num;
                        listBoxMemory.Items[num2] = num2.ToString("X4") + ":" + String.Format("{0:X2}", Convert.ToInt32(MM[num2], 2) + 1);
                        MM[num2] = DecToBin(Convert.ToInt32(MM[num2], 2) + 1);
                        textBoxes[num2].Text = string.Format("{0:X4}", Convert.ToInt32(textBoxes[num2].Text, 16) + 1);
                        if (num2 < listBoxMemory.Items.Count)
                        {
                            listBoxMemory.SelectedIndex = num2;
                        }
                        int adr_dec1 = Convert.ToInt32(MM[7], 2);
                        MM[adr_dec1] = DecToBin(num);
                        listBoxMemory.Items[adr_dec1] = adr_dec1.ToString("X4") + ":" + Convert.ToString(num & 0xFF, 2).PadLeft(8, '0');
                        textBox_BUS.Text = String.Format("{0:X4}", num);
                        if (adr_dec1 < listBoxMemory.Items.Count)
                        {
                            listBoxMemory.SelectedIndex = adr_dec1;
                        }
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
                        MM[num2] = DecToBin(Convert.ToInt32(MM[num2], 2) + 1);
                        textBoxes[num2].Text = string.Format("{0:X4}", Convert.ToInt32(MM[num2], 2));
                        if (num2 < listBoxMemory.Items.Count)
                        {
                            listBoxMemory.SelectedIndex = num2;
                        }
                        int adr_dec1 = Convert.ToInt32(MM[7], 2);
                        MM[adr_dec1] = DecToBin(num);
                        listBoxMemory.Items[adr_dec1] = adr_dec1.ToString("X4") + ":" + Convert.ToString(num & 0xFF, 2).PadLeft(8, '0');
                        textBox_BUS.Text = String.Format("{0:X4}", num);
                        if (adr_dec1 < listBoxMemory.Items.Count)
                        {
                            listBoxMemory.SelectedIndex = adr_dec1;
                        }
                    }
                }
                textBoxMemUnit.Text = string.Format("{0:X2}", num);           //显示主存单元            
            }

            /*************** LDI ***************/
            if (strArray[0] == "1110")
            {
                string temp1 = listBoxMachineInst.Items[i].ToString();
                //string[] strArray1 = { temp.Substring(0, 4), temp.Substring(4, 4), temp.Substring(8, 8) };
                //新版LDI指令
                string[] strArray1 = { temp.Substring(0, 4), temp.Substring(12, 4), temp.Substring(4, 8) };
                int RD_index = Convert.ToInt32(strArray1[1], 2);
                MM[RD_index] = strArray1[2];
                textBoxes[RD_index].Text = string.Format("{0:X4}", Convert.ToInt32(strArray1[2], 2)).ToUpper();
                num = Convert.ToInt32(strArray1[2], 2);
                textBoxMemUnit.Text = string.Format("{0:X2}", num);
                textBox_BUS.Text = String.Format("{0:X4}", num);
                listBoxMemory.Items[RD_index] = RD_index.ToString("X4") + ":" + Convert.ToString(num & 0xFF, 2).PadLeft(8, '0');
                if (RD_index < listBoxMemory.Items.Count)
                {
                    listBoxMemory.SelectedIndex = RD_index;
                }
            }
            /*************** LD ****************/
            else if (strArray[0] == "1001")    //LD
            {
                int adr = Convert.ToInt32(MM[7], 2);   //把KKKKKKKK转成10进制→adr
                textBoxMemUnit.Text = string.Format("{0:X2}", Convert.ToInt32(MM[adr], 2));
                textBoxes[Convert.ToInt32(strArray[2], 2)].Text = string.Format("{0:X4}", Convert.ToInt32(MM[adr], 2));
                textBox_BUS.Text = String.Format("{0:X4}", Convert.ToInt32(MM[adr], 2));
                MM[Convert.ToInt32(strArray[2], 2)] = DecToBin(Convert.ToInt32(MM[adr], 2));
                listBoxMemory.Items[Convert.ToInt32(strArray[2], 2)] = Convert.ToInt32(strArray[2], 2).ToString("X4") + ":" + Convert.ToString(Convert.ToInt32(MM[adr], 2) & 0xFF, 2).PadLeft(8, '0');
                if (Convert.ToInt32(strArray[2], 2) < listBoxMemory.Items.Count)
                {
                    listBoxMemory.SelectedIndex = Convert.ToInt32(strArray[2], 2);
                }

            }
        }
        //通用PSW状态刷新器
        private void SetPSW(int v, int c, int n, int z)
        {
            textBox_PSW.Text = "     " + v + "    " + c + "    " + n + "    " + z;
        }
        //通用PSW状态判断器
        private void UpdatePSW(int result, ref int v, ref int c, ref int n, ref int z)
        {
            n = result < 0 ? 1 : 0;
            z = result == 0 ? 1 : 0;
            v = (result > 127 || result < -128) ? 1 : 0;
            c = result > 255 ? 1 : 0;
            if (c == 1) result -= 256;
            SetPSW(v, c, n, z);
        }

        //通用寻址函数
        private (int value, int address) GetOperand(int regIndex, string addrMode, TextBox[] regTextBoxes, bool isSource)
        {
            int value = 0;
            int address = -1;

            if (addrMode == "000") // 寄存器直接
            {
                value = Convert.ToInt32(regTextBoxes[regIndex].Text, 16);
                address = regIndex;
            }
            else if (addrMode == "001") // 寄存器间接 (R)
            {
                address = Convert.ToInt32(MM[regIndex], 2);
                value = Convert.ToInt32(MM[address], 2);
            }
            else if (addrMode == "010") // 寄存器间接自增 (R)+
            {
                address = Convert.ToInt32(MM[regIndex], 2);
                value = Convert.ToInt32(MM[address], 2);

                // 更新寄存器
                int newRegValue = Convert.ToInt32(MM[regIndex], 2) + 1;
                MM[regIndex] = DecToBin(newRegValue);
                regTextBoxes[regIndex].Text = string.Format("{0:X4}", newRegValue);
                if (regIndex < 256)
                {
                    listBoxMemory.Items[regIndex] = regIndex.ToString("X4") + ":" + Convert.ToString(newRegValue & 0xFF, 2).PadLeft(8, '0');
                }
                if (regIndex < listBoxMemory.Items.Count)
                {
                    listBoxMemory.SelectedIndex = regIndex;
                }
            }
            else if (addrMode == "011") // 双重间接自增 @(R)+
            {
                int ptrAddress = Convert.ToInt32(MM[regIndex], 2);
                address = Convert.ToInt32(MM[ptrAddress], 2);
                value = Convert.ToInt32(MM[address], 2);

                // 更新寄存器
                int newRegValue = Convert.ToInt32(MM[regIndex], 2) + 1;
                MM[regIndex] = DecToBin(newRegValue);
                regTextBoxes[regIndex].Text = string.Format("{0:X4}", newRegValue);
                if (regIndex < 256)
                {
                    listBoxMemory.Items[regIndex] = regIndex.ToString("X4") + ":" + Convert.ToString(newRegValue & 0xFF, 2).PadLeft(8, '0');
                }
                if (regIndex < listBoxMemory.Items.Count)
                {
                    listBoxMemory.SelectedIndex = regIndex;
                }
            }
            else if (addrMode == "100") // 变址 X(R)
            {
                address = Convert.ToInt32(MM[regIndex], 2) + X;
                value = Convert.ToInt32(MM[address], 2);
                PC += 2;
                textBox_PC.Text = string.Format("{0:X4}", PC);
            }

            return (value, address);
        }

        public string DecToBin(int decimalNum)
        {
            string binaryNum = Convert.ToString(decimalNum & 0xFF, 2); // 确保只取低8位
            return binaryNum.PadLeft(8, '0'); // 保证返回8位
        }

        // 在 Form1 类中添加以下变量
        private List<List<int>> pipelineGrid = new List<List<int>>();
        private int currentCycle = 0;
        private int maxDisplayCycles = 15; // 最多显示15个时钟周期

        private void DrawPipeline()
        {
            if (panelPipeline == null) return;

            using (Graphics g = panelPipeline.CreateGraphics())
            {
                g.Clear(Color.White);
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

                // 设置绘制参数
                int cellSize = 25;
                int margin = 30;
                int startX = margin;
                int startY = margin;

                // 绘制功能段标签
                string[] stageNames = { "取指 FT", "源操作 ST", "目的操作 DT", "执行 ET" };
                Font stageFont = new Font("Microsoft YaHei", 8, FontStyle.Bold);

                for (int i = 0; i < 4; i++)
                {
                    g.DrawString(stageNames[i], stageFont, Brushes.Black, 5, startY + i * cellSize + 5);
                }

                // 确定显示的周期范围
                int startCycle = Math.Max(0, currentCycle - maxDisplayCycles);
                int displayCycles = Math.Min(maxDisplayCycles, currentCycle);

                // 绘制周期标签
                for (int cycle = 0; cycle < displayCycles; cycle++)
                {
                    int actualCycle = startCycle + cycle;
                    g.DrawString($"T{actualCycle}", stageFont, Brushes.Black,
                                 startX + cycle * cellSize + 5, startY - 20);
                }

                // 绘制流水线网格
                for (int stage = 0; stage < 4; stage++)
                {
                    for (int cycle = 0; cycle < displayCycles; cycle++)
                    {
                        int actualCycle = startCycle + cycle;

                        if (actualCycle < pipelineGrid[stage].Count)
                        {
                            int instIndex = pipelineGrid[stage][actualCycle];

                            // 修改：在ET阶段，如果当前为空闲，且上一周期有指令，则显示上一周期的指令
                            if (stage == 3 && instIndex == -1 && actualCycle > 0)
                            {
                                if (actualCycle - 1 < pipelineGrid[stage].Count)
                                {
                                    int prevIndex = pipelineGrid[stage][actualCycle - 1];
                                    if (prevIndex >= 0)
                                    {
                                        instIndex = prevIndex;
                                    }
                                }
                            }

                            Rectangle rect = new Rectangle(
                                startX + cycle * cellSize,
                                startY + stage * cellSize,
                                cellSize - 2,
                                cellSize - 2
                            );

                            if (instIndex >= 0)
                            {
                                Color cellColor = GetInstructionColor(instIndex);
                                using (Brush brush = new SolidBrush(cellColor))
                                {
                                    g.FillRectangle(brush, rect);
                                }
                                g.DrawString($"I{instIndex}", this.Font, Brushes.White,
                                             rect.X + 3, rect.Y + 5);
                            }
                            else
                            {
                                g.FillRectangle(Brushes.White, rect);
                            }

                            g.DrawRectangle(Pens.Gray, rect);
                        }
                    }
                }
            }
        }

        // 为不同指令生成不同颜色
        private Color GetInstructionColor(int instIndex)
        {
            // 使用指令索引生成不同颜色
            return Color.FromArgb(
                128,
                (instIndex * 50) % 256,
                (instIndex * 100) % 256,
                (instIndex * 150) % 256
            );
        }

    }
}
