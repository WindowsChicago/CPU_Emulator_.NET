namespace CPU_Emulator
{
    partial class Form1
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.lzlabel_finish = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.textBoxMemUnit = new System.Windows.Forms.TextBox();
            this.textBox_SR = new System.Windows.Forms.TextBox();
            this.textBox_PC = new System.Windows.Forms.TextBox();
            this.textBox_R7 = new System.Windows.Forms.TextBox();
            this.textBox_R6 = new System.Windows.Forms.TextBox();
            this.textBox_R5 = new System.Windows.Forms.TextBox();
            this.textBox_R3 = new System.Windows.Forms.TextBox();
            this.textBox_R4 = new System.Windows.Forms.TextBox();
            this.textBox_R2 = new System.Windows.Forms.TextBox();
            this.textBox_R1 = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.textBox_R0 = new System.Windows.Forms.TextBox();
            this.listBoxInstCycle = new System.Windows.Forms.ListBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.listBoxMachineInst = new System.Windows.Forms.ListBox();
            this.listBoxAssemInst = new System.Windows.Forms.ListBox();
            this.btnOpenFile = new System.Windows.Forms.Button();
            this.btnAutoStart = new System.Windows.Forms.Button();
            this.btnOneStep = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.groupBoxGenericRegister = new System.Windows.Forms.GroupBox();
            this.groupBoxOtherRegister = new System.Windows.Forms.GroupBox();
            this.textBox_TEMP = new System.Windows.Forms.TextBox();
            this.label28 = new System.Windows.Forms.Label();
            this.textBox_LT = new System.Windows.Forms.TextBox();
            this.textBox_LA = new System.Windows.Forms.TextBox();
            this.label26 = new System.Windows.Forms.Label();
            this.label27 = new System.Windows.Forms.Label();
            this.textBox_DR = new System.Windows.Forms.TextBox();
            this.label22 = new System.Windows.Forms.Label();
            this.textBox_PSW = new System.Windows.Forms.TextBox();
            this.label21 = new System.Windows.Forms.Label();
            this.textBox_IR = new System.Windows.Forms.TextBox();
            this.textBox_MDR = new System.Windows.Forms.TextBox();
            this.textBox_MAR = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.textBox_BUS = new System.Windows.Forms.TextBox();
            this.label19 = new System.Windows.Forms.Label();
            this.label20 = new System.Windows.Forms.Label();
            this.label23 = new System.Windows.Forms.Label();
            this.label24 = new System.Windows.Forms.Label();
            this.listBoxMemory = new System.Windows.Forms.ListBox();
            this.label15 = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.label25 = new System.Windows.Forms.Label();
            this.textBoxManualExe = new System.Windows.Forms.TextBox();
            this.btnManualExe = new System.Windows.Forms.Button();
            this.label13 = new System.Windows.Forms.Label();
            this.listBoxInstMemory = new System.Windows.Forms.ListBox();
            this.textBoxMicroInst = new System.Windows.Forms.TextBox();
            this.btnQuickStart = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.groupBoxGenericRegister.SuspendLayout();
            this.groupBoxOtherRegister.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // lzlabel_finish
            // 
            this.lzlabel_finish.AutoSize = true;
            this.lzlabel_finish.Font = new System.Drawing.Font("宋体", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lzlabel_finish.ForeColor = System.Drawing.SystemColors.MenuHighlight;
            this.lzlabel_finish.Location = new System.Drawing.Point(219, 756);
            this.lzlabel_finish.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lzlabel_finish.Name = "lzlabel_finish";
            this.lzlabel_finish.Size = new System.Drawing.Size(0, 25);
            this.lzlabel_finish.TabIndex = 44;
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Font = new System.Drawing.Font("宋体", 12F);
            this.label18.Location = new System.Drawing.Point(951, 332);
            this.label18.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(129, 20);
            this.label18.TabIndex = 42;
            this.label18.Text = "主存单元操作";
            // 
            // textBoxMemUnit
            // 
            this.textBoxMemUnit.BackColor = System.Drawing.Color.White;
            this.textBoxMemUnit.Font = new System.Drawing.Font("微软雅黑", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.textBoxMemUnit.Location = new System.Drawing.Point(943, 355);
            this.textBoxMemUnit.Margin = new System.Windows.Forms.Padding(4);
            this.textBoxMemUnit.Multiline = true;
            this.textBoxMemUnit.Name = "textBoxMemUnit";
            this.textBoxMemUnit.ReadOnly = true;
            this.textBoxMemUnit.Size = new System.Drawing.Size(152, 43);
            this.textBoxMemUnit.TabIndex = 41;
            // 
            // textBox_SR
            // 
            this.textBox_SR.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.textBox_SR.Location = new System.Drawing.Point(63, 70);
            this.textBox_SR.Margin = new System.Windows.Forms.Padding(4);
            this.textBox_SR.Name = "textBox_SR";
            this.textBox_SR.ReadOnly = true;
            this.textBox_SR.Size = new System.Drawing.Size(65, 25);
            this.textBox_SR.TabIndex = 28;
            this.textBox_SR.Text = "0000";
            // 
            // textBox_PC
            // 
            this.textBox_PC.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.textBox_PC.Location = new System.Drawing.Point(74, 206);
            this.textBox_PC.Margin = new System.Windows.Forms.Padding(4);
            this.textBox_PC.Name = "textBox_PC";
            this.textBox_PC.ReadOnly = true;
            this.textBox_PC.Size = new System.Drawing.Size(79, 25);
            this.textBox_PC.TabIndex = 21;
            this.textBox_PC.Text = "0000";
            // 
            // textBox_R7
            // 
            this.textBox_R7.Font = new System.Drawing.Font("宋体", 12F);
            this.textBox_R7.Location = new System.Drawing.Point(174, 215);
            this.textBox_R7.Margin = new System.Windows.Forms.Padding(4);
            this.textBox_R7.Multiline = true;
            this.textBox_R7.Name = "textBox_R7";
            this.textBox_R7.ReadOnly = true;
            this.textBox_R7.Size = new System.Drawing.Size(65, 30);
            this.textBox_R7.TabIndex = 15;
            this.textBox_R7.Text = "0000";
            this.textBox_R7.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // textBox_R6
            // 
            this.textBox_R6.Font = new System.Drawing.Font("宋体", 12F);
            this.textBox_R6.Location = new System.Drawing.Point(49, 215);
            this.textBox_R6.Margin = new System.Windows.Forms.Padding(4);
            this.textBox_R6.Multiline = true;
            this.textBox_R6.Name = "textBox_R6";
            this.textBox_R6.ReadOnly = true;
            this.textBox_R6.Size = new System.Drawing.Size(65, 30);
            this.textBox_R6.TabIndex = 14;
            this.textBox_R6.Text = "0000";
            this.textBox_R6.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // textBox_R5
            // 
            this.textBox_R5.Font = new System.Drawing.Font("宋体", 12F);
            this.textBox_R5.Location = new System.Drawing.Point(174, 154);
            this.textBox_R5.Margin = new System.Windows.Forms.Padding(4);
            this.textBox_R5.Multiline = true;
            this.textBox_R5.Name = "textBox_R5";
            this.textBox_R5.ReadOnly = true;
            this.textBox_R5.Size = new System.Drawing.Size(65, 30);
            this.textBox_R5.TabIndex = 13;
            this.textBox_R5.Text = "0000";
            this.textBox_R5.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // textBox_R3
            // 
            this.textBox_R3.Font = new System.Drawing.Font("宋体", 12F);
            this.textBox_R3.Location = new System.Drawing.Point(174, 89);
            this.textBox_R3.Margin = new System.Windows.Forms.Padding(4);
            this.textBox_R3.Multiline = true;
            this.textBox_R3.Name = "textBox_R3";
            this.textBox_R3.ReadOnly = true;
            this.textBox_R3.Size = new System.Drawing.Size(65, 30);
            this.textBox_R3.TabIndex = 12;
            this.textBox_R3.Text = "0000";
            this.textBox_R3.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // textBox_R4
            // 
            this.textBox_R4.Font = new System.Drawing.Font("宋体", 12F);
            this.textBox_R4.Location = new System.Drawing.Point(49, 154);
            this.textBox_R4.Margin = new System.Windows.Forms.Padding(4);
            this.textBox_R4.Multiline = true;
            this.textBox_R4.Name = "textBox_R4";
            this.textBox_R4.ReadOnly = true;
            this.textBox_R4.Size = new System.Drawing.Size(65, 30);
            this.textBox_R4.TabIndex = 11;
            this.textBox_R4.Text = "0000";
            this.textBox_R4.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // textBox_R2
            // 
            this.textBox_R2.Font = new System.Drawing.Font("宋体", 12F);
            this.textBox_R2.Location = new System.Drawing.Point(49, 89);
            this.textBox_R2.Margin = new System.Windows.Forms.Padding(4);
            this.textBox_R2.Multiline = true;
            this.textBox_R2.Name = "textBox_R2";
            this.textBox_R2.ReadOnly = true;
            this.textBox_R2.Size = new System.Drawing.Size(65, 30);
            this.textBox_R2.TabIndex = 10;
            this.textBox_R2.Text = "0000";
            this.textBox_R2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // textBox_R1
            // 
            this.textBox_R1.Font = new System.Drawing.Font("宋体", 12F);
            this.textBox_R1.Location = new System.Drawing.Point(174, 30);
            this.textBox_R1.Margin = new System.Windows.Forms.Padding(4);
            this.textBox_R1.Multiline = true;
            this.textBox_R1.Name = "textBox_R1";
            this.textBox_R1.ReadOnly = true;
            this.textBox_R1.Size = new System.Drawing.Size(65, 30);
            this.textBox_R1.TabIndex = 9;
            this.textBox_R1.Text = "0000";
            this.textBox_R1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("宋体", 12F);
            this.label11.Location = new System.Drawing.Point(134, 219);
            this.label11.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(29, 20);
            this.label11.TabIndex = 8;
            this.label11.Text = "R7";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("宋体", 12F);
            this.label10.Location = new System.Drawing.Point(12, 220);
            this.label10.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(29, 20);
            this.label10.TabIndex = 7;
            this.label10.Text = "R6";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("宋体", 12F);
            this.label9.Location = new System.Drawing.Point(134, 154);
            this.label9.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(29, 20);
            this.label9.TabIndex = 6;
            this.label9.Text = "R5";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("宋体", 12F);
            this.label8.Location = new System.Drawing.Point(12, 154);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(29, 20);
            this.label8.TabIndex = 5;
            this.label8.Text = "R4";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("宋体", 12F);
            this.label7.Location = new System.Drawing.Point(134, 93);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(29, 20);
            this.label7.TabIndex = 4;
            this.label7.Text = "R3";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("宋体", 12F);
            this.label6.Location = new System.Drawing.Point(12, 94);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(29, 20);
            this.label6.TabIndex = 3;
            this.label6.Text = "R2";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("宋体", 12F);
            this.label5.Location = new System.Drawing.Point(134, 30);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(29, 20);
            this.label5.TabIndex = 2;
            this.label5.Text = "R1";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("宋体", 12F);
            this.label4.Location = new System.Drawing.Point(12, 31);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(29, 20);
            this.label4.TabIndex = 1;
            this.label4.Text = "R0";
            // 
            // textBox_R0
            // 
            this.textBox_R0.Font = new System.Drawing.Font("宋体", 12F);
            this.textBox_R0.Location = new System.Drawing.Point(49, 29);
            this.textBox_R0.Margin = new System.Windows.Forms.Padding(4);
            this.textBox_R0.Multiline = true;
            this.textBox_R0.Name = "textBox_R0";
            this.textBox_R0.ReadOnly = true;
            this.textBox_R0.Size = new System.Drawing.Size(65, 30);
            this.textBox_R0.TabIndex = 0;
            this.textBox_R0.Text = "0000";
            this.textBox_R0.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // listBoxInstCycle
            // 
            this.listBoxInstCycle.Font = new System.Drawing.Font("宋体", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.listBoxInstCycle.FormattingEnabled = true;
            this.listBoxInstCycle.ItemHeight = 27;
            this.listBoxInstCycle.Items.AddRange(new object[] {
            "FT",
            "ST",
            "DT",
            "ET"});
            this.listBoxInstCycle.Location = new System.Drawing.Point(966, 437);
            this.listBoxInstCycle.Margin = new System.Windows.Forms.Padding(4);
            this.listBoxInstCycle.Name = "listBoxInstCycle";
            this.listBoxInstCycle.Size = new System.Drawing.Size(94, 139);
            this.listBoxInstCycle.TabIndex = 36;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("宋体", 12F);
            this.label3.ForeColor = System.Drawing.SystemColors.MenuText;
            this.label3.Location = new System.Drawing.Point(962, 413);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(89, 20);
            this.label3.TabIndex = 35;
            this.label3.Text = "指令周期";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("宋体", 12F);
            this.label2.ForeColor = System.Drawing.SystemColors.MenuText;
            this.label2.Location = new System.Drawing.Point(614, 34);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(89, 20);
            this.label2.TabIndex = 34;
            this.label2.Text = "机器指令";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("宋体", 12F);
            this.label1.ForeColor = System.Drawing.SystemColors.MenuText;
            this.label1.Location = new System.Drawing.Point(361, 36);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(89, 20);
            this.label1.TabIndex = 33;
            this.label1.Text = "汇编指令";
            // 
            // listBoxMachineInst
            // 
            this.listBoxMachineInst.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.listBoxMachineInst.Font = new System.Drawing.Font("宋体", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.listBoxMachineInst.FormattingEnabled = true;
            this.listBoxMachineInst.ItemHeight = 18;
            this.listBoxMachineInst.Location = new System.Drawing.Point(607, 75);
            this.listBoxMachineInst.Margin = new System.Windows.Forms.Padding(4);
            this.listBoxMachineInst.Name = "listBoxMachineInst";
            this.listBoxMachineInst.Size = new System.Drawing.Size(220, 236);
            this.listBoxMachineInst.TabIndex = 32;
            this.listBoxMachineInst.SelectedIndexChanged += new System.EventHandler(this.listBoxMachineInst_SelectedIndexChanged);
            // 
            // listBoxAssemInst
            // 
            this.listBoxAssemInst.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.listBoxAssemInst.Font = new System.Drawing.Font("宋体", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.listBoxAssemInst.FormattingEnabled = true;
            this.listBoxAssemInst.ItemHeight = 18;
            this.listBoxAssemInst.Location = new System.Drawing.Point(362, 75);
            this.listBoxAssemInst.Margin = new System.Windows.Forms.Padding(4);
            this.listBoxAssemInst.Name = "listBoxAssemInst";
            this.listBoxAssemInst.Size = new System.Drawing.Size(220, 236);
            this.listBoxAssemInst.TabIndex = 30;
            this.listBoxAssemInst.SelectedIndexChanged += new System.EventHandler(this.listBoxAssemInst_SelectedIndexChanged);
            // 
            // btnOpenFile
            // 
            this.btnOpenFile.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.btnOpenFile.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnOpenFile.Font = new System.Drawing.Font("宋体", 12F);
            this.btnOpenFile.Location = new System.Drawing.Point(331, 745);
            this.btnOpenFile.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnOpenFile.Name = "btnOpenFile";
            this.btnOpenFile.Size = new System.Drawing.Size(132, 55);
            this.btnOpenFile.TabIndex = 0;
            this.btnOpenFile.Text = "导入文件";
            this.btnOpenFile.UseVisualStyleBackColor = false;
            this.btnOpenFile.Click += new System.EventHandler(this.btnOpenFile_Click);
            // 
            // btnAutoStart
            // 
            this.btnAutoStart.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.btnAutoStart.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnAutoStart.Font = new System.Drawing.Font("宋体", 12F);
            this.btnAutoStart.Location = new System.Drawing.Point(496, 745);
            this.btnAutoStart.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnAutoStart.Name = "btnAutoStart";
            this.btnAutoStart.Size = new System.Drawing.Size(132, 55);
            this.btnAutoStart.TabIndex = 1;
            this.btnAutoStart.Text = "自律执行";
            this.btnAutoStart.UseVisualStyleBackColor = false;
            this.btnAutoStart.Click += new System.EventHandler(this.btnAutoStart_Click);
            // 
            // btnOneStep
            // 
            this.btnOneStep.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.btnOneStep.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnOneStep.Font = new System.Drawing.Font("宋体", 12F);
            this.btnOneStep.Location = new System.Drawing.Point(651, 745);
            this.btnOneStep.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnOneStep.Name = "btnOneStep";
            this.btnOneStep.Size = new System.Drawing.Size(132, 55);
            this.btnOneStep.TabIndex = 2;
            this.btnOneStep.Text = "单步执行";
            this.btnOneStep.UseVisualStyleBackColor = false;
            this.btnOneStep.Click += new System.EventHandler(this.btnOneStep_Click);
            // 
            // btnReset
            // 
            this.btnReset.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.btnReset.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnReset.Font = new System.Drawing.Font("宋体", 12F);
            this.btnReset.Location = new System.Drawing.Point(820, 745);
            this.btnReset.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(131, 55);
            this.btnReset.TabIndex = 3;
            this.btnReset.Text = "重    置";
            this.btnReset.UseVisualStyleBackColor = false;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // groupBoxGenericRegister
            // 
            this.groupBoxGenericRegister.Controls.Add(this.textBox_R3);
            this.groupBoxGenericRegister.Controls.Add(this.textBox_R0);
            this.groupBoxGenericRegister.Controls.Add(this.label5);
            this.groupBoxGenericRegister.Controls.Add(this.textBox_R2);
            this.groupBoxGenericRegister.Controls.Add(this.label6);
            this.groupBoxGenericRegister.Controls.Add(this.textBox_R7);
            this.groupBoxGenericRegister.Controls.Add(this.label4);
            this.groupBoxGenericRegister.Controls.Add(this.textBox_R6);
            this.groupBoxGenericRegister.Controls.Add(this.textBox_R1);
            this.groupBoxGenericRegister.Controls.Add(this.textBox_R5);
            this.groupBoxGenericRegister.Controls.Add(this.label7);
            this.groupBoxGenericRegister.Controls.Add(this.label11);
            this.groupBoxGenericRegister.Controls.Add(this.textBox_R4);
            this.groupBoxGenericRegister.Controls.Add(this.label10);
            this.groupBoxGenericRegister.Controls.Add(this.label8);
            this.groupBoxGenericRegister.Controls.Add(this.label9);
            this.groupBoxGenericRegister.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.groupBoxGenericRegister.Location = new System.Drawing.Point(12, 11);
            this.groupBoxGenericRegister.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBoxGenericRegister.Name = "groupBoxGenericRegister";
            this.groupBoxGenericRegister.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBoxGenericRegister.Size = new System.Drawing.Size(260, 255);
            this.groupBoxGenericRegister.TabIndex = 47;
            this.groupBoxGenericRegister.TabStop = false;
            this.groupBoxGenericRegister.Text = "通用寄存器组";
            // 
            // groupBoxOtherRegister
            // 
            this.groupBoxOtherRegister.Controls.Add(this.textBox_TEMP);
            this.groupBoxOtherRegister.Controls.Add(this.label28);
            this.groupBoxOtherRegister.Controls.Add(this.textBox_LT);
            this.groupBoxOtherRegister.Controls.Add(this.textBox_LA);
            this.groupBoxOtherRegister.Controls.Add(this.label26);
            this.groupBoxOtherRegister.Controls.Add(this.label27);
            this.groupBoxOtherRegister.Controls.Add(this.textBox_DR);
            this.groupBoxOtherRegister.Controls.Add(this.label22);
            this.groupBoxOtherRegister.Controls.Add(this.textBox_PSW);
            this.groupBoxOtherRegister.Controls.Add(this.textBox_PC);
            this.groupBoxOtherRegister.Controls.Add(this.textBox_SR);
            this.groupBoxOtherRegister.Controls.Add(this.label21);
            this.groupBoxOtherRegister.Controls.Add(this.textBox_IR);
            this.groupBoxOtherRegister.Controls.Add(this.textBox_MDR);
            this.groupBoxOtherRegister.Controls.Add(this.textBox_MAR);
            this.groupBoxOtherRegister.Controls.Add(this.label12);
            this.groupBoxOtherRegister.Controls.Add(this.label16);
            this.groupBoxOtherRegister.Controls.Add(this.label14);
            this.groupBoxOtherRegister.Controls.Add(this.textBox_BUS);
            this.groupBoxOtherRegister.Controls.Add(this.label19);
            this.groupBoxOtherRegister.Controls.Add(this.label20);
            this.groupBoxOtherRegister.Controls.Add(this.label23);
            this.groupBoxOtherRegister.Controls.Add(this.label24);
            this.groupBoxOtherRegister.Location = new System.Drawing.Point(12, 285);
            this.groupBoxOtherRegister.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBoxOtherRegister.Name = "groupBoxOtherRegister";
            this.groupBoxOtherRegister.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBoxOtherRegister.Size = new System.Drawing.Size(361, 381);
            this.groupBoxOtherRegister.TabIndex = 48;
            this.groupBoxOtherRegister.TabStop = false;
            this.groupBoxOtherRegister.Text = "其他寄存器";
            // 
            // textBox_TEMP
            // 
            this.textBox_TEMP.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.textBox_TEMP.Location = new System.Drawing.Point(167, 157);
            this.textBox_TEMP.Margin = new System.Windows.Forms.Padding(4);
            this.textBox_TEMP.Name = "textBox_TEMP";
            this.textBox_TEMP.ReadOnly = true;
            this.textBox_TEMP.Size = new System.Drawing.Size(79, 25);
            this.textBox_TEMP.TabIndex = 42;
            this.textBox_TEMP.Text = "0000";
            // 
            // label28
            // 
            this.label28.AutoSize = true;
            this.label28.Font = new System.Drawing.Font("宋体", 12F);
            this.label28.Location = new System.Drawing.Point(111, 157);
            this.label28.Name = "label28";
            this.label28.Size = new System.Drawing.Size(49, 20);
            this.label28.TabIndex = 41;
            this.label28.Text = "TEMP";
            // 
            // textBox_LT
            // 
            this.textBox_LT.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.textBox_LT.Location = new System.Drawing.Point(214, 118);
            this.textBox_LT.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox_LT.Multiline = true;
            this.textBox_LT.Name = "textBox_LT";
            this.textBox_LT.Size = new System.Drawing.Size(79, 25);
            this.textBox_LT.TabIndex = 40;
            this.textBox_LT.Text = "0000";
            // 
            // textBox_LA
            // 
            this.textBox_LA.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.textBox_LA.Location = new System.Drawing.Point(65, 117);
            this.textBox_LA.Margin = new System.Windows.Forms.Padding(4);
            this.textBox_LA.Name = "textBox_LA";
            this.textBox_LA.ReadOnly = true;
            this.textBox_LA.Size = new System.Drawing.Size(65, 25);
            this.textBox_LA.TabIndex = 39;
            this.textBox_LA.Text = "0000";
            // 
            // label26
            // 
            this.label26.AutoSize = true;
            this.label26.Font = new System.Drawing.Font("宋体", 12F);
            this.label26.Location = new System.Drawing.Point(20, 117);
            this.label26.Name = "label26";
            this.label26.Size = new System.Drawing.Size(29, 20);
            this.label26.TabIndex = 38;
            this.label26.Text = "LA";
            // 
            // label27
            // 
            this.label27.AutoSize = true;
            this.label27.Font = new System.Drawing.Font("宋体", 12F);
            this.label27.Location = new System.Drawing.Point(165, 118);
            this.label27.Name = "label27";
            this.label27.Size = new System.Drawing.Size(29, 20);
            this.label27.TabIndex = 37;
            this.label27.Text = "LT";
            // 
            // textBox_DR
            // 
            this.textBox_DR.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.textBox_DR.Location = new System.Drawing.Point(212, 71);
            this.textBox_DR.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox_DR.Multiline = true;
            this.textBox_DR.Name = "textBox_DR";
            this.textBox_DR.Size = new System.Drawing.Size(79, 25);
            this.textBox_DR.TabIndex = 36;
            this.textBox_DR.Text = "0000";
            // 
            // label22
            // 
            this.label22.AutoSize = true;
            this.label22.Font = new System.Drawing.Font("宋体", 12F);
            this.label22.Location = new System.Drawing.Point(121, 334);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(139, 20);
            this.label22.TabIndex = 35;
            this.label22.Text = "V   C   N   Z";
            // 
            // textBox_PSW
            // 
            this.textBox_PSW.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.textBox_PSW.Location = new System.Drawing.Point(86, 305);
            this.textBox_PSW.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox_PSW.Name = "textBox_PSW";
            this.textBox_PSW.Size = new System.Drawing.Size(209, 25);
            this.textBox_PSW.TabIndex = 34;
            this.textBox_PSW.Text = "     0    0    0    0 ";
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.Font = new System.Drawing.Font("宋体", 12F);
            this.label21.Location = new System.Drawing.Point(18, 305);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(39, 20);
            this.label21.TabIndex = 33;
            this.label21.Text = "PSW";
            // 
            // textBox_IR
            // 
            this.textBox_IR.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.textBox_IR.Location = new System.Drawing.Point(85, 256);
            this.textBox_IR.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox_IR.Multiline = true;
            this.textBox_IR.Name = "textBox_IR";
            this.textBox_IR.Size = new System.Drawing.Size(211, 29);
            this.textBox_IR.TabIndex = 31;
            this.textBox_IR.Text = "0000000000000000";
            // 
            // textBox_MDR
            // 
            this.textBox_MDR.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.textBox_MDR.Location = new System.Drawing.Point(212, 22);
            this.textBox_MDR.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox_MDR.Name = "textBox_MDR";
            this.textBox_MDR.Size = new System.Drawing.Size(79, 25);
            this.textBox_MDR.TabIndex = 30;
            this.textBox_MDR.Text = "0000";
            // 
            // textBox_MAR
            // 
            this.textBox_MAR.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.textBox_MAR.Location = new System.Drawing.Point(61, 22);
            this.textBox_MAR.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox_MAR.Name = "textBox_MAR";
            this.textBox_MAR.Size = new System.Drawing.Size(65, 25);
            this.textBox_MAR.TabIndex = 29;
            this.textBox_MAR.Text = "0000";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("宋体", 12F);
            this.label12.Location = new System.Drawing.Point(158, 27);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(39, 20);
            this.label12.TabIndex = 26;
            this.label12.Text = "MDR";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("宋体", 12F);
            this.label16.Location = new System.Drawing.Point(8, 27);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(39, 20);
            this.label16.TabIndex = 25;
            this.label16.Text = "MAR";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("宋体", 12F);
            this.label14.Location = new System.Drawing.Point(29, 256);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(29, 20);
            this.label14.TabIndex = 27;
            this.label14.Text = "IR";
            // 
            // textBox_BUS
            // 
            this.textBox_BUS.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.textBox_BUS.Location = new System.Drawing.Point(237, 207);
            this.textBox_BUS.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox_BUS.Name = "textBox_BUS";
            this.textBox_BUS.Size = new System.Drawing.Size(79, 25);
            this.textBox_BUS.TabIndex = 22;
            this.textBox_BUS.Text = "0000";
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Font = new System.Drawing.Font("宋体", 12F);
            this.label19.Location = new System.Drawing.Point(183, 211);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(39, 20);
            this.label19.TabIndex = 21;
            this.label19.Text = "BUS";
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Font = new System.Drawing.Font("宋体", 12F);
            this.label20.Location = new System.Drawing.Point(18, 70);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(29, 20);
            this.label20.TabIndex = 20;
            this.label20.Text = "SR";
            // 
            // label23
            // 
            this.label23.AutoSize = true;
            this.label23.Font = new System.Drawing.Font("宋体", 12F);
            this.label23.Location = new System.Drawing.Point(163, 71);
            this.label23.Name = "label23";
            this.label23.Size = new System.Drawing.Size(29, 20);
            this.label23.TabIndex = 19;
            this.label23.Text = "DR";
            // 
            // label24
            // 
            this.label24.AutoSize = true;
            this.label24.Font = new System.Drawing.Font("宋体", 12F);
            this.label24.Location = new System.Drawing.Point(20, 210);
            this.label24.Name = "label24";
            this.label24.Size = new System.Drawing.Size(29, 20);
            this.label24.TabIndex = 17;
            this.label24.Text = "PC";
            // 
            // listBoxMemory
            // 
            this.listBoxMemory.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.listBoxMemory.FormattingEnabled = true;
            this.listBoxMemory.ItemHeight = 20;
            this.listBoxMemory.Location = new System.Drawing.Point(365, 340);
            this.listBoxMemory.Margin = new System.Windows.Forms.Padding(4);
            this.listBoxMemory.Name = "listBoxMemory";
            this.listBoxMemory.Size = new System.Drawing.Size(220, 244);
            this.listBoxMemory.TabIndex = 56;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("宋体", 12F);
            this.label15.Location = new System.Drawing.Point(687, 316);
            this.label15.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(109, 20);
            this.label15.TabIndex = 57;
            this.label15.Text = "指令存储器";
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Font = new System.Drawing.Font("宋体", 12F);
            this.label17.Location = new System.Drawing.Point(855, 34);
            this.label17.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(149, 20);
            this.label17.TabIndex = 58;
            this.label17.Text = "微指令序列记录";
            // 
            // label25
            // 
            this.label25.AutoSize = true;
            this.label25.Font = new System.Drawing.Font("宋体", 12F);
            this.label25.ForeColor = System.Drawing.SystemColors.MenuText;
            this.label25.Location = new System.Drawing.Point(409, 316);
            this.label25.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label25.Name = "label25";
            this.label25.Size = new System.Drawing.Size(109, 20);
            this.label25.TabIndex = 59;
            this.label25.Text = "数据存储器";
            // 
            // textBoxManualExe
            // 
            this.textBoxManualExe.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBoxManualExe.Font = new System.Drawing.Font("宋体", 12F);
            this.textBoxManualExe.Location = new System.Drawing.Point(469, 700);
            this.textBoxManualExe.Margin = new System.Windows.Forms.Padding(4);
            this.textBoxManualExe.Multiline = true;
            this.textBoxManualExe.Name = "textBoxManualExe";
            this.textBoxManualExe.Size = new System.Drawing.Size(247, 39);
            this.textBoxManualExe.TabIndex = 60;
            // 
            // btnManualExe
            // 
            this.btnManualExe.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.btnManualExe.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnManualExe.Location = new System.Drawing.Point(730, 700);
            this.btnManualExe.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnManualExe.Name = "btnManualExe";
            this.btnManualExe.Size = new System.Drawing.Size(92, 40);
            this.btnManualExe.TabIndex = 61;
            this.btnManualExe.Text = "输入";
            this.btnManualExe.UseVisualStyleBackColor = false;
            this.btnManualExe.Click += new System.EventHandler(this.btnManualExe_Click);
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("宋体", 12F);
            this.label13.ForeColor = System.Drawing.SystemColors.MenuText;
            this.label13.Location = new System.Drawing.Point(529, 646);
            this.label13.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(149, 20);
            this.label13.TabIndex = 62;
            this.label13.Text = "输入汇编指令：";
            // 
            // listBoxInstMemory
            // 
            this.listBoxInstMemory.FormattingEnabled = true;
            this.listBoxInstMemory.ItemHeight = 15;
            this.listBoxInstMemory.Location = new System.Drawing.Point(607, 340);
            this.listBoxInstMemory.Name = "listBoxInstMemory";
            this.listBoxInstMemory.Size = new System.Drawing.Size(307, 244);
            this.listBoxInstMemory.TabIndex = 63;
            this.listBoxInstMemory.SelectedIndexChanged += new System.EventHandler(this.listBoxInstMemory_SelectedIndexChanged);
            // 
            // textBoxMicroInst
            // 
            this.textBoxMicroInst.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.textBoxMicroInst.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBoxMicroInst.Location = new System.Drawing.Point(834, 71);
            this.textBoxMicroInst.Multiline = true;
            this.textBoxMicroInst.Name = "textBoxMicroInst";
            this.textBoxMicroInst.Size = new System.Drawing.Size(411, 240);
            this.textBoxMicroInst.TabIndex = 64;
            // 
            // btnQuickStart
            // 
            this.btnQuickStart.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.btnQuickStart.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnQuickStart.Font = new System.Drawing.Font("宋体", 12F);
            this.btnQuickStart.Location = new System.Drawing.Point(481, 816);
            this.btnQuickStart.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnQuickStart.Name = "btnQuickStart";
            this.btnQuickStart.Size = new System.Drawing.Size(132, 55);
            this.btnQuickStart.TabIndex = 65;
            this.btnQuickStart.Text = "快速计算";
            this.btnQuickStart.UseVisualStyleBackColor = false;
            this.btnQuickStart.Click += new System.EventHandler(this.btnQuickStart_Click);
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnClear.Font = new System.Drawing.Font("宋体", 12F);
            this.btnClear.Location = new System.Drawing.Point(730, 816);
            this.btnClear.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(131, 55);
            this.btnClear.TabIndex = 66;
            this.btnClear.Text = "清    空";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::CPU_Emulator.Properties.Resources.cpu1;
            this.pictureBox1.Location = new System.Drawing.Point(1251, 71);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(421, 513);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1684, 887);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnQuickStart);
            this.Controls.Add(this.textBoxMicroInst);
            this.Controls.Add(this.listBoxInstMemory);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.btnManualExe);
            this.Controls.Add(this.textBoxManualExe);
            this.Controls.Add(this.label25);
            this.Controls.Add(this.listBoxMemory);
            this.Controls.Add(this.label17);
            this.Controls.Add(this.label15);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.btnOneStep);
            this.Controls.Add(this.btnAutoStart);
            this.Controls.Add(this.btnOpenFile);
            this.Controls.Add(this.groupBoxGenericRegister);
            this.Controls.Add(this.groupBoxOtherRegister);
            this.Controls.Add(this.lzlabel_finish);
            this.Controls.Add(this.label18);
            this.Controls.Add(this.textBoxMemUnit);
            this.Controls.Add(this.listBoxInstCycle);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.listBoxMachineInst);
            this.Controls.Add(this.listBoxAssemInst);
            this.DoubleBuffered = true;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "CPU EMULATOR";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.groupBoxGenericRegister.ResumeLayout(false);
            this.groupBoxGenericRegister.PerformLayout();
            this.groupBoxOtherRegister.ResumeLayout(false);
            this.groupBoxOtherRegister.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label lzlabel_finish;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.TextBox textBoxMemUnit;
        private System.Windows.Forms.TextBox textBox_SR;
        private System.Windows.Forms.TextBox textBox_PC;
        private System.Windows.Forms.TextBox textBox_R7;
        private System.Windows.Forms.TextBox textBox_R6;
        private System.Windows.Forms.TextBox textBox_R5;
        private System.Windows.Forms.TextBox textBox_R3;
        private System.Windows.Forms.TextBox textBox_R4;
        private System.Windows.Forms.TextBox textBox_R2;
        private System.Windows.Forms.TextBox textBox_R1;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox textBox_R0;
        private System.Windows.Forms.ListBox listBoxInstCycle;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ListBox listBoxMachineInst;
        private System.Windows.Forms.ListBox listBoxAssemInst;
        private System.Windows.Forms.Button btnOpenFile;
        private System.Windows.Forms.Button btnAutoStart;
        private System.Windows.Forms.Button btnOneStep;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.GroupBox groupBoxGenericRegister;
        private System.Windows.Forms.GroupBox groupBoxOtherRegister;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.TextBox textBox_PSW;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.TextBox textBox_IR;
        private System.Windows.Forms.TextBox textBox_MDR;
        private System.Windows.Forms.TextBox textBox_MAR;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.TextBox textBox_BUS;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.Label label23;
        private System.Windows.Forms.Label label24;
        private System.Windows.Forms.TextBox textBox_DR;
        private System.Windows.Forms.ListBox listBoxMemory;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label label25;
        private System.Windows.Forms.TextBox textBoxManualExe;
        private System.Windows.Forms.Button btnManualExe;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.ListBox listBoxInstMemory;
        private System.Windows.Forms.TextBox textBoxMicroInst;
        private System.Windows.Forms.Button btnQuickStart;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.TextBox textBox_TEMP;
        private System.Windows.Forms.Label label28;
        private System.Windows.Forms.TextBox textBox_LT;
        private System.Windows.Forms.TextBox textBox_LA;
        private System.Windows.Forms.Label label26;
        private System.Windows.Forms.Label label27;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}

