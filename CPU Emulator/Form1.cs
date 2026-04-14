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
using System.Reflection;

namespace CPU_Emulator
{
    public partial class Form1 : Form
    {
        String[] DataMem = new string[65536];  
        int PC = 32;                    //PC从16进制的1000开始
        int X;                          //变址寻址的位移量
        string[] op_name = { "NOP", "ADD", "SUB", "MUL", "INC", "DEC", "NEG", "JMP", "JC", "MOV", "LDI", "LD", "ST" };
        string[] op_maccode = { "0000", "0001", "0010", "0011", "0100", "0101", "0110", "0111", "1000", "1010", "1110", "1001", "1111" };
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
                DataMem[count] = "00000000";
                // 只在前256项添加到列表框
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
            textBoxPC.Text = string.Format("{0:X4}", PC);
            // 初始化定时器
            autoTimer = new System.Windows.Forms.Timer();
            autoTimer.Interval = 300; // 300ms
            autoTimer.Tick += new EventHandler(AutoTimer_Tick);
            // 初始化时禁用部分按钮
            btnAutoStart.Enabled = false;
            btnOneStep.Enabled = false;
            btnReset.Enabled = false;
            btnQuickStart.Enabled = false;
            btnClear.Enabled = false;
            // 绑定同步事件
            textBoxLT.TextChanged += (s, ev) => textBoxLT2.Text = textBoxLT.Text;
            textBoxLA.TextChanged += (s, ev) => textBoxLA2.Text = textBoxLA.Text;
            textBoxBUS.TextChanged += (s, ev) => textBoxBUS2.Text = textBoxBUS.Text;
            textBoxSR.TextChanged += (s, ev) => textBoxSR2.Text = textBoxSR.Text;
            textBoxDR.TextChanged += (s, ev) => textBoxDR2.Text = textBoxDR.Text;
            textBoxTEMP.TextChanged += (s, ev) => textBoxTEMP2.Text = textBoxTEMP.Text;
            textBoxPC.TextChanged += (s, ev) => textBoxPC2.Text = textBoxPC.Text;
            textBoxIR.TextChanged += (s, ev) => textBoxIR2.Text = textBoxIR.Text;
            textBoxMAR.TextChanged += (s, ev) => textBoxMAR2.Text = textBoxMAR.Text;
            textBoxMDR.TextChanged += (s, ev) => textBoxMDR2.Text = textBoxMDR.Text;
            // 初始同步
            textBoxLT2.Text = textBoxLT.Text;
            textBoxLA2.Text = textBoxLA.Text;
            textBoxBUS2.Text = textBoxBUS.Text;
            textBoxSR2.Text = textBoxSR.Text;
            textBoxDR2.Text = textBoxDR.Text;
            textBoxTEMP2.Text = textBoxTEMP.Text;
            textBoxPC2.Text = textBoxPC.Text;
            textBoxIR2.Text = textBoxIR.Text;
            textBoxMAR2.Text = textBoxMAR.Text;
            textBoxMDR2.Text = textBoxMDR.Text;
        }
        // 自律执行定时器Tick行为
        private void AutoTimer_Tick(object sender, EventArgs e)
        {
            if (label_finish.Text != "执行完毕")
            {
                btnOneStep_Click(this, EventArgs.Empty);
            }
            else
            {
                autoTimer.Stop();
                isAutoExecuting = false;
            }

        }
        //数据及状态复位函数
        private void ResetData()
        {
            // 高亮状态复位
            highlightTokens.Clear();
            Action<Control> resetBackground = ctrl => {
                if (ctrl is TextBox)
                {
                    ctrl.BackColor = SystemColors.Window;
                }
            };
            // 清除所有相关控件的高亮
            var controlsToReset = new List<Control>();
            // 添加通用寄存器组
            controlsToReset.AddRange(groupBoxGenericRegister.Controls.Cast<Control>());
            // 添加其他寄存器组
            controlsToReset.AddRange(groupBoxOtherRegister.Controls.Cast<Control>());
            // 添加临时寄存器
            controlsToReset.Add(textBoxLA);
            controlsToReset.Add(textBoxLT);
            controlsToReset.Add(textBoxTEMP);
            // 添加同步控件（带2后缀的文本框）
            controlsToReset.Add(textBoxLA2);
            controlsToReset.Add(textBoxLT2);
            controlsToReset.Add(textBoxBUS2);
            controlsToReset.Add(textBoxSR2);
            controlsToReset.Add(textBoxDR2);
            controlsToReset.Add(textBoxTEMP2);
            controlsToReset.Add(textBoxPC2);
            controlsToReset.Add(textBoxIR2);
            controlsToReset.Add(textBoxMAR2);
            controlsToReset.Add(textBoxMDR2);
            controlsToReset.Add(textBoxMemUnit);
            // 应用背景重置
            foreach (var ctrl in controlsToReset)
            {
                resetBackground(ctrl);
            }
            // 寄存器组数据复位
            foreach (Control i in groupBoxGenericRegister.Controls)
            {
                if (i is TextBox)
                {
                    if (i == textBoxPC) i.Text = "0020";
                    else if (i == textBoxSR) i.Text = "0000";
                    else i.Text = "0000";
                }
            }
            foreach (Control i in groupBoxGenericRegister.Controls)
            {
                if (i is TextBox)
                {
                    if (i == textBoxPC) i.Text = "0020";
                    else if (i == textBoxSR) i.Text = "0000";
                    else i.Text = "0000";
                }
            }
            //其他寄存器组数据复位
            foreach (Control i in groupBoxOtherRegister.Controls)
            {
                if (i is TextBox)
                {
                    if (i == textBoxPC) i.Text = "0020";
                    else if (i == textBoxIR) i.Text = "0000000000000000";
                    else if (i == textBoxPSW) i.Text = "     0    0    0    0 ";
                    else i.Text = "0000";
                }
            }
            for (int count = 0; count < 65536; count++)//将“内存”全格式化为0F
            {
                DataMem[count] = "00000000";
            }
            listBoxInstCycle.SelectedIndex = 0;
            listBoxAssemInst.SelectedIndex = 0;
            listBoxMachineInst.SelectedIndex = 0;
            listBoxInstMemory.SelectedIndex = 0;
            textBoxMemUnit.Text = "00";
            textBoxMicroInst.Clear();
            textBoxLA.Text = "0000";
            textBoxLT.Text = "0000";
            textBoxTEMP.Text = "0000";
            // 清空内存
            listBoxMemory.Items.Clear();
            for (int count = 0; count < 256; count++)
            {
                listBoxMemory.Items.Add(count.ToString("X4") + ":" + "00000000");
            }
            modifiedMemory.Clear(); // 清空内存修改记录
            times = 0;
            circle = 0;
            PC = 32;
        }
        //汇编指令、机器指令和指令存储器状态同步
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
        //打开汇编程序文件
        private void btnOpenFile_Click(object sender, EventArgs e)
        {
            FileStream fs2 = new FileStream("测试分析.txt", FileMode.Append, FileAccess.Write);
            StreamWriter sw1 = new StreamWriter(fs2);
            sw1.WriteLine("//从文件导入汇编指令");
            sw1.Close();
            fs2.Close();
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Multiselect = false;                     //该值确定是否可以选择多个文件
            dialog.Title = "选择汇编程序文件";
            dialog.Filter = "data文件(*.data)|*.data";
            dialog.InitialDirectory = System.Windows.Forms.Application.StartupPath;
            if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                string file = dialog.FileName;
                StreamReader sr = new StreamReader(file, Encoding.Default);
                String line;
                while ((line = sr.ReadLine()) != null)
                {
                    // 检查指令有效性
                    if (!IsInstructionValid(line))
                    {
                        MessageBox.Show($"非法指令: {line}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        continue;
                    }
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
                    string instAddr = string.Format("{0:X4}", (2 * i + 32));
                    string instValue = machineCode.Replace(" ", "");
                    listBoxInstMemory.Items.Add(instAddr + ":" + instValue);
                }
            }
            // 文件导入成功后启用按钮
            if (listBoxAssemInst.Items.Count > 0)
            {
                btnAutoStart.Enabled = true;
                btnOneStep.Enabled = true;
                btnReset.Enabled = true;
                btnQuickStart.Enabled = true;
                btnClear.Enabled = true;
            }
        }
        //手动输入指令
        private void btnManualExe_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxManualExe.Text))
            {
                MessageBox.Show("指令为空，请输入有效指令");
                return;
            }
            string assemblyInstruction = textBoxManualExe.Text;

            // 检查指令有效性
            if (!IsInstructionValid(assemblyInstruction))
            {
                MessageBox.Show($"非法指令: {assemblyInstruction}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBoxManualExe.Clear();
                return;
            }
            else
            {
                FileStream fs2 = new FileStream("测试分析.txt", FileMode.Append, FileAccess.Write);
                StreamWriter sw1 = new StreamWriter(fs2);
                sw1.WriteLine("//手动输入汇编指令");
                sw1.Close();
                fs2.Close();
                listBoxAssemInst.Items.Add(assemblyInstruction);
                string machineCode = AssemToMachineCode(assemblyInstruction);
                listBoxMachineInst.Items.Add(machineCode);
                string instAddr = string.Format("{0:X4}", (2 * listBoxAssemInst.Items.Count + 32));
                string instValue = machineCode.Replace(" ", "");
                listBoxInstMemory.Items.Add(instAddr + ":" + instValue);
                textBoxManualExe.Clear();
            }
            // 手动输入成功后启用按钮
            if (listBoxAssemInst.Items.Count > 0)
            {
                btnAutoStart.Enabled = true;
                btnOneStep.Enabled = true;
                btnReset.Enabled = true;
                btnQuickStart.Enabled = true;
                btnClear.Enabled = true;
            }
        }
        //单步执行汇编代码
        int timeso = 0;
        int times = 0;
        int circle = 0;
        private void btnOneStep_Click(object sender, EventArgs e)
        {
            // 如果是第一条指令的第一个周期，清空内存记录
            if (times == 0 && circle == 0)
            {
                modifiedMemory.Clear();
            }
            if (times <= listBoxAssemInst.Items.Count - 1)
            {
                if (times >= 1)
                {
                    string temp = listBoxMachineInst.Items[timeso].ToString();
                    if (temp.Substring(0, 4) == "0111" || (temp.Substring(0, 4) == "1000" && temp.Substring(15, 3) == "010" && textBoxPSW.Text.ToCharArray()[15] == '1') || (temp.Substring(0, 4) == "1000" && temp.Substring(15, 3) == "001" && textBoxPSW.Text.ToCharArray()[20] == '1'))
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
                int oldPC = PC; // 保存当前PC
                PC += 2;        // PC自增
                textBoxPC.Text = string.Format("{0:X4}", PC);
                HighlightControl(textBoxPC);
                textBoxMAR.Text = string.Format("{0:X4}", oldPC); // MAR=旧PC
                HighlightControl(textBoxMAR);
                textBoxBUS.Text = string.Format("{0:X4}", oldPC); // BUS=旧PC
                HighlightControl(textBoxBUS);
                string highByte = DataMem[oldPC];
                string lowByte = DataMem[oldPC + 1];
                string instruction = highByte + lowByte;
                textBoxMDR.Text = Convert.ToInt32(instruction, 2).ToString("X4");
                HighlightControl(textBoxMDR);
                textBoxIR.Text = instruction;
                textBoxLT.Text = string.Format("{0:X4}", PC); // LT=新PC
                HighlightControl(textBoxLT);
                string temp = listBoxMachineInst.Items[times].ToString();
                textBoxIR.Text = temp.Replace(" ", "");
                HighlightControl(textBoxIR);
                textBoxLA.Text = "0000";
            }
            //FT
            if (listBoxInstCycle.SelectedIndex == 0)
            {
                string temp = listBoxMachineInst.Items[times].ToString();
                textBoxMicroInst.AppendText(FT_MicroInst(temp.Substring(0, 4)) + Environment.NewLine);
                FileStream fs = new FileStream("测试分析.txt", FileMode.Append, FileAccess.Write);
                StreamWriter sw = new StreamWriter(fs);
                sw.WriteLine((PC - 2).ToString("X4") + " " + listBoxAssemInst.Items[times].ToString());
               // sw.WriteLine(listBoxAssemInst.Items[times].ToString());
                sw.WriteLine("//机器码:"+listBoxMachineInst.Items[times].ToString());
                sw.Close();
                fs.Close();
                SaveData(0);
            }
            //ST
            if (listBoxInstCycle.SelectedIndex == 1)
            {
                TextBox[] textBoxes = new TextBox[] { textBoxR0, textBoxR1, textBoxR2, textBoxR3, textBoxR4, textBoxR5, textBoxR6, textBoxR7 };
                string cdoe_str_temp = listBoxMachineInst.Items[times].ToString();
                string substr1 = cdoe_str_temp.Substring(0, 4);
                string substr2 = cdoe_str_temp.Substring(5, 3);
                string substr3 = cdoe_str_temp.Substring(8, 3);
                string substr4 = cdoe_str_temp.Substring(12, 3);
                string substr5 = cdoe_str_temp.Substring(15, 3);
                int s_index = 0;               //源操作数寄存器 索引值，方便操作数组
                int s_num = 0;                 //源寄存器显示框 16进制数值的 10进制表示
                int d_index = 0;               //目的操作数寄存器 索引值，方便操作数组
                int d_num = 0;                 //目的寄存器显示框 16进制数值的 10进制表示
                if (substr1 != "1110" && substr1 != "0000")
                {
                    s_index = Convert.ToInt32(substr5, 2);               
                    s_num = Convert.ToInt32(textBoxes[s_index].Text, 16); 
                    d_index = Convert.ToInt32(substr3, 2);               
                    d_num = Convert.ToInt32(textBoxes[d_index].Text, 16); 
                }
                //NOP
                if (substr1 == "0000")
                {
                    textBoxSR.Text = "0000";
                    textBoxBUS.Text = "0000";
                    textBoxMDR.Text = "0000";
                    textBoxMAR.Text = "0000";
                }
                //ADD\SUB\MUL\MOV\ST
                else if (substr1 == "0001" || substr1 == "0010" || substr1 == "0011" || substr1 == "1010" || substr1 == "1111")
                {
                    if (substr4 == "000")
                    {
                        textBoxSR.Text = String.Format("{0:X4}", s_num);
                        textBoxBUS.Text = String.Format("{0:X4}", s_num);
                        textBoxMDR.Text = String.Format("{0:X4}", s_num);
                        textBoxMAR.Text = String.Format("{0:X4}", s_index);
                        HighlightControl(textBoxSR);
                        HighlightControl(textBoxBUS);
                        HighlightControl(textBoxMDR);
                        HighlightControl(textBoxMAR);
                    }
                    //ST (R)\ST (R)+
                    else if (substr4 == "001" || substr4 == "010")  
                    {
                        string num1_in_MM;
                        int adr_dec = Convert.ToInt32(DataMem[s_index], 2);
                        num1_in_MM = DataMem[adr_dec];
                        s_num = Convert.ToInt32(num1_in_MM, 2);
                        textBoxSR.Text = String.Format("{0:X4}", s_num);
                        textBoxBUS.Text = String.Format("{0:X4}", s_num);
                        textBoxMDR.Text = String.Format("{0:X4}", s_num);
                        textBoxMAR.Text = String.Format("{0:X4}", adr_dec);
                        textBoxLA.Text = textBoxBUS.Text;
                        HighlightControl(textBoxLA);
                        HighlightControl(textBoxSR);
                        HighlightControl(textBoxBUS);
                        HighlightControl(textBoxMDR);
                        HighlightControl(textBoxMAR);
                    }
                    //ST @(R)+
                    else if (substr4 == "011")   
                    {
                        string num1_in_MM;
                        int adr_dec = Convert.ToInt32(DataMem[s_index], 2);
                        adr_dec = Convert.ToInt32(DataMem[adr_dec], 2);
                        num1_in_MM = DataMem[adr_dec];
                        s_num = Convert.ToInt32(num1_in_MM, 2);
                        textBoxSR.Text = String.Format("{0:X4}", s_num);
                        textBoxBUS.Text = String.Format("{0:X4}", s_num);
                        textBoxMDR.Text = String.Format("{0:X4}", s_num);
                        textBoxMAR.Text = String.Format("{0:X4}", adr_dec);
                        HighlightControl(textBoxSR);
                        HighlightControl(textBoxBUS);
                        HighlightControl(textBoxMDR);
                        HighlightControl(textBoxMAR);
                        textBoxTEMP.Text = textBoxBUS.Text;
                        HighlightControl(textBoxTEMP);
                    }
                    if (substr4 == "100")
                    {
                        textBoxLA.Text = textBoxBUS.Text;
                        HighlightControl(textBoxLA);
                    }
                    textBoxMicroInst.AppendText(ST_MicroInst(substr4, substr5) + Environment.NewLine);
                }
                //JC
                else if (substr1 == "1000")
                {
                    if (substr2 == "000")
                    {
                        textBoxSR.Text = String.Format("{0:X4}", d_num);
                        textBoxBUS.Text = String.Format("{0:X4}", d_num);
                        textBoxMDR.Text = String.Format("{0:X4}", d_num);
                        textBoxMAR.Text = String.Format("{0:X4}", d_index);
                        HighlightControl(textBoxSR);
                        HighlightControl(textBoxBUS);
                        HighlightControl(textBoxMDR);
                        HighlightControl(textBoxMAR);
                    }
                    //ST (R)//ST (R)+
                    else if (substr2 == "001" || substr2 == "010")  
                    {
                        string num2_in_MM;
                        int adr_dec = Convert.ToInt32(DataMem[d_index], 2);
                        num2_in_MM = DataMem[adr_dec];
                        d_num = Convert.ToInt32(num2_in_MM, 2);
                        textBoxSR.Text = String.Format("{0:X4}", d_num);
                        textBoxBUS.Text = String.Format("{0:X4}", d_num);
                        textBoxMDR.Text = String.Format("{0:X4}", d_num);
                        textBoxMAR.Text = String.Format("{0:X4}", adr_dec);
                        HighlightControl(textBoxSR);
                        HighlightControl(textBoxBUS);
                        HighlightControl(textBoxMDR);
                        HighlightControl(textBoxMAR);
                        textBoxLA.Text = textBoxBUS.Text;
                        HighlightControl(textBoxLA);
                    }
                    //ST @(R)+
                    else if (substr2 == "011")  
                    {
                        string num2_in_MM;
                        int adr_dec = Convert.ToInt32(DataMem[d_index], 2);
                        adr_dec = Convert.ToInt32(DataMem[adr_dec], 2);
                        num2_in_MM = DataMem[adr_dec];
                        d_num = Convert.ToInt32(num2_in_MM, 2);
                        textBoxSR.Text = String.Format("{0:X4}", d_num);
                        textBoxBUS.Text = String.Format("{0:X4}", d_num);
                        textBoxMDR.Text = String.Format("{0:X4}", d_num);
                        textBoxMAR.Text = String.Format("{0:X4}", adr_dec);
                        HighlightControl(textBoxSR);
                        HighlightControl(textBoxBUS);
                        HighlightControl(textBoxMDR);
                        HighlightControl(textBoxMAR);
                        textBoxTEMP.Text = textBoxBUS.Text;
                        HighlightControl(textBoxTEMP);
                    }
                    textBoxMicroInst.AppendText(ST_MicroInst(substr2, substr3) + Environment.NewLine);
                }
                //INC\DEC\NEG
                else if (substr1 == "0100" || substr1 == "0101" || substr1 == "0110" )
                {
                    if (substr2 == "000")
                    {
                        textBoxSR.Text = String.Format("{0:X4}", d_num);
                        textBoxBUS.Text = String.Format("{0:X4}", d_num);
                        textBoxMDR.Text = String.Format("{0:X4}", d_num);
                        textBoxMAR.Text = String.Format("{0:X4}", d_index);
                        HighlightControl(textBoxSR);
                        HighlightControl(textBoxBUS);
                        HighlightControl(textBoxMDR);
                        HighlightControl(textBoxMAR);
                    }
                    //ST (R)\ST (R)+
                    else if (substr2 == "001" || substr2 == "010")  
                    {
                        string num2_in_MM;
                        int adr_dec = Convert.ToInt32(DataMem[d_index], 2);
                        num2_in_MM = DataMem[adr_dec];
                        d_num = Convert.ToInt32(num2_in_MM, 2);
                        textBoxSR.Text = String.Format("{0:X4}", d_num);
                        textBoxBUS.Text = String.Format("{0:X4}", d_num);
                        textBoxMDR.Text = String.Format("{0:X4}", d_num);
                        textBoxMAR.Text = String.Format("{0:X4}", adr_dec);
                        HighlightControl(textBoxSR);
                        HighlightControl(textBoxBUS);
                        HighlightControl(textBoxMDR);
                        HighlightControl(textBoxMAR);
                        textBoxLA.Text = textBoxBUS.Text;
                        HighlightControl(textBoxLA);
                    }
                    //ST @(R)+
                    else if (substr2 == "011")   
                    {
                        string num2_in_MM;
                        int adr_dec = Convert.ToInt32(DataMem[d_index], 2);
                        adr_dec = Convert.ToInt32(DataMem[adr_dec], 2);
                        num2_in_MM = DataMem[adr_dec];
                        d_num = Convert.ToInt32(num2_in_MM, 2);
                        textBoxSR.Text = String.Format("{0:X4}", d_num);
                        textBoxBUS.Text = String.Format("{0:X4}", d_num);
                        textBoxMDR.Text = String.Format("{0:X4}", d_num);
                        textBoxMAR.Text = String.Format("{0:X4}", adr_dec);
                        HighlightControl(textBoxSR);
                        HighlightControl(textBoxBUS);
                        HighlightControl(textBoxMDR);
                        HighlightControl(textBoxMAR);
                        textBoxTEMP.Text = textBoxBUS.Text;
                        HighlightControl(textBoxTEMP);
                    }
                    textBoxMicroInst.AppendText(ST_MicroInst(substr2, substr3) + Environment.NewLine);
                }
                //JMP
                else if (substr1 == "0111")
                {
                    if (substr4 == "000")
                    {
                        textBoxSR.Text = String.Format("{0:X4}", d_num);
                        textBoxBUS.Text = String.Format("{0:X4}", d_num);
                        textBoxMDR.Text = String.Format("{0:X4}", d_num);
                        textBoxMAR.Text = String.Format("{0:X4}", d_index);
                        HighlightControl(textBoxSR);
                        HighlightControl(textBoxBUS);
                        HighlightControl(textBoxMDR);
                        HighlightControl(textBoxMAR);
                    }
                    textBoxMicroInst.AppendText(ST_MicroInst(substr4, substr5) + Environment.NewLine);
                }
                //LDI
                else if (substr1 == "1110")
                {
                    string a = cdoe_str_temp.Substring(5, 8);
                    textBoxSR.Text = string.Format("{0:X4}", Convert.ToInt32(a, 2));
                    textBoxBUS.Text = string.Format("{0:X4}", Convert.ToInt32(a, 2));
                    textBoxMDR.Text = string.Format("{0:X4}", Convert.ToInt32(a, 2));
                    textBoxMAR.Text = "0000";
                    HighlightControl(textBoxSR);
                    HighlightControl(textBoxBUS);
                    HighlightControl(textBoxMDR);
                    textBoxMicroInst.AppendText("ST:\r\nRs->BUS,BUS->SR\r\n" + Environment.NewLine);
                    textBoxLA.Text = textBoxBUS.Text;
                    HighlightControl(textBoxLA);
                }
                //LD
                else if (substr1 == "1001")
                {
                    int adr = Convert.ToInt32(DataMem[7], 2);   
                    textBoxSR.Text = string.Format("{0:X4}", Convert.ToInt32(DataMem[adr], 2));
                    textBoxBUS.Text = string.Format("{0:X4}", Convert.ToInt32(DataMem[adr], 2));
                    textBoxMDR.Text = string.Format("{0:X4}", Convert.ToInt32(DataMem[adr], 2));
                    textBoxMAR.Text = String.Format("{0:X4}", adr);
                    HighlightControl(textBoxSR);
                    HighlightControl(textBoxBUS);
                    HighlightControl(textBoxMDR);
                    HighlightControl(textBoxMAR);
                    textBoxMicroInst.AppendText(ST_MicroInst("000", "111") + Environment.NewLine);
                }
                SaveData(1);
                //JMC\JC
                if (substr1 == "0111" || substr1 == "1000") 
                {
                    textBoxTEMP.Text = textBoxBUS.Text;
                    HighlightControl(textBoxTEMP);
                }
                if (substr4 == "001" || substr4 == "010" || substr4 == "100")
                {
                    textBoxLA.Text = textBoxBUS.Text; 
                }
                if (substr4 == "011")
                {
                    textBoxTEMP.Text = textBoxBUS.Text; 
                }
                if (substr4 == "010" || substr4 == "011")
                {
                    textBoxLT.Text = textBoxes[s_index].Text; 
                    HighlightControl(textBoxLT);
                }
            }
            //DT
            if (listBoxInstCycle.SelectedIndex == 2)
            {
                TextBox[] textBoxes = new TextBox[] { textBoxR0, textBoxR1, textBoxR2, textBoxR3, textBoxR4, textBoxR5, textBoxR6, textBoxR7 };
                string code_str_temp = listBoxMachineInst.Items[times].ToString();
                string substr1 = code_str_temp.Substring(0, 4);
                string substr2 = code_str_temp.Substring(5, 3);
                string substr3 = code_str_temp.Substring(8, 3);
                string substr4 = code_str_temp.Substring(12, 3);
                string substr5 = code_str_temp.Substring(15, 3);
                int s_index = 0;               
                int s_num = 0; 
                int d_index = 0;            
                int d_num = 0; 
                if (substr1 != "1110" && substr1 != "0000")
                {
                    s_index = Convert.ToInt32(substr5, 2);               
                    s_num = Convert.ToInt32(textBoxes[s_index].Text, 16); 
                    d_index = Convert.ToInt32(substr3, 2);              
                    d_num = Convert.ToInt32(textBoxes[d_index].Text, 16); 
                }
                //NOP\JC\INC\DEC\NEG\JMP
                if (substr1 == "0000" || substr1 == "1000" || substr1 == "0100" || substr1 == "0101" || substr1 == "0110" || substr1 == "0111")
                {
                    textBoxDR.Text = "0000";
                    textBoxBUS.Text = "0000";
                    textBoxMDR.Text = "0000";
                    textBoxMAR.Text = "0000";
                }
                //ADD\SUB\MUL\MOV\LD
                else if (substr1 == "0001" || substr1 == "0010" || substr1 == "0011" || substr1 == "1010" || substr1 == "1001")
                {
                    if (substr2 == "000")
                    {
                        textBoxDR.Text = String.Format("{0:X4}", d_num);
                        textBoxBUS.Text = String.Format("{0:X4}", d_num);
                        textBoxMDR.Text = String.Format("{0:X4}", d_num);
                        textBoxMAR.Text = String.Format("{0:X4}", d_index);
                        HighlightControl(textBoxDR);
                        HighlightControl(textBoxBUS);
                        HighlightControl(textBoxMDR);
                        HighlightControl(textBoxMAR);

                    }
                    //ST (R)//ST (R)+
                    else if (substr2 == "001" || substr2 == "010")  
                    {
                        string num2_in_MM;
                        int adr_dec = Convert.ToInt32(DataMem[d_index], 2);
                        num2_in_MM = DataMem[adr_dec];
                        d_num = Convert.ToInt32(num2_in_MM, 2);
                        textBoxDR.Text = String.Format("{0:X4}", d_num);
                        textBoxBUS.Text = String.Format("{0:X4}", d_num);
                        textBoxMDR.Text = String.Format("{0:X4}", d_num);
                        textBoxMAR.Text = String.Format("{0:X4}", adr_dec);
                        HighlightControl(textBoxDR);
                        HighlightControl(textBoxBUS);
                        HighlightControl(textBoxMDR);
                        HighlightControl(textBoxMAR);
                        textBoxLA.Text = textBoxBUS.Text;
                        HighlightControl(textBoxLA);
                    }
                    //ST @(R)+
                    else if (substr2 == "011")   
                    {
                        string num2_in_MM;
                        int adr_dec = Convert.ToInt32(DataMem[d_index], 2);
                        adr_dec = Convert.ToInt32(DataMem[adr_dec], 2);
                        num2_in_MM = DataMem[adr_dec];
                        d_num = Convert.ToInt32(num2_in_MM, 2);
                        textBoxDR.Text = String.Format("{0:X4}", d_num);
                        textBoxBUS.Text = String.Format("{0:X4}", d_num);
                        textBoxMDR.Text = String.Format("{0:X4}", d_num);
                        textBoxMAR.Text = String.Format("{0:X4}", adr_dec);
                        HighlightControl(textBoxDR);
                        HighlightControl(textBoxBUS);
                        HighlightControl(textBoxMDR);
                        HighlightControl(textBoxMAR);
                        textBoxTEMP.Text = textBoxBUS.Text;
                        HighlightControl(textBoxTEMP);
                    }
                    textBoxMicroInst.AppendText(DT_MicroInst(substr2, substr3) + Environment.NewLine);
                }
                //LD
                else if (substr1 == "1001")
                {

                        textBoxDR.Text = String.Format("{0:X4}", s_num);
                        textBoxBUS.Text = String.Format("{0:X4}", s_num);
                        textBoxMDR.Text = String.Format("{0:X4}", s_num);
                        textBoxMAR.Text = String.Format("{0:X4}", s_index);
                        HighlightControl(textBoxDR);
                        HighlightControl(textBoxBUS);
                        HighlightControl(textBoxMDR);
                        HighlightControl(textBoxMAR);

                    textBoxMicroInst.AppendText(DT_MicroInst(substr4, substr5) + Environment.NewLine);
                }
                //LDI
                else if (substr1 == "1110")
                {
                    string a = code_str_temp.Substring(15, 3);
                    d_index = Convert.ToInt32(a, 2);
                    d_num = Convert.ToInt32(textBoxes[d_index].Text, 16);
                    textBoxDR.Text = string.Format("{0:X4}", d_num);
                    textBoxBUS.Text = string.Format("{0:X4}", d_num);
                    textBoxMDR.Text = string.Format("{0:X4}", d_num);
                    textBoxMAR.Text = String.Format("{0:X4}", d_index);
                    HighlightControl(textBoxDR);
                    HighlightControl(textBoxBUS);
                    HighlightControl(textBoxMDR);
                    HighlightControl(textBoxMAR);
                    textBoxMicroInst.AppendText("DT:\r\nRd->BUS,BUS->LA\r\n" + Environment.NewLine);
                }
                else if (substr1 == "1111")//st
                {
                    int adr = Convert.ToInt32(DataMem[7], 2); 
                    textBoxDR.Text = string.Format("{0:X4}", Convert.ToInt32(DataMem[adr], 2));
                    textBoxBUS.Text = string.Format("{0:X4}", Convert.ToInt32(DataMem[adr], 2));
                    textBoxMDR.Text = string.Format("{0:X4}", Convert.ToInt32(DataMem[adr], 2));
                    textBoxMAR.Text = String.Format("{0:X4}", adr);
                    HighlightControl(textBoxDR);
                    HighlightControl(textBoxBUS);
                    HighlightControl(textBoxMDR);
                    HighlightControl(textBoxMAR);
                    textBoxMicroInst.AppendText(DT_MicroInst("000", "111") + Environment.NewLine);  
                }
                SaveData(2);
                if (substr2 == "001" || substr2 == "010" || substr2 == "100")
                {
                    textBoxLA.Text = textBoxBUS.Text;
                }
                if (substr2 == "011")
                {
                    textBoxTEMP.Text = textBoxBUS.Text;
                }
                if (substr2 == "010" || substr2 == "011")
                {
                    textBoxLT.Text = textBoxes[d_index].Text; 
                    HighlightControl(textBoxLT);

                }
                if (substr1 == "0111" || substr1 == "1000")
                {
                    textBoxTEMP.Text = textBoxBUS.Text; 
                }
            }
            //ET
            if (listBoxInstCycle.SelectedIndex == 3)
            {
                textBoxMDR.Text = "0000";
                textBoxMAR.Text = "0000";
                if (times <= listBoxAssemInst.Items.Count - 1)
                {
                    string code_str_temp = listBoxMachineInst.Items[times].ToString();
                    string substr1 = code_str_temp.Substring(0, 4);
                    string substr2 = code_str_temp.Substring(5, 3);
                    string substr3 = code_str_temp.Substring(8, 3);
                    string substr4 = code_str_temp.Substring(12, 3);
                    string substr5 = code_str_temp.Substring(15, 3);
                    //LDI\JMP
                    if (substr1 == "1110" || substr1 == "0111")
                    {
                        textBoxMicroInst.AppendText(ET_MicroInst(substr1, substr5) + Environment.NewLine);
                    }
                    else
                    {
                        textBoxMicroInst.AppendText(ET_MicroInst(substr1, substr3) + Environment.NewLine);
                    }
                }
            }
            if (circle == 3)
            {
                if (listBoxAssemInst.SelectedIndex <= listBoxAssemInst.Items.Count - 1)
                {
                    //调用ALU模拟模块
                    ALU_Emulator(times);
                    timeso = times;
                    times++;
                    SaveData(3);
                }
                if (listBoxAssemInst.SelectedIndex == listBoxAssemInst.Items.Count - 1)
                {
                    label_finish.Text = "执行完毕";
                    label_finish.ForeColor = Color.Transparent;
                    MessageBox.Show("执行完毕");
                    label_finish.ForeColor = Color.Transparent;
                    using (FileStream fs = new FileStream("测试分析.txt", FileMode.Append, FileAccess.Write))
                    using (StreamWriter sw = new StreamWriter(fs))
                    {
                        // 辅助函数：将文本框值转换为适当格式的十六进制字符串
                        string FormatRegisterValue(string textBoxValue)
                        {
                            int value = Convert.ToInt32(textBoxValue, 16);
                            return value < 256 ? value.ToString("X2") : value.ToString("X4");
                        }
                        // 输出寄存器状态
                        sw.Write("执行完毕后的各结果分别为");
                        sw.WriteLine();
                        sw.Write($"//R0:{FormatRegisterValue(textBoxR0.Text)} ");
                        sw.Write($"R1:{FormatRegisterValue(textBoxR1.Text)}  ");
                        sw.Write($"R2:{FormatRegisterValue(textBoxR2.Text)}  ");
                        sw.Write($"R3:{FormatRegisterValue(textBoxR3.Text)}  ");
                        sw.Write($"R4:{FormatRegisterValue(textBoxR4.Text)}  ");
                        sw.Write($"R5:{FormatRegisterValue(textBoxR5.Text)}  ");
                        sw.Write($"R6:{FormatRegisterValue(textBoxR6.Text)}  ");
                        sw.Write($"R7:{FormatRegisterValue(textBoxR7.Text)}  ");
                        // 输出被修改的内存（按地址排序）
                        var sortedAddresses = modifiedMemory.Keys.OrderBy(addr => addr);
                        foreach (var addr in sortedAddresses)
                        {
                            sw.Write($"内存 {addr.ToString("X4")}:{modifiedMemory[addr].ToString("X2")}  ");
                        }
                        sw.WriteLine();
                    }
                    // 高亮状态复位
                    highlightTokens.Clear();
                    Action<Control> resetBackground = ctrl => {
                        if (ctrl is TextBox)
                        {
                            ctrl.BackColor = SystemColors.Window;
                        }
                    };
                    var controlsToReset = new List<Control>();
                    controlsToReset.AddRange(groupBoxGenericRegister.Controls.Cast<Control>());
                    controlsToReset.AddRange(groupBoxOtherRegister.Controls.Cast<Control>());
                    controlsToReset.Add(textBoxLA);
                    controlsToReset.Add(textBoxLT);
                    controlsToReset.Add(textBoxTEMP);
                    controlsToReset.Add(textBoxLA2);
                    controlsToReset.Add(textBoxLT2);
                    controlsToReset.Add(textBoxBUS2);
                    controlsToReset.Add(textBoxSR2);
                    controlsToReset.Add(textBoxDR2);
                    controlsToReset.Add(textBoxTEMP2);
                    controlsToReset.Add(textBoxPC2);
                    controlsToReset.Add(textBoxIR2);
                    controlsToReset.Add(textBoxMAR2);
                    controlsToReset.Add(textBoxMDR2);
                    controlsToReset.Add(textBoxMemUnit);
                    foreach (var ctrl in controlsToReset)
                    {
                        resetBackground(ctrl);
                    }
                }
                else
                {
                    label_finish.Text = " ";
                }
            }
            circle += 1;
        }

        //自律执行按钮
        private void btnAutoStart_Click(object sender, EventArgs e)
        {
            FileStream fs2 = new FileStream("测试分析.txt", FileMode.Append, FileAccess.Write);
            StreamWriter sw1 = new StreamWriter(fs2);
            sw1.WriteLine("指令从0020开始存储，所有存储单元初始值为00H（8位）,寄存器中都为00H（8位）\r\n存储器都按字节编址，即一个存储单元8位\n");
            sw1.Close();
            fs2.Close();

            // 启动定时器
            if (!isAutoExecuting)
            {
                isAutoExecuting = true;
                autoTimer.Start();
            }
        }

        //重置按钮
        private void btnReset_Click(object sender, EventArgs e)
        {
            // 停止定时器
            autoTimer.Stop();
            isAutoExecuting = false;
            FileStream fs2 = new FileStream("测试分析.txt", FileMode.Append, FileAccess.Write);
            StreamWriter sw1 = new StreamWriter(fs2);
            sw1.WriteLine("复位成功");
            sw1.Close();
            fs2.Close();
            ResetData();
            label_finish.Text = " ";
        }

        //快速计算按钮
        private void btnQuickStart_Click(object sender, EventArgs e)
        {
            FileStream fs2 = new FileStream("测试分析.txt", FileMode.Append, FileAccess.Write);
            StreamWriter sw1 = new StreamWriter(fs2);
            sw1.WriteLine("指令从0020开始存储，所有存储单元初始值为00H（8位）,寄存器中都为00H（8位）\r\n存储器都按字节编址，即一个存储单元8位\n");
            sw1.Close();
            fs2.Close();
            btnOneStep_Click(this, e);
            while (label_finish.Text != "执行完毕")
            {
                btnOneStep_Click(this, e);
            }
        }

        //清除按钮
        private void btnClear_Click(object sender, EventArgs e)
        {
            // 停止自动执行
            autoTimer.Stop();
            isAutoExecuting = false;
            // 调用现有的重置功能
            ResetData();
            // 清空指令相关控件
            listBoxAssemInst.Items.Clear();
            listBoxMachineInst.Items.Clear();
            listBoxInstMemory.Items.Clear();
            // 重置执行状态
            times = 0;
            timeso = 0;
            circle = 0;
            PC = 32;
            textBoxPC.Text = "0020";
            // 清空微指令显示
            textBoxMicroInst.Clear();
            // 清除完成提示
            label_finish.Text = " ";
            // 记录操作日志
            FileStream fs2 = new FileStream("测试分析.txt", FileMode.Append, FileAccess.Write);
            StreamWriter sw1 = new StreamWriter(fs2);
            sw1.WriteLine("清空所有指令和状态");
            sw1.Close();
            fs2.Close();
            btnAutoStart.Enabled = false;
            btnOneStep.Enabled = false;
            btnReset.Enabled = false;
            btnQuickStart.Enabled = false;
            btnClear.Enabled = false;
            modifiedMemory.Clear(); // 清空内存修改记录
        }
        //数据输出
        public void SaveData(int a)
        {
            if (a != 3) return;
            using (FileStream fs2 = new FileStream("测试分析.txt", FileMode.Append, FileAccess.Write))
            using (StreamWriter sw1 = new StreamWriter(fs2))
            {
                string FormatRegisterValue(string textBoxValue)
                {
                    int value = Convert.ToInt32(textBoxValue, 16);
                    return value < 256 ? value.ToString("X2") : value.ToString("X4");
                }
                sw1.Write($"//R0:{FormatRegisterValue(textBoxR0.Text)} ");
                sw1.Write($"R1:{FormatRegisterValue(textBoxR1.Text)}  ");
                sw1.Write($"R2:{FormatRegisterValue(textBoxR2.Text)}  ");
                sw1.Write($"R3:{FormatRegisterValue(textBoxR3.Text)}  ");
                sw1.Write($"R4:{FormatRegisterValue(textBoxR4.Text)}  ");
                sw1.Write($"R5:{FormatRegisterValue(textBoxR5.Text)}  ");
                sw1.Write($"R6:{FormatRegisterValue(textBoxR6.Text)}  ");
                sw1.Write($"R7:{FormatRegisterValue(textBoxR7.Text)}  ");
                sw1.Write($"PC:{textBoxPC.Text.PadLeft(4, '0')}\r\n");
                sw1.WriteLine();
            }
        }
        //FT微指令序列输出
        public String FT_MicroInst(string str1)
        {
            string FT = "FT:\r\nPC->BUS,BUS->MAR,READ\r\nCLEAR LA,1->C0,ADD,ALU->LT\r\n" + "LT->BUS,BUS->PC,WAIT\r\n" + "MDR->BUS,BUS->IR\r\n" + "n1->ST\r\n";
            if (str1 == "0000" || str1 == "1010" || str1 == "1001" || str1 == "0111" || str1 == "1000")
                FT = FT.Replace("1->ST", "1->ET");
            if (str1 == "0100" || str1 == "0110" || str1 == "0101")
                FT = FT.Replace("1->ST", "1->DT");
            return FT;
        }
        //ST微指令序列输出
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
                ST = "R0→BUS,BUS→MAR,READ,WAIT\r\nMDR→BUS,BUS→LA,1→DT\r\n";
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
                ST = "R0→BUS,BUS→MAR,READ,CLEAR LA\r\n1→C0,ADD,ALU→LT,LT→BUS,BUS→R0,WAIT\r\nMDR→BUS,BUS→SR,1→DT\r\n";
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
                ST = "R0→BUS,BUS→MAR,READ,CLEAR LA\r\n1→C0,ADD,ALU→LT,LT→BUS,BUS→R0,WAIT\r\nMDR→BUS,BUS→TEMP,1→ST,\r\n";
                ST += "TEMP→BUS,BUS→MAR,READ,WAIT\r\nMDR→BUS,BUS→DR,1→DT\r\n";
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
                ST = "PC→BUS,BUS→MAR,READ,CLEAR LA\r\n1→C0,ADD,ALU→LT,LT→BUS,BUS→PC,WAIT\r\nMDR→BUS,BUS→LA,1→ST,";
                ST += "R1→BUS,ADD,ALU→LT,LT→BUS,BUS→MAR,READ\r\nWAIT,MDR→BUS,BUS→LA,1→DT\r\n";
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

        //DT微指令序列输出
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
                DT = "R0→BUS,BUS→MAR,READ\r\nWAIT,MDR→BUS,BUS→LA,1→ET\r\n";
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
                DT = "R0→BUS,BUS→MAR,READ,CLEAR LA\r\n1→C0,ADD,ALU→LT,LT→BUS,BUS→R0,WAIT\r\nMDR→BUS,BUS→SR,1→ET\r\n";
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
                DT = "R0→BUS,BUS→MAR,READ,CLEAR LA\r\n1→C0,ADD,ALU→LT,LT→BUS,BUS→R0,WAIT\r\nMDR→BUS,BUS→TEMP,1→DT,";
                DT += "TEMP→BUS,BUS→MAR,READ,WAIT\r\nMDR→BUS,BUS→DR,1→ET\r\n";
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
                DT = "PC→BUS,BUS→MAR,READ,CLEAR LA\r\n1→C0,ADD,ALU→LT,LT→BUS,BUS→PC,WAIT\r\nMDR→BUS,BUS→LA,1→DT,";
                DT += "R1→BUS,ADD,ALU→LT,LT→BUS,BUS→MAR,READ\r\nWAIT,MDR→BUS,BUS→LA,1→ET\r\n";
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
        //ET微指令序列输出
        public string ET_MicroInst(string str1, string str5)
        {
            string ET = "";
            if (str1 == "0001")
                ET = "SR→BUS,ADD,ALU→LT,LT→BUS,BUS→MDR\r\nWRITE,WAIT,END\r\n";
            if (str1 == "0010")
                ET = "SR→BUS,SUB,ALU→LT,LT→BUS,BUS→MDR\r\nWRITE,WAIT,END\r\n";
            if (str1 == "0011")
                ET = "SR→BUS,MUL,ALU→LT,LT→BUS,BUS→MDR\r\nWRITE,WAIT,END\r\n";
            if (str1 == "0100")
                ET = "DR→BUS,CLEAR LA,1→C0\r\nADD,ALU→LT,LT→BUS,BUS→MDR\r\nWRITE,WAIT,END\r\n";
            if (str1 == "0101")
                ET = "DR→BUS,CLEAR LA,1→C0\r\nSUB,ALU→LT,LT→BUS,BUS→MDR\r\nWRITE,WAIT,END\r\n";
            if (str1 == "0110")
                ET = "DR→BUS,NEG,ALU→LT,LT→BUS,BUS→MDR,WRITE,WAIT,END\r\n";
            if (str1 == "0111")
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
            if (str1 == "1000")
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
            if (str1 == "1001" || str1 == "1111")
                ET = "SR→BUS,BUS→MDR,WRITE,WAIT,END\r\n";
            if (str1 == "1010" || str1 == "1110")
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
            if (str1 == "0000")
                ET = "END\r\n";
            return "ET:\r\n"+ET;
        }
        //汇编命令编译机器码函数
        private string AssemToMachineCode(string AssemInst)
        {
            string temp = AssemInst.ToUpper();
            string FinMacCode = null;
            string[] MachineCode = new string[5];
            string[] strArray = new string[3];
            strArray = temp.Split(new char[] { ' ', ',', '，' }); 
            string[] s2 = { "0000", "0001", "0010", "0011", "0100", "0101", "0110", "0111", "1000", "1010", "1110", "1001", "1111", "1101", "1110", "1111" };
            if (temp != null && strArray[0].ToUpper() != "NOP")    
            {                                                     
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
                if (strArray[1].IndexOf("R0") != -1)   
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
                {              
                    if (strArray[2].IndexOf("R0") != -1) 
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
                if (strArray.Length == 3)     
                {                             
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
                //操作码+目的操作数寻址方式+目的操作数+源数寻址方式+源操作数
                FinMacCode = MachineCode[0] + MachineCode[1]+ MachineCode[2] + MachineCode[4] + MachineCode[3];
                if (strArray[0].ToUpper() == "LD")
                {
                    //操作码+源数寻址方式+源操作数+001+目的操作数
                    FinMacCode = MachineCode[0]+ MachineCode[4]+ MachineCode[3] + " 001" + MachineCode[2];
                }
                if (strArray[0].ToUpper() == "JMP")
                {
                    MachineCode[4] = " 000";
                    MachineCode[3] = "000";
                    //操作码+源数寻址方式+源操作数+目的操作数寻址方式+目的操作数
                    FinMacCode = MachineCode[0]+ MachineCode[4] + MachineCode[3] + MachineCode[1] + MachineCode[2];
                }
                //LDI和LD的机器码为特殊格式
                if (strArray[0].ToUpper() == "LDI")    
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
                    FinMacCode = MachineCode[0] + ' ' + LDI_NUM + " 0" + MachineCode[2];
                }
                if (strArray[0].ToUpper() == "JC")    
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
                    //操作码+源操作寻址方式+源操作数+状态位
                    FinMacCode = MachineCode[0] + MachineCode[1] +MachineCode[2]+ LDI_NUM;
                }
            }
            // NOP
            if (strArray[0].ToUpper() == "NOP")
            {
                FinMacCode = "0000 0000 0000 0000";
            }
            return FinMacCode;
        }
        //ALU运算方法模拟
        private void ALU_Emulator(int i)
        {
            if (i > listBoxAssemInst.Items.Count - 1)
            {
                return;
            }
            X = PC;
            TextBox[] textBoxeR = new TextBox[] { textBoxR0, textBoxR1, textBoxR2, textBoxR3, textBoxR4, textBoxR5, textBoxR6, textBoxR7 };
            listBoxAssemInst.SelectedIndex = i;
            listBoxMachineInst.SelectedIndex = i;
            listBoxInstMemory.SelectedIndex = i;
            string MIStr = listBoxMachineInst.Items[i].ToString();
            MIStr = MIStr.Replace(" ", "");
            string[] MIStrArray = { MIStr.Substring(0, 4), MIStr.Substring(10, 3), MIStr.Substring(13, 3), MIStr.Substring(4, 3), MIStr.Substring(7, 3) };
            int results = 0;                                                  
            char[] psw = textBoxPSW.Text.ToCharArray();
            int v = psw[5] - 48;
            int c = psw[10] - 48;
            int n = psw[15] - 48;
            int z = psw[20] - 48;
            //非LDI/LD/NOP
            if (MIStrArray[0] != "1110" && MIStrArray[0] != "1001" && MIStrArray[0] != "0000") 
            {
                int s_index = Convert.ToInt32(MIStrArray[2], 2);              
                int s_num = Convert.ToInt32(textBoxeR[s_index].Text, 16); 
                int d_index = Convert.ToInt32(MIStrArray[4], 2);             
                int d_num = Convert.ToInt32(textBoxeR[d_index].Text, 16); 

                //ADD
                if (MIStrArray[0] == "0001")
                {
                    // 获取源操作数
                    int srcValue = 0;
                    if (MIStrArray[1] != "100") // 非变址寻址
                    {
                        var src = GetOperand(s_index, MIStrArray[1], textBoxeR, true);
                        srcValue = src.value;
                    }
                    else // 变址寻址
                    {
                        var srcAddr = Convert.ToInt32(DataMem[s_index], 2) + X;
                        srcValue = Convert.ToInt32(DataMem[srcAddr], 2);
                        PC += 2;
                        textBoxPC.Text = string.Format("{0:X4}", PC);
                    }

                    // 获取目的操作数
                    int dstValue = 0;
                    int dstAddr = -1;
                    if (MIStrArray[3] != "100") // 非变址寻址
                    {
                        var dst = GetOperand(d_index, MIStrArray[3], textBoxeR, false);
                        dstValue = dst.value;
                        dstAddr = dst.address;
                    }
                    else // 变址寻址
                    {
                        dstAddr = Convert.ToInt32(DataMem[d_index], 2) + X;
                        dstValue = Convert.ToInt32(DataMem[dstAddr], 2);
                        PC += 2;
                        textBoxPC.Text = string.Format("{0:X4}", PC);
                    }
                    // 加法
                    results = dstValue + srcValue;
                    // 存储结果
                    if (MIStrArray[3] == "000") // 寄存器直接寻址
                    {
                        DataMem[d_index] = DecToBin(results);
                        listBoxMemory.Items[d_index] = d_index.ToString("X4") + ":" + Convert.ToString(results & 0xFF, 2).PadLeft(8, '0');
                        textBoxeR[d_index].Text = string.Format("{0:X4}", results);
                        HighlightControl(textBoxeR[d_index]);
                        if (d_index < listBoxMemory.Items.Count)
                        {
                            listBoxMemory.SelectedIndex = d_index;
                        }
                        LogMemoryChange(d_index, results);
                    }
                    else // 其他寻址方式
                    {
                        DataMem[dstAddr] = DecToBin(results);
                        listBoxMemory.Items[dstAddr] = dstAddr.ToString("X4") + ":" + Convert.ToString(results & 0xFF, 2).PadLeft(8, '0');
                        if (dstAddr < 8)
                        {
                            textBoxeR[dstAddr].Text = string.Format("{0:X4}", results);
                            HighlightControl(textBoxeR[dstAddr]);
                        }
                        if (dstAddr < listBoxMemory.Items.Count)
                        {
                            listBoxMemory.SelectedIndex = dstAddr;
                        }
                        LogMemoryChange(dstAddr, results);
                    }
                    textBoxBUS.Text = string.Format("{0:X4}", results);

                    // 更新标志位
                    UpdatePSW(results, ref v, ref c, ref n, ref z);
                }
                //SUB
                else if (MIStrArray[0] == "0010")
                {
                    // 获取源操作数
                    int srcValue = 0;
                    if (MIStrArray[1] != "100")
                    {
                        var src = GetOperand(s_index, MIStrArray[1], textBoxeR, true);
                        srcValue = src.value;
                    }
                    else
                    {
                        var srcAddr = Convert.ToInt32(DataMem[s_index], 2) + X;
                        srcValue = Convert.ToInt32(DataMem[srcAddr], 2);
                        PC += 2;
                        textBoxPC.Text = string.Format("{0:X4}", PC);
                    }
                    // 获取目的操作数
                    int dstValue = 0;
                    int dstAddr = -1;
                    if (MIStrArray[3] != "100")
                    {
                        var dst = GetOperand(d_index, MIStrArray[3], textBoxeR, false);
                        dstValue = dst.value;
                        dstAddr = dst.address;
                    }
                    else
                    {
                        dstAddr = Convert.ToInt32(DataMem[d_index], 2) + X;
                        dstValue = Convert.ToInt32(DataMem[dstAddr], 2);
                        PC += 2;
                        textBoxPC.Text = string.Format("{0:X4}", PC);
                    }
                    // 减法
                    results = dstValue - srcValue;
                    if (MIStrArray[3] == "000")
                    {
                        DataMem[d_index] = DecToBin(results);
                        listBoxMemory.Items[d_index] = d_index.ToString("X4") + ":" + Convert.ToString(results & 0xFF, 2).PadLeft(8, '0');
                        textBoxeR[d_index].Text = string.Format("{0:X4}", results);
                        HighlightControl(textBoxeR[d_index]);
                        if (d_index < listBoxMemory.Items.Count)
                        {
                            listBoxMemory.SelectedIndex = d_index;
                        }
                        LogMemoryChange(d_index, results); 
                    }
                    else
                    {
                        DataMem[dstAddr] = DecToBin(results);
                        listBoxMemory.Items[dstAddr] = dstAddr.ToString("X4") + ":" + Convert.ToString(results & 0xFF, 2).PadLeft(8, '0');
                        if (dstAddr < 8)
                        {
                            textBoxeR[dstAddr].Text = string.Format("{0:X4}", results);
                            HighlightControl(textBoxeR[dstAddr]);
                        }
                        if (dstAddr < listBoxMemory.Items.Count)
                        {
                            listBoxMemory.SelectedIndex = dstAddr;
                        }
                        LogMemoryChange(dstAddr, results);
                    }
                    textBoxBUS.Text = string.Format("{0:X4}", results);
                    // 更新标志位
                    UpdatePSW(results, ref v, ref c, ref n, ref z);
                }
                //MUL
                else if (MIStrArray[0] == "0011")
                {
                    int srcValue = 0;
                    if (MIStrArray[1] != "100")
                    {
                        var src = GetOperand(s_index, MIStrArray[1], textBoxeR, true);
                        srcValue = src.value;
                    }
                    else
                    {
                        var srcAddr = Convert.ToInt32(DataMem[s_index], 2) + X;
                        srcValue = Convert.ToInt32(DataMem[srcAddr], 2);
                        PC += 2;
                        textBoxPC.Text = string.Format("{0:X4}", PC);
                    }
                    // 获取目的操作数
                    int dstValue = 0;
                    int dstAddr = -1;
                    if (MIStrArray[3] != "100")
                    {
                        var dst = GetOperand(d_index, MIStrArray[3], textBoxeR, false);
                        dstValue = dst.value;
                        dstAddr = dst.address;
                    }
                    else
                    {
                        dstAddr = Convert.ToInt32(DataMem[d_index], 2) + X;
                        dstValue = Convert.ToInt32(DataMem[dstAddr], 2);
                        PC += 2;
                        textBoxPC.Text = string.Format("{0:X4}", PC);
                    }
                    // 乘法
                    results = dstValue * srcValue;
                    if (MIStrArray[3] == "000")
                    {
                        DataMem[d_index] = DecToBin(results);
                        listBoxMemory.Items[d_index] = d_index.ToString("X4") + ":" + Convert.ToString(results & 0xFF, 2).PadLeft(8, '0');
                        textBoxeR[d_index].Text = string.Format("{0:X4}", results);
                        HighlightControl(textBoxeR[d_index]);
                        if (d_index < listBoxMemory.Items.Count)
                        {
                            listBoxMemory.SelectedIndex = d_index;
                        }
                        LogMemoryChange(d_index, results);
                    }
                    else
                    {
                        DataMem[dstAddr] = DecToBin(results);
                        listBoxMemory.Items[dstAddr] = dstAddr.ToString("X4") + ":" + Convert.ToString(results & 0xFF, 2).PadLeft(8, '0');
                        if (dstAddr < 8)
                        {
                            textBoxeR[dstAddr].Text = string.Format("{0:X4}", results);
                            HighlightControl(textBoxeR[dstAddr]);
                        }
                        if (dstAddr < listBoxMemory.Items.Count)
                        {
                            listBoxMemory.SelectedIndex = dstAddr;
                        }
                        LogMemoryChange(dstAddr, results);
                    }
                    textBoxBUS.Text = string.Format("{0:X4}", results);
                    // 更新标志位
                    z = results == 0 ? 1 : 0;
                    c = results > 255 ? 1 : 0;
                    if (c == 1) results -= 256;
                    SetPSW(v, c, n, z);
                }
                //MOV
                else if (MIStrArray[0] == "1010")
                {
                    if (MIStrArray[1] == "001")                    //源操作数 (R)
                    {
                        string mem_s_num;
                        int addr_dec = Convert.ToInt32(DataMem[s_index], 2);
                        mem_s_num = DataMem[addr_dec];
                        s_num = Convert.ToInt32(mem_s_num, 2);
                    }
                    else if (MIStrArray[1] == "010")                    //源操作数 (R)+
                    {
                        string mem_s_num;
                        int addr_dec = Convert.ToInt32(DataMem[s_index], 2);
                        mem_s_num = DataMem[addr_dec];
                        s_num = Convert.ToInt32(mem_s_num, 2);
                        listBoxMemory.Items[s_index] = s_index.ToString("X4") + ":" + String.Format("{0:X2}", Convert.ToInt32(DataMem[s_index], 2) + 1);
                        DataMem[s_index] = DecToBin(Convert.ToInt32(DataMem[s_index], 2) + 1);
                        textBoxeR[s_index].Text = string.Format("{0:X4}", Convert.ToInt32(textBoxeR[s_index].Text, 16) + 1);
                        HighlightControl(textBoxeR[s_index]);
                        if (s_index < listBoxMemory.Items.Count)
                        {
                            listBoxMemory.SelectedIndex = s_index;
                        }
                    }
                    else if (MIStrArray[1] == "011")                    //源操作数 @(R)+
                    {
                        string mem_s_num;
                        int addr_dec = Convert.ToInt32(DataMem[s_index], 2);
                        addr_dec = Convert.ToInt32(DataMem[Convert.ToInt32(DataMem[s_index], 2)], 2);
                        mem_s_num = DataMem[addr_dec];
                        s_num = Convert.ToInt32(mem_s_num, 2);//得到源操作数
                        listBoxMemory.Items[s_index] = s_index.ToString("X4") + ":" + String.Format("{0:X2}", Convert.ToInt32(DataMem[s_index], 2) + 1);
                        DataMem[s_index] = DecToBin(Convert.ToInt32(DataMem[s_index], 2) + 1);
                        textBoxeR[s_index].Text = string.Format("{0:X4}", Convert.ToInt32(textBoxeR[s_index].Text, 16) + 1);
                        HighlightControl(textBoxeR[s_index]);
                        if (s_index < listBoxMemory.Items.Count)
                        {
                            listBoxMemory.SelectedIndex = s_index;
                        }
                    }
                    else if (MIStrArray[1] == "100")                   //源操作数X(R)
                    {
                        string mem_s_num;
                        int addr_dec = Convert.ToInt32(DataMem[s_index], 2) + X;
                        mem_s_num = DataMem[addr_dec];
                        s_num = Convert.ToInt32(mem_s_num, 2);//得到源操作数
                        PC += 2;
                        textBoxPC.Text = string.Format("{0:X4}", PC);
                    }
                    if (MIStrArray[3] == "000")                        //目的操作数 R
                    {
                        DataMem[d_index] = DecToBin(s_num);
                        listBoxMemory.Items[d_index] = d_index.ToString("X4") + ":" + Convert.ToString(s_num & 0xFF, 2).PadLeft(8, '0');
                        textBoxeR[d_index].Text = string.Format("{0:X4}", s_num);
                        HighlightControl(textBoxeR[d_index]);
                        results = s_num;
                        textBoxBUS.Text = String.Format("{0:X4}", results);
                        if (d_index < listBoxMemory.Items.Count)
                        {
                            listBoxMemory.SelectedIndex = d_index;
                        }
                        LogMemoryChange(d_index, s_num);
                    }
                    else if (MIStrArray[3] == "001")                   //目的操作数(R)
                    {
                        int addr_dec = Convert.ToInt32(DataMem[d_index], 2);
                        DataMem[addr_dec] = Convert.ToString(s_num, 2);
                        listBoxMemory.Items[addr_dec] = addr_dec.ToString("X4") + ":" + Convert.ToString(s_num & 0xFF, 2).PadLeft(8, '0');
                        results = s_num;
                        textBoxMemUnit.Text = String.Format("{0:X2}", s_num);
                        HighlightControl(textBoxMemUnit);
                        textBoxBUS.Text = String.Format("{0:X4}", results);
                        if (addr_dec < listBoxMemory.Items.Count)
                        {
                            listBoxMemory.SelectedIndex = addr_dec;
                        }
                        LogMemoryChange(addr_dec, s_num);
                    }
                    else if (MIStrArray[3] == "010")                  //目的操作数(R)+
                    {
                        int addr_dec = Convert.ToInt32(DataMem[d_index], 2);
                        int newRValue = Convert.ToInt32(DataMem[d_index], 2) + 1;
                        DataMem[d_index] = DecToBin(newRValue);
                        textBoxeR[d_index].Text = string.Format("{0:X4}", newRValue);
                        HighlightControl(textBoxeR[d_index]);
                        listBoxMemory.Items[d_index] = d_index.ToString("X4") + ":" + String.Format("{0:X2}", Convert.ToInt32(DataMem[d_index], 2) + 1);
                        if (d_index < 256)
                        {
                            listBoxMemory.Items[d_index] = d_index.ToString("X4") + ":" + DecToBin(newRValue);
                        }
                        if (d_index < listBoxMemory.Items.Count)
                        {
                            listBoxMemory.SelectedIndex = d_index;
                        }
                        textBoxMemUnit.Text = String.Format("{0:X2}", s_num);
                        HighlightControl(textBoxMemUnit);
                        listBoxMemory.Items[addr_dec] = addr_dec.ToString("X4") + ":" + Convert.ToString(s_num & 0xFF, 2).PadLeft(8, '0');
                        if (addr_dec < 8)
                        {
                            textBoxeR[addr_dec].Text = String.Format("{0:X4}", s_num);
                            HighlightControl(textBoxeR[d_index]);
                        }
                        if (addr_dec < listBoxMemory.Items.Count)
                        {
                            listBoxMemory.SelectedIndex = addr_dec;
                        }
                        results = s_num;
                        textBoxBUS.Text = String.Format("{0:X4}", results);
                        LogMemoryChange(addr_dec, s_num);
                    }
                    else if (MIStrArray[3] == "011")                  //目的操作数@(R)+
                    {
                        int addr_dec = Convert.ToInt32(DataMem[d_index], 2);
                        addr_dec = Convert.ToInt32(DataMem[Convert.ToInt32(DataMem[d_index], 2)], 2);
                        DataMem[addr_dec] = Convert.ToString(s_num, 2);
                        results = s_num;
                        listBoxMemory.Items[d_index] = d_index.ToString("X4") + ":" + String.Format("{0:X2}", Convert.ToInt32(DataMem[d_index], 2) + 1);
                        DataMem[d_index] = DecToBin(Convert.ToInt32(DataMem[d_index], 2) + 1);
                        if (d_index < listBoxMemory.Items.Count)
                        {
                            listBoxMemory.SelectedIndex = d_index;
                        }
                        listBoxMemory.Items[addr_dec] = addr_dec.ToString("X4") + ":" + Convert.ToString(s_num & 0xFF, 2).PadLeft(8, '0');
                        if (addr_dec < listBoxMemory.Items.Count)
                        {
                            listBoxMemory.SelectedIndex = addr_dec;
                        }
                        textBoxeR[d_index].Text = string.Format("{0:X4}", Convert.ToInt32(textBoxeR[d_index].Text, 16) + 1);
                        HighlightControl(textBoxeR[d_index]);
                        textBoxMemUnit.Text = String.Format("{0:X2}", s_num);
                        HighlightControl(textBoxMemUnit);
                        if (addr_dec < 8)
                        {
                            textBoxeR[addr_dec].Text = String.Format("{0:X4}", s_num);
                            HighlightControl(textBoxeR[addr_dec]);
                        }
                        textBoxBUS.Text = String.Format("{0:X4}", results);
                        LogMemoryChange(addr_dec, s_num);
                    }
                    else if (MIStrArray[3] == "100")                  //目的操作数X(R)
                    {
                        int addr_dec = Convert.ToInt32(DataMem[d_index], 2) + X;
                        DataMem[addr_dec] = Convert.ToString(s_num, 2);
                        listBoxMemory.Items[addr_dec] = addr_dec.ToString("X4") + ":" + Convert.ToString(s_num & 0xFF, 2).PadLeft(8, '0');
                        results = s_num;
                        PC += 2;
                        textBoxPC.Text = string.Format("{0:X4}", PC);
                        textBoxMemUnit.Text = String.Format("{0:X2}", s_num);
                        HighlightControl(textBoxMemUnit);
                        if (addr_dec < 8)
                        {
                            textBoxeR[addr_dec].Text = String.Format("{0:X4}", s_num);
                            HighlightControl(textBoxeR[addr_dec]);
                        }
                        textBoxBUS.Text = String.Format("{0:X4}", results);
                        if (addr_dec < listBoxMemory.Items.Count)
                        {
                            listBoxMemory.SelectedIndex = addr_dec;
                        }
                        LogMemoryChange(addr_dec, s_num);
                    }
                    textBoxLT.Text = string.Format("{0:X4}", results);
                }
                //JMP
                else if (MIStrArray[0] == "0111")
                {
                    if (MIStrArray[1] == "000")
                    {
                        PC = Convert.ToInt32(s_num.ToString(), 10);
                        results = PC;
                        textBoxPC.Text = string.Format("{0:X4}", PC);
                        textBoxBUS.Text = String.Format("{0:X4}", PC);
                    }
                    else if (MIStrArray[1] == "001") //(R)
                    {
                        PC = Convert.ToInt32(DataMem[Convert.ToInt32(DataMem[s_index], 2)], 2);
                        results = PC;
                        textBoxPC.Text = string.Format("{0:X4}", PC);
                        textBoxBUS.Text = String.Format("{0:X4}", PC);
                    }
                    else if (MIStrArray[1] == "010") //(R)+
                    {
                        PC = Convert.ToInt32(DataMem[Convert.ToInt32(DataMem[s_index], 2)], 2);
                        textBoxPC.Text = string.Format("{0:X4}", PC);
                        textBoxBUS.Text = String.Format("{0:X4}", PC);
                        listBoxMemory.Items[s_index] = s_index.ToString("X4") + ":" + String.Format("{0:X2}", Convert.ToInt32(DataMem[s_index], 2) + 1);
                        DataMem[s_index] = DecToBin(Convert.ToInt32(DataMem[s_index], 2) + 1);
                        results = PC;
                        textBoxeR[s_index].Text = string.Format("{0:X2}", Convert.ToInt32(textBoxeR[s_index].Text, 16) + 1);
                        HighlightControl(textBoxeR[s_index]);
                        if (s_index < listBoxMemory.Items.Count)
                        {
                            listBoxMemory.SelectedIndex = s_index;
                        }
                    }
                    else if (MIStrArray[1] == "011") //@(R)+
                    {
                        PC = Convert.ToInt32(DataMem[Convert.ToInt32(DataMem[Convert.ToInt32(DataMem[s_index], 2)], 2)], 2);
                        textBoxPC.Text = string.Format("{0:X4}", PC);
                        textBoxBUS.Text = String.Format("{0:X4}", PC);
                        listBoxMemory.Items[s_index] = s_index.ToString("X4") + ":" + String.Format("{0:X2}", Convert.ToInt32(DataMem[s_index], 2) + 1);
                        DataMem[s_index] = DecToBin(Convert.ToInt32(DataMem[s_index], 2) + 1);
                        results = PC;
                        textBoxeR[s_index].Text = string.Format("{0:X2}", Convert.ToInt32(textBoxeR[s_index].Text, 16) + 1);
                        HighlightControl(textBoxeR[s_index]);
                        if (s_index < listBoxMemory.Items.Count)
                        {
                            listBoxMemory.SelectedIndex = s_index;
                        }
                    }
                    else if (MIStrArray[1] == "100") //X(R)
                    {
                        PC = Convert.ToInt32(DataMem[Convert.ToInt32(DataMem[s_index], 2) + X], 2);
                        textBoxPC.Text = string.Format("{0:X4}", PC);
                        textBoxBUS.Text = String.Format("{0:X4}", PC);
                        results = PC;
                    }
                }
                //JC
                else if (MIStrArray[0] == "1000")
                {
                    if (MIStrArray[2] == "010")     //N
                    {
                        if (n == 1)
                        {
                            PC = Convert.ToInt32(d_num.ToString(), 10);
                            results = PC;
                            textBoxPC.Text = string.Format("{0:X4}", PC);
                            textBoxBUS.Text = String.Format("{0:X4}", PC);
                        }
                        else
                        {
                            textBoxBUS.Text = "0000";
                        }
                    }
                    else if (MIStrArray[2] == "001") //Z
                    {
                        if (z == 1)
                        {
                            PC = Convert.ToInt32(d_num.ToString(), 10);
                            results = PC;
                            textBoxPC.Text = string.Format("{0:X4}", PC);
                            textBoxBUS.Text = String.Format("{0:X4}", PC);
                        }
                        else
                        {
                            textBoxBUS.Text = "0000";
                        }
                    }
                }
                //DEC
                if (MIStrArray[0] == "0101")
                {
                    int dstValue = 0;
                    int dstAddr = -1;

                    if (MIStrArray[3] != "100")
                    {
                        var dst = GetOperand(d_index, MIStrArray[3], textBoxeR, false);
                        dstValue = dst.value;
                        dstAddr = dst.address;
                    }
                    else
                    {
                        dstAddr = Convert.ToInt32(DataMem[d_index], 2) + X;
                        dstValue = Convert.ToInt32(DataMem[dstAddr], 2);
                        PC += 2;
                        textBoxPC.Text = string.Format("{0:X4}", PC);
                    }
                    results = dstValue - 1;
                    if (MIStrArray[3] == "000")
                    {
                        DataMem[d_index] = DecToBin(results);
                        listBoxMemory.Items[d_index] = d_index.ToString("X4") + ":" + Convert.ToString(results & 0xFF, 2).PadLeft(8, '0');
                        textBoxeR[d_index].Text = string.Format("{0:X4}", results);
                        HighlightControl(textBoxeR[d_index]);
                        if (d_index < listBoxMemory.Items.Count)
                        {
                            listBoxMemory.SelectedIndex = d_index;
                        }
                        LogMemoryChange(d_index, results);
                    }
                    else
                    {
                        DataMem[dstAddr] = DecToBin(results);
                        listBoxMemory.Items[dstAddr] = dstAddr.ToString("X4") + ":" + Convert.ToString(results & 0xFF, 2).PadLeft(8, '0');
                        if (dstAddr < 8)
                        {
                            textBoxeR[dstAddr].Text = string.Format("{0:X4}", results);
                            HighlightControl(textBoxeR[dstAddr]);
                        }
                        if (dstAddr < listBoxMemory.Items.Count)
                        {
                            listBoxMemory.SelectedIndex = dstAddr;
                        }
                        LogMemoryChange(dstAddr, results);
                    }
                    textBoxBUS.Text = string.Format("{0:X4}", results);
                    UpdatePSW(results, ref v, ref c, ref n, ref z);
                }
                //INC
                if (MIStrArray[0] == "0100")
                {
                    int dstValue = 0;
                    int dstAddr = -1;

                    if (MIStrArray[3] != "100")
                    {
                        var dst = GetOperand(d_index, MIStrArray[3], textBoxeR, false);
                        dstValue = dst.value;
                        dstAddr = dst.address;
                    }
                    else
                    {
                        dstAddr = Convert.ToInt32(DataMem[d_index], 2) + X;
                        dstValue = Convert.ToInt32(DataMem[dstAddr], 2);
                        PC += 2;
                        textBoxPC.Text = string.Format("{0:X4}", PC);
                    }
                    results = dstValue + 1;
                    // 存储结果
                    if (MIStrArray[3] == "000")
                    {
                        DataMem[d_index] = DecToBin(results);
                        listBoxMemory.Items[d_index] = d_index.ToString("X4") + ":" + Convert.ToString(results & 0xFF, 2).PadLeft(8, '0');
                        textBoxeR[d_index].Text = string.Format("{0:X4}", results);
                        HighlightControl(textBoxeR[d_index]);
                        if (d_index < listBoxMemory.Items.Count)
                        {
                            listBoxMemory.SelectedIndex = d_index;
                        }
                        LogMemoryChange(d_index, results);
                    }
                    else
                    {
                        DataMem[dstAddr] = DecToBin(results);
                        listBoxMemory.Items[dstAddr] = dstAddr.ToString("X4") + ":" + Convert.ToString(results & 0xFF, 2).PadLeft(8, '0');
                        if (dstAddr < 8)
                        {
                            textBoxeR[dstAddr].Text = string.Format("{0:X4}", results);
                            HighlightControl(textBoxeR[dstAddr]);
                        }
                        if (dstAddr < listBoxMemory.Items.Count)
                        {
                            listBoxMemory.SelectedIndex = dstAddr;
                        }
                        LogMemoryChange(dstAddr, results);
                    }
                    textBoxBUS.Text = string.Format("{0:X4}", results);
                    UpdatePSW(results, ref v, ref c, ref n, ref z);
                }
                //ST
                if (MIStrArray[0] == "1111")
                {
                    if (MIStrArray[1] == "000")
                    {
                        results = s_num;
                        int addr_dec_1 = Convert.ToInt32(DataMem[7], 2);
                        DataMem[addr_dec_1] = DecToBin(results);
                        listBoxMemory.Items[addr_dec_1] = addr_dec_1.ToString("X4") + ":" + Convert.ToString(results & 0xFF, 2).PadLeft(8, '0');
                        textBoxBUS.Text = String.Format("{0:X4}", results);
                        if (addr_dec_1 < listBoxMemory.Items.Count)
                        {
                            listBoxMemory.SelectedIndex = addr_dec_1;
                        }
                        LogMemoryChange(addr_dec_1, results);
                    }
                    else if (MIStrArray[1] == "001")  //ST (R)
                    {
                        string num2_Mem;
                        int addr_dec = Convert.ToInt32(DataMem[s_index], 2);
                        num2_Mem = DataMem[addr_dec];
                        d_num = Convert.ToInt32(num2_Mem, 2);
                        results = d_num;
                        int addr_dec_1 = Convert.ToInt32(DataMem[7], 2);
                        DataMem[addr_dec_1] = DecToBin(results);
                        listBoxMemory.Items[addr_dec_1] = addr_dec_1.ToString("X4") + ":" + Convert.ToString(results & 0xFF, 2).PadLeft(8, '0');
                        textBoxBUS.Text = String.Format("{0:X4}", results);
                        if (addr_dec_1 < listBoxMemory.Items.Count)
                        {
                            listBoxMemory.SelectedIndex = addr_dec_1;
                        }
                        LogMemoryChange(addr_dec_1, results);
                    }
                    else if (MIStrArray[1] == "010")  //ST (R)+
                    {
                        string num2_Mem;
                        int addr_dec = Convert.ToInt32(DataMem[s_index], 2);
                        num2_Mem = DataMem[addr_dec];
                        d_num = Convert.ToInt32(num2_Mem, 2);
                        results = d_num;
                        listBoxMemory.Items[d_index] = d_index.ToString("X4") + ":" + String.Format("{0:X2}", Convert.ToInt32(DataMem[d_index], 2) + 1);
                        DataMem[d_index] = DecToBin(Convert.ToInt32(DataMem[d_index], 2) + 1);
                        textBoxeR[d_index].Text = string.Format("{0:X4}", Convert.ToInt32(textBoxeR[d_index].Text, 16) + 1);
                        HighlightControl(textBoxeR[d_index]);
                        if (d_index < listBoxMemory.Items.Count)
                        {
                            listBoxMemory.SelectedIndex = d_index;
                        }
                        int adr_dec1 = Convert.ToInt32(DataMem[7], 2);
                        DataMem[adr_dec1] = DecToBin(results);
                        listBoxMemory.Items[adr_dec1] = adr_dec1.ToString("X4") + ":" + Convert.ToString(results & 0xFF, 2).PadLeft(8, '0');
                        textBoxBUS.Text = String.Format("{0:X4}", results);
                        if (adr_dec1 < listBoxMemory.Items.Count)
                        {
                            listBoxMemory.SelectedIndex = adr_dec1;
                        }
                        LogMemoryChange(adr_dec1, results);
                    }
                    else if (MIStrArray[1] == "011")   //ST @(R)+
                    {
                        string num2_Mem;
                        int addr_dec = Convert.ToInt32(DataMem[s_index], 2);
                        addr_dec = Convert.ToInt32(DataMem[addr_dec], 2);
                        num2_Mem = DataMem[addr_dec];
                        d_num = Convert.ToInt32(num2_Mem, 2);
                        results = d_num;
                        listBoxMemory.Items[d_index] = d_index.ToString("X4") + ":" + String.Format("{0:X2}", Convert.ToInt32(DataMem[d_index], 2) + 1);
                        DataMem[d_index] = DecToBin(Convert.ToInt32(DataMem[d_index], 2) + 1);
                        textBoxeR[d_index].Text = string.Format("{0:X4}", Convert.ToInt32(DataMem[d_index], 2));
                        HighlightControl(textBoxeR[d_index]);
                        if (d_index < listBoxMemory.Items.Count)
                        {
                            listBoxMemory.SelectedIndex = d_index;
                        }
                        int addr_dec_1 = Convert.ToInt32(DataMem[7], 2);
                        DataMem[addr_dec_1] = DecToBin(results);
                        listBoxMemory.Items[addr_dec_1] = addr_dec_1.ToString("X4") + ":" + Convert.ToString(results & 0xFF, 2).PadLeft(8, '0');
                        textBoxBUS.Text = String.Format("{0:X4}", results);
                        if (addr_dec_1 < listBoxMemory.Items.Count)
                        {
                            listBoxMemory.SelectedIndex = addr_dec_1;
                        }
                        LogMemoryChange(addr_dec_1, results);
                    }
                }
                textBoxMemUnit.Text = string.Format("{0:X2}", results);           //显示主存单元            
                HighlightControl(textBoxMemUnit);
            }
            //LDI
            if (MIStrArray[0] == "1110")
            {
                string MIStr1 = listBoxMachineInst.Items[i].ToString();
                string[] MIStrArray1 = { MIStr.Substring(0, 4), MIStr.Substring(12, 4), MIStr.Substring(4, 8) };
                int RD_index = Convert.ToInt32(MIStrArray1[1], 2);
                DataMem[RD_index] = MIStrArray1[2];
                textBoxeR[RD_index].Text = string.Format("{0:X4}", Convert.ToInt32(MIStrArray1[2], 2)).ToUpper();
                HighlightControl(textBoxeR[RD_index]);
                results = Convert.ToInt32(MIStrArray1[2], 2);
                textBoxMemUnit.Text = string.Format("{0:X2}", results);
                HighlightControl(textBoxMemUnit);
                textBoxBUS.Text = String.Format("{0:X4}", results);
                listBoxMemory.Items[RD_index] = RD_index.ToString("X4") + ":" + Convert.ToString(results & 0xFF, 2).PadLeft(8, '0');
                if (RD_index < listBoxMemory.Items.Count)
                {
                    listBoxMemory.SelectedIndex = RD_index;
                }
            }
            //LD
            else if (MIStrArray[0] == "1001")    //LD
            {
                int addr = Convert.ToInt32(DataMem[7], 2);   //把KKKKKKKK转成10进制→adr
                textBoxMemUnit.Text = string.Format("{0:X2}", Convert.ToInt32(DataMem[addr], 2));
                HighlightControl(textBoxMemUnit);
                textBoxeR[Convert.ToInt32(MIStrArray[2], 2)].Text = string.Format("{0:X4}", Convert.ToInt32(DataMem[addr], 2));
                HighlightControl(textBoxeR[Convert.ToInt32(MIStrArray[2], 2)]);
                textBoxBUS.Text = String.Format("{0:X4}", Convert.ToInt32(DataMem[addr], 2));
                DataMem[Convert.ToInt32(MIStrArray[2], 2)] = DecToBin(Convert.ToInt32(DataMem[addr], 2));
                listBoxMemory.Items[Convert.ToInt32(MIStrArray[2], 2)] = Convert.ToInt32(MIStrArray[2], 2).ToString("X4") + ":" + Convert.ToString(Convert.ToInt32(DataMem[addr], 2) & 0xFF, 2).PadLeft(8, '0');
                if (Convert.ToInt32(MIStrArray[2], 2) < listBoxMemory.Items.Count)
                {
                    listBoxMemory.SelectedIndex = Convert.ToInt32(MIStrArray[2], 2);
                }

            }
            if (MIStrArray[0] == "0001" || // ADD
                MIStrArray[0] == "0010" || // SUB
                MIStrArray[0] == "0011" || // MUL
                MIStrArray[0] == "0100" || // INC
                MIStrArray[0] == "0101" || // DEC
                MIStrArray[0] == "0110")   // NEG
            {
                textBoxLT.Text = string.Format("{0:X4}", results);
            }
        }
        //通用PSW状态刷新器
        private void SetPSW(int v, int c, int n, int z)
        {
            textBoxPSW.Text = "     " + v + "    " + c + "    " + n + "    " + z;
            HighlightControl(textBoxPSW);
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
            int addr = -1;
            if (addrMode == "000") // 寄存器直接
            {
                value = Convert.ToInt32(regTextBoxes[regIndex].Text, 16);
                addr = regIndex;
            }
            else if (addrMode == "001") // 寄存器间接 (R)
            {
                addr = Convert.ToInt32(DataMem[regIndex], 2);
                value = Convert.ToInt32(DataMem[addr], 2);
            }
            else if (addrMode == "010") // 寄存器间接自增 (R)+
            {
                addr = Convert.ToInt32(DataMem[regIndex], 2);
                value = Convert.ToInt32(DataMem[addr], 2);
                int newRValue = Convert.ToInt32(DataMem[regIndex], 2) + 1;
                DataMem[regIndex] = DecToBin(newRValue);
                regTextBoxes[regIndex].Text = string.Format("{0:X4}", newRValue);
                if (regIndex < 256)
                {
                    listBoxMemory.Items[regIndex] = regIndex.ToString("X4") + ":" + Convert.ToString(newRValue & 0xFF, 2).PadLeft(8, '0');
                }
                if (regIndex < listBoxMemory.Items.Count)
                {
                    listBoxMemory.SelectedIndex = regIndex;
                }
            }
            else if (addrMode == "011") // 双重间接自增 @(R)+
            {
                int ptrAddr = Convert.ToInt32(DataMem[regIndex], 2);
                addr = Convert.ToInt32(DataMem[ptrAddr], 2);
                value = Convert.ToInt32(DataMem[addr], 2);
                int newRValue = Convert.ToInt32(DataMem[regIndex], 2) + 1;
                DataMem[regIndex] = DecToBin(newRValue);
                regTextBoxes[regIndex].Text = string.Format("{0:X4}", newRValue);
                if (regIndex < 256)
                {
                    listBoxMemory.Items[regIndex] = regIndex.ToString("X4") + ":" + Convert.ToString(newRValue & 0xFF, 2).PadLeft(8, '0');
                }
                if (regIndex < listBoxMemory.Items.Count)
                {
                    listBoxMemory.SelectedIndex = regIndex;
                }
            }
            else if (addrMode == "100") // 变址 X(R)
            {
                addr = Convert.ToInt32(DataMem[regIndex], 2) + X;
                value = Convert.ToInt32(DataMem[addr], 2);
                PC += 2;
                textBoxPC.Text = string.Format("{0:X4}", PC);
            }
            if (addrMode == "010" || addrMode == "011")
            {
                textBoxLT.Text = regTextBoxes[regIndex].Text; // 自增值->LT
            }
            if (addrMode == "001" || addrMode == "100")
            {
                textBoxLA.Text = string.Format("{0:X4}", addr); // 地址->LA
            }
            return (value, addr);
        }
        //十进制转二进制
        public string DecToBin(int decimalNum)
        {
            string binaryNum = Convert.ToString(decimalNum & 0xFF, 2); 
            return binaryNum.PadLeft(8, '0'); 
        }
        // 指令有效性检验函数
        private bool IsInstructionValid(string instruction)
        {
            // 分割指令字符串获取操作码
            string[] parts = instruction.Split(new char[] { ' ', ',', '，' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 0) return false;

            string opcode = parts[0].ToUpper();
            return op_name.Contains(opcode);
        }
        // 在类级别添加字典跟踪每个控件的取消标记
        private readonly Dictionary<Control, CancellationTokenSource> highlightTokens =new Dictionary<Control, CancellationTokenSource>();
        //多线程高亮显示函数
        private async void HighlightControl(Control control)
        {
            if (control == null || control.IsDisposed)
                return;
            // 查找对应的同步控件（新添加的8个文本框）
            Control syncControl = null;
            if (control == textBoxLT) syncControl = textBoxLT2;
            else if (control == textBoxLA) syncControl = textBoxLA2;
            else if (control == textBoxBUS) syncControl = textBoxBUS2;
            else if (control == textBoxSR) syncControl = textBoxSR2;
            else if (control == textBoxDR) syncControl = textBoxDR2;
            else if (control == textBoxTEMP) syncControl = textBoxTEMP2;
            else if (control == textBoxPC) syncControl = textBoxPC2;
            else if (control == textBoxIR) syncControl = textBoxIR2;
            else if (control == textBoxMAR) syncControl = textBoxMAR2;
            else if (control == textBoxMDR) syncControl = textBoxMDR2;
            // 创建需要高亮的控件列表（包含原始控件和同步控件）
            List<Control> controlsToHighlight = new List<Control> { control };
            if (syncControl != null) controlsToHighlight.Add(syncControl);
            // 为每个控件创建独立的高亮任务
            foreach (var ctrl in controlsToHighlight)
            {
                if (ctrl == null || ctrl.IsDisposed)
                    continue;
                // 取消该控件之前的未完成高亮任务
                if (highlightTokens.TryGetValue(ctrl, out var existingCts))
                {
                    existingCts.Cancel();
                    highlightTokens.Remove(ctrl);
                }
                var cts = new CancellationTokenSource();
                highlightTokens[ctrl] = cts;
                Color originalColor = ctrl.BackColor;
                try
                {
                    if (control.Text != "0000")
                    {
                        // 确保在UI线程更新
                        if (ctrl.InvokeRequired)
                        {
                            ctrl.Invoke((Action)(() => ctrl.BackColor = Color.SkyBlue));
                        }
                        else
                        {
                            ctrl.BackColor = Color.SkyBlue;
                        }
                    }
                    // 异步等待时允许取消
                    await Task.Delay(150, cts.Token).ConfigureAwait(true);
                    if (cts.IsCancellationRequested || ctrl.IsDisposed)
                        return;
                    // 恢复颜色（确保在UI线程）
                    if (ctrl.InvokeRequired)
                    {
                        ctrl.Invoke((Action)(() => ctrl.BackColor = originalColor));
                    }
                    else
                    {
                        ctrl.BackColor = originalColor;
                    }
                }
                catch (TaskCanceledException)
                {
                    // 任务被取消是正常情况
                }
                catch (Exception ex) when (ex is ObjectDisposedException || ex is InvalidOperationException)
                {
                    // 安全忽略控件已释放的异常
                }
                finally
                {
                    // 清理资源
                    if (highlightTokens.ContainsKey(ctrl))
                        highlightTokens.Remove(ctrl);
                    cts.Dispose();
                }
            }
        }
        private Dictionary<int, int> modifiedMemory = new Dictionary<int, int>(); // 记录被修改的内存地址和值
        private void LogMemoryChange(int address, int value)
        {
            if (address <= 7) return; // 跳过寄存器映射地址

            string hexAddress = address.ToString("X4");
            string hexValue = (value & 0xFF).ToString("X2"); // 确保只取低8位

            using (FileStream fs = new FileStream("测试分析.txt", FileMode.Append, FileAccess.Write))
            using (StreamWriter sw = new StreamWriter(fs))
            {
                sw.Write($"//内存:{hexAddress}:{hexValue} ");
                sw.WriteLine();
            }
            // 记录到字典（只记录8位值）
            int byteValue = value & 0xFF;
            if (modifiedMemory.ContainsKey(address))
            {
                modifiedMemory[address] = byteValue;
            }
            else
            {
                modifiedMemory.Add(address, byteValue);
            }
        }
    }
}
