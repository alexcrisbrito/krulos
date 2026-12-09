namespace Krulos;

partial class MainForm
{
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
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
        siteGroupBox = new GroupBox();
        siteTagBtn = new Button();
        loadMasterdataBtn = new Button();
        copyToNotepadSiteDetailsBtn = new Button();
        cleanSiteBtn = new Button();
        label3 = new Label();
        siteCodeTextBox = new TextBox();
        sitePhoneTextBox = new TextBox();
        label2 = new Label();
        siteNameTextBox = new TextBox();
        label1 = new Label();
        restartBtn = new Button();
        masterDataGroupBox = new GroupBox();
        siteDetailsEmptyLabel = new Label();
        masterdataInfoRichTextBox = new RichTextBox();
        troubleshootingGroupBox = new GroupBox();
        addToTimelineBtn = new Button();
        label9 = new Label();
        label8 = new Label();
        actionTimelineComboBox = new ComboBox();
        equipmentTimelineComboBox = new ComboBox();
        timelineLbl = new Label();
        troubleshootTimelineLabel = new Label();
        restartTroubleshoot = new Button();
        startTroubleshootBtn = new Button();
        label5 = new Label();
        equipmentProblemComboBox = new ComboBox();
        label4 = new Label();
        equipmentComboBox = new ComboBox();
        notepadGroupBox = new GroupBox();
        button11 = new Button();
        button10 = new Button();
        button9 = new Button();
        button2 = new Button();
        button8 = new Button();
        button7 = new Button();
        button6 = new Button();
        button5 = new Button();
        button4 = new Button();
        button3 = new Button();
        button1 = new Button();
        notepadCleanBtn = new Button();
        notepadCopyBtn = new Button();
        notepad = new RichTextBox();
        remindersBtn = new Button();
        siteGroupBox.SuspendLayout();
        masterDataGroupBox.SuspendLayout();
        troubleshootingGroupBox.SuspendLayout();
        notepadGroupBox.SuspendLayout();
        SuspendLayout();
        // 
        // siteGroupBox
        // 
        siteGroupBox.BackColor = SystemColors.ControlLight;
        siteGroupBox.Controls.Add(siteTagBtn);
        siteGroupBox.Controls.Add(loadMasterdataBtn);
        siteGroupBox.Controls.Add(copyToNotepadSiteDetailsBtn);
        siteGroupBox.Controls.Add(cleanSiteBtn);
        siteGroupBox.Controls.Add(label3);
        siteGroupBox.Controls.Add(siteCodeTextBox);
        siteGroupBox.Controls.Add(sitePhoneTextBox);
        siteGroupBox.Controls.Add(label2);
        siteGroupBox.Controls.Add(siteNameTextBox);
        siteGroupBox.Controls.Add(label1);
        siteGroupBox.Location = new Point(6, 1);
        siteGroupBox.Name = "siteGroupBox";
        siteGroupBox.Size = new Size(446, 136);
        siteGroupBox.TabIndex = 0;
        siteGroupBox.TabStop = false;
        siteGroupBox.Text = "Site Details";
        // 
        // siteTagBtn
        // 
        siteTagBtn.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
        siteTagBtn.Location = new Point(8, 45);
        siteTagBtn.Name = "siteTagBtn";
        siteTagBtn.Size = new Size(22, 29);
        siteTagBtn.TabIndex = 9;
        siteTagBtn.Text = "T";
        siteTagBtn.UseVisualStyleBackColor = true;
        siteTagBtn.Click += siteTagBtn_Click;
        // 
        // loadMasterdataBtn
        // 
        loadMasterdataBtn.BackColor = Color.SeaGreen;
        loadMasterdataBtn.Font = new Font("Segoe UI Black", 12F);
        loadMasterdataBtn.ForeColor = Color.Transparent;
        loadMasterdataBtn.Location = new Point(11, 91);
        loadMasterdataBtn.Name = "loadMasterdataBtn";
        loadMasterdataBtn.Size = new Size(122, 33);
        loadMasterdataBtn.TabIndex = 3;
        loadMasterdataBtn.Text = "OK 🔎";
        loadMasterdataBtn.UseVisualStyleBackColor = false;
        loadMasterdataBtn.Click += lookupSiteBtn_Click;
        // 
        // copyToNotepadSiteDetailsBtn
        // 
        copyToNotepadSiteDetailsBtn.BackColor = SystemColors.ControlLightLight;
        copyToNotepadSiteDetailsBtn.Font = new Font("Segoe UI Semibold", 9.25F);
        copyToNotepadSiteDetailsBtn.Location = new Point(194, 86);
        copyToNotepadSiteDetailsBtn.Name = "copyToNotepadSiteDetailsBtn";
        copyToNotepadSiteDetailsBtn.Size = new Size(123, 32);
        copyToNotepadSiteDetailsBtn.TabIndex = 8;
        copyToNotepadSiteDetailsBtn.Text = "Notepad 📃";
        copyToNotepadSiteDetailsBtn.UseVisualStyleBackColor = false;
        copyToNotepadSiteDetailsBtn.Click += copyToNotepadSiteDetailsBtn_Click;
        // 
        // cleanSiteBtn
        // 
        cleanSiteBtn.BackColor = SystemColors.ControlLightLight;
        cleanSiteBtn.Font = new Font("Segoe UI", 9.75F);
        cleanSiteBtn.Location = new Point(357, 86);
        cleanSiteBtn.Name = "cleanSiteBtn";
        cleanSiteBtn.Size = new Size(79, 28);
        cleanSiteBtn.TabIndex = 7;
        cleanSiteBtn.Text = "Erase \U0001f9f9";
        cleanSiteBtn.UseVisualStyleBackColor = false;
        cleanSiteBtn.Click += cleanSiteBtn_Click;
        // 
        // label3
        // 
        label3.AutoSize = true;
        label3.Location = new Point(280, 27);
        label3.Name = "label3";
        label3.Size = new Size(41, 15);
        label3.TabIndex = 6;
        label3.Text = "Phone";
        // 
        // siteCodeTextBox
        // 
        siteCodeTextBox.BorderStyle = BorderStyle.FixedSingle;
        siteCodeTextBox.Font = new Font("Consolas", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
        siteCodeTextBox.Location = new Point(36, 43);
        siteCodeTextBox.MaxLength = 5;
        siteCodeTextBox.Name = "siteCodeTextBox";
        siteCodeTextBox.Size = new Size(82, 39);
        siteCodeTextBox.TabIndex = 0;
        siteCodeTextBox.KeyPress += siteCodeTextBox_KeyPress;
        // 
        // sitePhoneTextBox
        // 
        sitePhoneTextBox.BorderStyle = BorderStyle.FixedSingle;
        sitePhoneTextBox.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
        sitePhoneTextBox.Location = new Point(280, 45);
        sitePhoneTextBox.Name = "sitePhoneTextBox";
        sitePhoneTextBox.Size = new Size(128, 25);
        sitePhoneTextBox.TabIndex = 2;
        // 
        // label2
        // 
        label2.AutoSize = true;
        label2.Location = new Point(135, 26);
        label2.Name = "label2";
        label2.Size = new Size(39, 15);
        label2.TabIndex = 3;
        label2.Text = "Name";
        // 
        // siteNameTextBox
        // 
        siteNameTextBox.BorderStyle = BorderStyle.FixedSingle;
        siteNameTextBox.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
        siteNameTextBox.Location = new Point(135, 45);
        siteNameTextBox.Name = "siteNameTextBox";
        siteNameTextBox.Size = new Size(129, 25);
        siteNameTextBox.TabIndex = 1;
        // 
        // label1
        // 
        label1.AutoSize = true;
        label1.Location = new Point(36, 25);
        label1.Name = "label1";
        label1.Size = new Size(46, 15);
        label1.TabIndex = 1;
        label1.Text = "WCode";
        // 
        // restartBtn
        // 
        restartBtn.BackColor = Color.Red;
        restartBtn.Font = new Font("Segoe UI Black", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
        restartBtn.ForeColor = SystemColors.Control;
        restartBtn.Location = new Point(458, 51);
        restartBtn.Name = "restartBtn";
        restartBtn.Size = new Size(74, 86);
        restartBtn.TabIndex = 1;
        restartBtn.Text = "NEW CALL";
        restartBtn.UseVisualStyleBackColor = false;
        restartBtn.Click += cleanAllBtn_Click;
        // 
        // masterDataGroupBox
        // 
        masterDataGroupBox.Controls.Add(siteDetailsEmptyLabel);
        masterDataGroupBox.Controls.Add(masterdataInfoRichTextBox);
        masterDataGroupBox.Location = new Point(6, 143);
        masterDataGroupBox.Name = "masterDataGroupBox";
        masterDataGroupBox.Size = new Size(529, 198);
        masterDataGroupBox.TabIndex = 2;
        masterDataGroupBox.TabStop = false;
        masterDataGroupBox.Text = "MasterData Information";
        // 
        // siteDetailsEmptyLabel
        // 
        siteDetailsEmptyLabel.AutoSize = true;
        siteDetailsEmptyLabel.Font = new Font("Segoe UI", 9.75F);
        siteDetailsEmptyLabel.Location = new Point(170, 106);
        siteDetailsEmptyLabel.Name = "siteDetailsEmptyLabel";
        siteDetailsEmptyLabel.Size = new Size(208, 17);
        siteDetailsEmptyLabel.TabIndex = 0;
        siteDetailsEmptyLabel.Text = "Insert site code first to load data...";
        // 
        // masterdataInfoRichTextBox
        // 
        masterdataInfoRichTextBox.BorderStyle = BorderStyle.None;
        masterdataInfoRichTextBox.DetectUrls = false;
        masterdataInfoRichTextBox.Font = new Font("Consolas", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
        masterdataInfoRichTextBox.Location = new Point(6, 22);
        masterdataInfoRichTextBox.Name = "masterdataInfoRichTextBox";
        masterdataInfoRichTextBox.ReadOnly = true;
        masterdataInfoRichTextBox.Size = new Size(517, 170);
        masterdataInfoRichTextBox.TabIndex = 4;
        masterdataInfoRichTextBox.Text = "";
        // 
        // troubleshootingGroupBox
        // 
        troubleshootingGroupBox.Controls.Add(addToTimelineBtn);
        troubleshootingGroupBox.Controls.Add(label9);
        troubleshootingGroupBox.Controls.Add(label8);
        troubleshootingGroupBox.Controls.Add(actionTimelineComboBox);
        troubleshootingGroupBox.Controls.Add(equipmentTimelineComboBox);
        troubleshootingGroupBox.Controls.Add(timelineLbl);
        troubleshootingGroupBox.Controls.Add(troubleshootTimelineLabel);
        troubleshootingGroupBox.Controls.Add(restartTroubleshoot);
        troubleshootingGroupBox.Controls.Add(startTroubleshootBtn);
        troubleshootingGroupBox.Controls.Add(label5);
        troubleshootingGroupBox.Controls.Add(equipmentProblemComboBox);
        troubleshootingGroupBox.Controls.Add(label4);
        troubleshootingGroupBox.Controls.Add(equipmentComboBox);
        troubleshootingGroupBox.Location = new Point(6, 347);
        troubleshootingGroupBox.Name = "troubleshootingGroupBox";
        troubleshootingGroupBox.Size = new Size(529, 170);
        troubleshootingGroupBox.TabIndex = 4;
        troubleshootingGroupBox.TabStop = false;
        troubleshootingGroupBox.Text = "Troubleshooting";
        // 
        // addToTimelineBtn
        // 
        addToTimelineBtn.Location = new Point(375, 136);
        addToTimelineBtn.Name = "addToTimelineBtn";
        addToTimelineBtn.Size = new Size(117, 23);
        addToTimelineBtn.TabIndex = 12;
        addToTimelineBtn.Text = "Add to timeline ✔";
        addToTimelineBtn.UseVisualStyleBackColor = true;
        addToTimelineBtn.Visible = false;
        addToTimelineBtn.Click += addToTimelineBtn_Click;
        // 
        // label9
        // 
        label9.AutoSize = true;
        label9.Location = new Point(330, 89);
        label9.Name = "label9";
        label9.Size = new Size(42, 15);
        label9.TabIndex = 11;
        label9.Text = "Action";
        label9.Visible = false;
        // 
        // label8
        // 
        label8.AutoSize = true;
        label8.Location = new Point(349, 36);
        label8.Name = "label8";
        label8.Size = new Size(42, 15);
        label8.TabIndex = 10;
        label8.Text = "Device";
        label8.Visible = false;
        // 
        // actionTimelineComboBox
        // 
        actionTimelineComboBox.FormattingEnabled = true;
        actionTimelineComboBox.Location = new Point(330, 107);
        actionTimelineComboBox.Name = "actionTimelineComboBox";
        actionTimelineComboBox.Size = new Size(184, 23);
        actionTimelineComboBox.TabIndex = 9;
        actionTimelineComboBox.Visible = false;
        // 
        // equipmentTimelineComboBox
        // 
        equipmentTimelineComboBox.FormattingEnabled = true;
        equipmentTimelineComboBox.Location = new Point(349, 57);
        equipmentTimelineComboBox.Name = "equipmentTimelineComboBox";
        equipmentTimelineComboBox.Size = new Size(165, 23);
        equipmentTimelineComboBox.TabIndex = 8;
        equipmentTimelineComboBox.Visible = false;
        // 
        // timelineLbl
        // 
        timelineLbl.AutoSize = true;
        timelineLbl.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
        timelineLbl.Location = new Point(408, 19);
        timelineLbl.Name = "timelineLbl";
        timelineLbl.Size = new Size(84, 15);
        timelineLbl.TabIndex = 7;
        timelineLbl.Text = "Steps Timeline";
        timelineLbl.Visible = false;
        // 
        // troubleshootTimelineLabel
        // 
        troubleshootTimelineLabel.AutoSize = true;
        troubleshootTimelineLabel.Font = new Font("Segoe UI", 18.75F);
        troubleshootTimelineLabel.ForeColor = Color.Blue;
        troubleshootTimelineLabel.Location = new Point(258, 54);
        troubleshootTimelineLabel.Name = "troubleshootTimelineLabel";
        troubleshootTimelineLabel.Size = new Size(49, 35);
        troubleshootTimelineLabel.TabIndex = 6;
        troubleshootTimelineLabel.Text = "➡️";
        troubleshootTimelineLabel.Visible = false;
        // 
        // restartTroubleshoot
        // 
        restartTroubleshoot.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
        restartTroubleshoot.Location = new Point(232, 132);
        restartTroubleshoot.Name = "restartTroubleshoot";
        restartTroubleshoot.Size = new Size(75, 29);
        restartTroubleshoot.TabIndex = 5;
        restartTroubleshoot.Text = "Restart ↻";
        restartTroubleshoot.UseVisualStyleBackColor = true;
        restartTroubleshoot.Click += restartTroubleshoot_Click;
        // 
        // startTroubleshootBtn
        // 
        startTroubleshootBtn.Enabled = false;
        startTroubleshootBtn.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
        startTroubleshootBtn.Location = new Point(11, 130);
        startTroubleshootBtn.Name = "startTroubleshootBtn";
        startTroubleshootBtn.Size = new Size(122, 33);
        startTroubleshootBtn.TabIndex = 4;
        startTroubleshootBtn.Text = "Troubleshoot ⚡";
        startTroubleshootBtn.UseVisualStyleBackColor = true;
        startTroubleshootBtn.Click += startTroubleshootBtn_Click;
        // 
        // label5
        // 
        label5.AutoSize = true;
        label5.Location = new Point(6, 74);
        label5.Name = "label5";
        label5.Size = new Size(52, 15);
        label5.TabIndex = 3;
        label5.Text = "Problem";
        // 
        // equipmentProblemComboBox
        // 
        equipmentProblemComboBox.AutoCompleteMode = AutoCompleteMode.Suggest;
        equipmentProblemComboBox.Enabled = false;
        equipmentProblemComboBox.FormattingEnabled = true;
        equipmentProblemComboBox.Location = new Point(6, 92);
        equipmentProblemComboBox.Name = "equipmentProblemComboBox";
        equipmentProblemComboBox.Size = new Size(229, 23);
        equipmentProblemComboBox.TabIndex = 2;
        equipmentProblemComboBox.SelectionChangeCommitted += equipmentProblemComboBox_SelectionChangeCommitted;
        // 
        // label4
        // 
        label4.AutoSize = true;
        label4.Location = new Point(6, 23);
        label4.Name = "label4";
        label4.Size = new Size(65, 15);
        label4.TabIndex = 1;
        label4.Text = "Equipment";
        // 
        // equipmentComboBox
        // 
        equipmentComboBox.Enabled = false;
        equipmentComboBox.FormattingEnabled = true;
        equipmentComboBox.Location = new Point(6, 41);
        equipmentComboBox.Name = "equipmentComboBox";
        equipmentComboBox.Size = new Size(187, 23);
        equipmentComboBox.TabIndex = 0;
        equipmentComboBox.SelectedIndexChanged += loadTroubleshootingForEquipment;
        // 
        // notepadGroupBox
        // 
        notepadGroupBox.Controls.Add(button11);
        notepadGroupBox.Controls.Add(button10);
        notepadGroupBox.Controls.Add(button9);
        notepadGroupBox.Controls.Add(button2);
        notepadGroupBox.Controls.Add(button8);
        notepadGroupBox.Controls.Add(button7);
        notepadGroupBox.Controls.Add(button6);
        notepadGroupBox.Controls.Add(button5);
        notepadGroupBox.Controls.Add(button4);
        notepadGroupBox.Controls.Add(button3);
        notepadGroupBox.Controls.Add(button1);
        notepadGroupBox.Controls.Add(notepadCleanBtn);
        notepadGroupBox.Controls.Add(notepadCopyBtn);
        notepadGroupBox.Controls.Add(notepad);
        notepadGroupBox.Location = new Point(5, 523);
        notepadGroupBox.Name = "notepadGroupBox";
        notepadGroupBox.Size = new Size(527, 325);
        notepadGroupBox.TabIndex = 5;
        notepadGroupBox.TabStop = false;
        notepadGroupBox.Text = "Notepad";
        // 
        // button11
        // 
        button11.Location = new Point(447, 161);
        button11.Name = "button11";
        button11.Size = new Size(75, 23);
        button11.TabIndex = 21;
        button11.Text = "Exploitsys";
        button11.UseVisualStyleBackColor = true;
        button11.Click += button11_Click;
        // 
        // button10
        // 
        button10.BackColor = SystemColors.InfoText;
        button10.ForeColor = SystemColors.ControlLightLight;
        button10.Location = new Point(11, 293);
        button10.Name = "button10";
        button10.Size = new Size(81, 28);
        button10.TabIndex = 20;
        button10.Text = "Commands";
        button10.UseVisualStyleBackColor = false;
        button10.Click += commandsBtn_Click;
        // 
        // button9
        // 
        button9.Location = new Point(447, 215);
        button9.Name = "button9";
        button9.Size = new Size(75, 23);
        button9.TabIndex = 19;
        button9.Text = "BP RM ITS";
        button9.UseVisualStyleBackColor = true;
        button9.Click += button9_Click;
        // 
        // button2
        // 
        button2.BackColor = Color.Green;
        button2.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
        button2.ForeColor = Color.Transparent;
        button2.Location = new Point(431, 289);
        button2.Name = "button2";
        button2.Size = new Size(90, 29);
        button2.TabIndex = 18;
        button2.Text = "R. NOTE";
        button2.UseVisualStyleBackColor = false;
        button2.Click += button2_Click;
        // 
        // button8
        // 
        button8.Location = new Point(447, 244);
        button8.Name = "button8";
        button8.Size = new Size(75, 23);
        button8.TabIndex = 17;
        button8.Text = "Interrupted";
        button8.UseVisualStyleBackColor = true;
        button8.Click += button8_Click;
        // 
        // button7
        // 
        button7.Location = new Point(448, 190);
        button7.Name = "button7";
        button7.Size = new Size(75, 23);
        button7.TabIndex = 16;
        button7.Text = "JIRA";
        button7.UseVisualStyleBackColor = true;
        button7.Click += button7_Click;
        // 
        // button6
        // 
        button6.Location = new Point(447, 132);
        button6.Name = "button6";
        button6.Size = new Size(75, 23);
        button6.TabIndex = 15;
        button6.Text = "NCTT";
        button6.UseVisualStyleBackColor = true;
        button6.Click += button6_Click;
        // 
        // button5
        // 
        button5.Location = new Point(447, 103);
        button5.Name = "button5";
        button5.Size = new Size(75, 23);
        button5.TabIndex = 14;
        button5.Text = "Infosys";
        button5.UseVisualStyleBackColor = true;
        button5.Click += button5_Click;
        // 
        // button4
        // 
        button4.Location = new Point(447, 74);
        button4.Name = "button4";
        button4.Size = new Size(75, 23);
        button4.TabIndex = 13;
        button4.Text = "Ingenico";
        button4.UseVisualStyleBackColor = true;
        button4.Click += button4_Click;
        // 
        // button3
        // 
        button3.Location = new Point(447, 45);
        button3.Name = "button3";
        button3.Size = new Size(75, 23);
        button3.TabIndex = 12;
        button3.Text = "Gasodata";
        button3.UseVisualStyleBackColor = true;
        button3.Click += button3_Click;
        // 
        // button1
        // 
        button1.Location = new Point(447, 16);
        button1.Name = "button1";
        button1.Size = new Size(75, 23);
        button1.TabIndex = 11;
        button1.Text = "Solved";
        button1.UseVisualStyleBackColor = true;
        button1.Click += button1_Click;
        // 
        // notepadCleanBtn
        // 
        notepadCleanBtn.BackColor = SystemColors.ControlLightLight;
        notepadCleanBtn.Font = new Font("Segoe UI", 9.75F);
        notepadCleanBtn.Location = new Point(313, 289);
        notepadCleanBtn.Name = "notepadCleanBtn";
        notepadCleanBtn.Size = new Size(79, 28);
        notepadCleanBtn.TabIndex = 9;
        notepadCleanBtn.Text = "Erase \U0001f9f9";
        notepadCleanBtn.UseVisualStyleBackColor = false;
        notepadCleanBtn.Click += notepadCleanBtn_Click;
        // 
        // notepadCopyBtn
        // 
        notepadCopyBtn.BackColor = SystemColors.ControlLightLight;
        notepadCopyBtn.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold);
        notepadCopyBtn.Location = new Point(149, 288);
        notepadCopyBtn.Name = "notepadCopyBtn";
        notepadCopyBtn.Size = new Size(105, 31);
        notepadCopyBtn.TabIndex = 10;
        notepadCopyBtn.Text = "Copy 📋";
        notepadCopyBtn.UseVisualStyleBackColor = false;
        notepadCopyBtn.Click += notepadCopyBtn_Click;
        // 
        // notepad
        // 
        notepad.BorderStyle = BorderStyle.None;
        notepad.Font = new Font("Segoe UI", 10F);
        notepad.Location = new Point(6, 16);
        notepad.Name = "notepad";
        notepad.ScrollBars = RichTextBoxScrollBars.ForcedVertical;
        notepad.Size = new Size(431, 266);
        notepad.TabIndex = 0;
        notepad.Text = "";
        // 
        // remindersBtn
        // 
        remindersBtn.BackColor = SystemColors.GrayText;
        remindersBtn.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
        remindersBtn.ForeColor = SystemColors.ButtonHighlight;
        remindersBtn.Location = new Point(423, 10);
        remindersBtn.Name = "remindersBtn";
        remindersBtn.Size = new Size(112, 30);
        remindersBtn.TabIndex = 6;
        remindersBtn.Text = "Reminders 🔔";
        remindersBtn.UseVisualStyleBackColor = false;
        remindersBtn.Click += remindersBtn_Click;
        // 
        // MainForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        AutoSize = true;
        BackColor = SystemColors.ControlLight;
        ClientSize = new Size(539, 851);
        Controls.Add(remindersBtn);
        Controls.Add(notepadGroupBox);
        Controls.Add(troubleshootingGroupBox);
        Controls.Add(masterDataGroupBox);
        Controls.Add(restartBtn);
        Controls.Add(siteGroupBox);
        Icon = (Icon)resources.GetObject("$this.Icon");
        MaximumSize = new Size(555, 1200);
        Name = "MainForm";
        Text = "Krulos PT BP Call Assist";
        siteGroupBox.ResumeLayout(false);
        siteGroupBox.PerformLayout();
        masterDataGroupBox.ResumeLayout(false);
        masterDataGroupBox.PerformLayout();
        troubleshootingGroupBox.ResumeLayout(false);
        troubleshootingGroupBox.PerformLayout();
        notepadGroupBox.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion

    private GroupBox siteGroupBox;
    private Label label1;
    private TextBox textBox1;
    private Button restartBtn;
    private Button copyToNotepadSiteDetailsBtn;
    private Button cleanSiteBtn;
    private Label label2;
    private TextBox siteNameTextBox;
    private TextBox sitePhoneTextBox;
    private GroupBox masterDataGroupBox;
    private TextBox siteCodeTextBox;
    private Label label3;
    private Button button3;
    private Button loadMasterdataBtn;
    private GroupBox troubleshootingGroupBox;
    private Label siteDetailsEmptyLabel;
    private RichTextBox masterdataInfoRichTextBox;
    private GroupBox notepadGroupBox;
    private RichTextBox notepad;
    private Button notepadCopyBtn;
    private Button notepadCleanBtn;
    private Label label4;
    private ComboBox equipmentComboBox;
    private Label label5;
    private ComboBox equipmentProblemComboBox;
    private Button startTroubleshootBtn;
    private Button restartTroubleshoot;
    private Label troubleshootTimelineLabel;
    private Label timelineLbl;
    private ComboBox equipmentTimelineComboBox;
    private Button addToTimelineBtn;
    private Label label9;
    private Label label8;
    private ComboBox actionTimelineComboBox;
    private Button button8;
    private Button button7;
    private Button button6;
    private Button button5;
    private Button button4;
    private Button button1;
    private Button siteTagBtn;
    private Button button2;
    private Button button9;
    private Button button10;
    private Button remindersBtn;
    private Button button11;
}
