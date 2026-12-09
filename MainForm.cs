using System.ComponentModel;
using System.Media;


namespace Krulos;

public partial class MainForm : Form
{

    private SiteDataModel site;

    private String lastSelectedTroubleshootingStep = "";

    private readonly BindingList<Reminder> _reminders = new BindingList<Reminder>();

    private readonly System.Windows.Forms.Timer _reminderTimer = new System.Windows.Forms.Timer();

    public MainForm()
    {
        InitializeComponent();

        _reminderTimer.Interval = 1000; // check every second
        _reminderTimer.Tick += ReminderTimer_Tick;
        _reminderTimer.Start();
    }

    private void cleanAllBtn_Click(object sender, EventArgs e)
    {
        siteNameTextBox.Text = "";
        sitePhoneTextBox.Text = "";
        siteCodeTextBox.Text = "";
        masterdataInfoRichTextBox.Clear();
        equipmentComboBox.Items.Clear();
        equipmentComboBox.Text = "";
        equipmentComboBox.Enabled = false;
        startTroubleshootBtn.Enabled = false;

        notepad.Clear();

        troubleshootTimelineLabel.Visible = false;
        equipmentProblemComboBox.Items.Clear();
        equipmentProblemComboBox.Text = "";
        equipmentProblemComboBox.Enabled = false;
        timelineLbl.Visible = false;
        label8.Visible = false;
        label9.Visible = false;
        equipmentTimelineComboBox.Visible = false;
        actionTimelineComboBox.Visible = false;

        equipmentTimelineComboBox.Items.Clear();
        equipmentTimelineComboBox.Text = "";
        actionTimelineComboBox.Items.Clear();
        actionTimelineComboBox.Text = "";

        addToTimelineBtn.Visible = false;
    }

    private void lookupSiteBtn_Click(object sender, EventArgs e)
    {
        masterdataInfoRichTextBox.Clear();
        equipmentComboBox.Items.Clear();
        equipmentComboBox.Enabled = false;

        if (siteCodeTextBox.Text != "")
        {
            var siteCode = siteCodeTextBox.Text;

            if (MasterdataParser.parse(MasterdataParser.masterdataFileUrl).TryGetValue(siteCode, out site))
            {

                var posIp = "";

                if (site.PosIPs.Count > 0)
                {
                    for (int i = 0; i < site.PosIPs.Count; i++)
                    {
                        posIp += (i + 1) + "- " + site.PosIPs.ElementAt(i) + "\n";
                        equipmentComboBox.Items.Add("POS " + (i + 1));
                    }
                }
                else
                {
                    posIp = "N/A\n";
                }

                var pinpadIp = "";
                for (int i = 0; i < site.PinpadIPs.Count; i++)
                {
                    pinpadIp += (i + 1) + "- " + site.PinpadIPs.ElementAt(i) + "\n";
                    equipmentComboBox.Items.Add("PinPad " + (i + 1));
                }


                var miniPosIp = "";
                if (site.MiniPosIPs.Count > 0)
                {

                    for (int i = 0; i < site.MiniPosIPs.Count; i++)
                    {
                        miniPosIp += (i + 1) + "- " + site.MiniPosIPs.ElementAt(i) + "\n";
                        equipmentComboBox.Items.Add("MiniPOS " + (i + 1));
                    }
                }
                else
                {
                    miniPosIp = "N/A\n";
                }

                var FccIp = "";
                if (site.FccIP != null)
                {
                    FccIp = site.FccIP;
                }


                masterdataInfoRichTextBox.Clear();
                siteDetailsEmptyLabel.Visible = false;

                masterdataInfoRichTextBox.AppendText("Name: " + site.Name);
                masterdataInfoRichTextBox.AppendText("\nCOT/Tipo: ");
                masterdataInfoRichTextBox.SelectionColor = Color.Red;
                masterdataInfoRichTextBox.AppendText(site.Type);

                masterdataInfoRichTextBox.SelectionColor = masterdataInfoRichTextBox.ForeColor;
                masterdataInfoRichTextBox.AppendText("\nBOSaaS: " + site.IsBoSaas);

                masterdataInfoRichTextBox.AppendText("\n\nEquipment Information:\n");

                masterdataInfoRichTextBox.AppendText("\nEPS: " + site.Eps);
                masterdataInfoRichTextBox.AppendText("\n\nPOS: \n" + posIp);
                masterdataInfoRichTextBox.AppendText("\nPinPad: \n" + pinpadIp);
                masterdataInfoRichTextBox.AppendText("\nMiniPOS: \n" + miniPosIp);
                masterdataInfoRichTextBox.AppendText("\nFCC Controller: " + (FccIp ?? "-"));
                masterdataInfoRichTextBox.AppendText("\nPC HORUS: " + (site.PcHorusIP ?? "-"));
                masterdataInfoRichTextBox.AppendText("\nBackOffice: " + (site.BackOfficeIP ?? "-"));


                equipmentComboBox.Items.Add("EPS");
                equipmentComboBox.Items.Add("FCC");
                equipmentComboBox.Items.Add("NETWORK");

                if (!string.IsNullOrEmpty(site.PcHorusIP)) { equipmentComboBox.Items.Add("HORUS"); }
                if (site.Type != "DODO" && site.Type != "DOFO") equipmentComboBox.Items.Add("BOS");

                equipmentComboBox.Items.Add("Other");

                equipmentComboBox.Enabled = true;
            }
            else
            {
                MessageBox.Show(this, "Site code not found in masterdata", "ERROR - NOT FOUND", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        else
        {
            MessageBox.Show(this, "Please enter a site code", "ERROR - BLANK CODE", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void copyToNotepadSiteDetailsBtn_Click(object sender, EventArgs e)
    {
        if (siteNameTextBox.Text != "" && sitePhoneTextBox.Text != "")
        {
            var template =
                "Name: " + siteNameTextBox.Text +
                "\nPhone: " + sitePhoneTextBox.Text;

            notepad.Select(0, 0);
            notepad.SelectedText = template;
        }
        else
        {
            MessageBox.Show(this, "Please enter the caller name and phone number", "Warning - BLANK FIELDS", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void cleanSiteBtn_Click(object sender, EventArgs e)
    {
        siteNameTextBox.Text = "";
        sitePhoneTextBox.Text = "";
        siteCodeTextBox.Text = "";
        masterdataInfoRichTextBox.Clear();
    }

    private void notepadCopyBtn_Click(object sender, EventArgs e)
    {
        Clipboard.SetText(notepad.Text, TextDataFormat.UnicodeText);
    }

    private void notepadCleanBtn_Click(object sender, EventArgs e)
    {
        notepad.Clear();
    }

    private void siteCodeTextBox_KeyPress(object sender, KeyPressEventArgs e)
    {
        if (e.KeyChar == (char)Keys.Enter)
        {
            lookupSiteBtn_Click(sender, e);
            e.Handled = true;
        }
    }

    private void loadTroubleshootingForEquipment(object sender, EventArgs e)
    {
        equipmentProblemComboBox.Items.Clear();
        equipmentProblemComboBox.Text = "";
        equipmentProblemComboBox.Enabled = true;

        var equipment = equipmentComboBox.SelectedItem.ToString().Split(' ')[0];

        foreach (var item in EquipmentProblem.getProblemsForEquipment(equipment))
        {
            equipmentProblemComboBox.Items.Add(item.Key);
        }
    }

    private void startTroubleshootBtn_Click(object sender, EventArgs e)
    {
        if (equipmentComboBox.SelectedItem == null || equipmentProblemComboBox.SelectedItem == null)
        {
            MessageBox.Show(this, "Please select the equipment and the problem to start troubleshooting", "Warning - INCOMPLETE SELECTION", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        equipmentComboBox.Enabled = false;
        equipmentProblemComboBox.Enabled = false;

        var equipment = equipmentComboBox.SelectedItem.ToString();
        var selectedProblem = equipmentProblemComboBox.SelectedItem.ToString();

        var description = equipmentComboBox.SelectedItem.ToString().Split(' ')[0] switch
        {
            "POS" => BuildProblemDescription(equipment, selectedProblem, EquipmentProblem.posProblems()),
            "PinPad" => BuildProblemDescription(equipment, selectedProblem, EquipmentProblem.pinpadProblems()),
            "EPS" => BuildProblemDescription(equipment, selectedProblem, EquipmentProblem.epsProblems()),
            "FCC" => BuildProblemDescription(equipment, selectedProblem, EquipmentProblem.fccProblems()),
            "MiniPOS" => BuildProblemDescription(equipment, selectedProblem, EquipmentProblem.miniPosProblems()),
            "BOS" => BuildProblemDescription(equipment, selectedProblem, EquipmentProblem.bosProblems()),
            "NETWORK" => BuildProblemDescription(equipment, selectedProblem, EquipmentProblem.networkProblems()),
            "HORUS" => BuildProblemDescription(equipment, selectedProblem, EquipmentProblem.horusProblems()),
            _ => BuildProblemDescription(equipment, selectedProblem, EquipmentProblem.otherProblems())
        };


        if (!notepad.Text.Contains("Name:"))
        {
            var siteDetails = "Name: " + siteNameTextBox.Text +
                "\nPhone: " + sitePhoneTextBox.Text;
            notepad.AppendText(siteDetails);
        }

        var template = "\n\nSite reported that "
            + description
            + ".\n\nTroubleshooting:\n";

        notepad.AppendText(template);

        startTroubleshootBtn.Enabled = false;

        startTimeLine();
    }

    private string BuildProblemDescription(string equipment, string selectedProblem, Dictionary<string, string> problems)
    {
        return string.Format(problems[selectedProblem], equipment);
    }

    private void startTimeLine()
    {
        troubleshootTimelineLabel.Visible = true;
        timelineLbl.Visible = true;
        label8.Visible = true;
        equipmentTimelineComboBox.Visible = true;
        actionTimelineComboBox.Visible = true;
        label9.Visible = true;
        addToTimelineBtn.Visible = true;


        equipmentTimelineComboBox.Items.AddRange(equipmentComboBox.Items.Cast<object>().ToArray());
        equipmentTimelineComboBox.Items.AddRange(new string[]{
          "Printer",
          "Cash drawer",
          "Scanner",
          "Customer display",
          "Switch",
          "Router",
          "Pump power cycle",
        });

        actionTimelineComboBox.Items.AddRange(new string[] {
            "Connect",
            "Restart",
            "Shut off",
            "Log off",
            "Turn off",
            "Turn on",
            "Replug cable",
            "Ping - Up",
            "Activate",
            "Deactivate",
            "Connect - Not possible",
            "Shut off - Not possible",
            "Restart - Not possible",
            "Ping - Down",
            "Turn off - Refused/Not possible",
            "Turn on - Refused/Not possible",
            "Replug cable - Refuse/Not possible",
            "Log off - Refuse/Not possible",
            }
        );
    }

    private void addToTimelineBtn_Click(object sender, EventArgs e)
    {
        var timelineEntry = "\n";

        string equipment = equipmentTimelineComboBox.SelectedItem.ToString();
        int index = actionTimelineComboBox.SelectedIndex;

        string[] actions = new[]
        {
            "Connect to {0} - done",
            "Restart {0} - done",
            "Shut off {0} - done",
            "Log off {0} - done",
            "Turn off {0} - done",
            "Turn on {0} - done",
            "Replug {0} cable - done",
            "Ping {0} - pingable",
            "Activate {0} - done",
            "Deactivate {0} - done",
            "Connect to {0} - not possible",
            "Shut off {0} - not possible",
            "Restart {0} - not possible",
            "Ping {0} - not possible",
            "Turn off {0} - not possible",
            "Turn on {0} - not possible",
            "Replug {0} cable - not possible",
            "Log off {0} - not possible"
        };


        timelineEntry += string.Format(actions[index], equipment);
        lastSelectedTroubleshootingStep = string.Format(actions[index], equipment);

        notepad.AppendText(timelineEntry);
    }

    private void siteTagBtn_Click(object sender, EventArgs e)
    {
        if (siteCodeTextBox.Text != "" && siteCodeTextBox.Text.Length == 5)
        {
            Clipboard.SetText("PTBP0" + siteCodeTextBox.Text, TextDataFormat.UnicodeText);
        }
        else
        {
            MessageBox.Show(this, "Please enter a site code to copy the tag", "Warning - BLANK CODE", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void button1_Click(object sender, EventArgs e)
    {
        notepad.AppendText("\n\nIssue solved");
    }

    private void button3_Click(object sender, EventArgs e)
    {
        notepad.AppendText("\n\nIssue persists - forwarding to Gasodata");
    }

    private void button4_Click(object sender, EventArgs e)
    {
        notepad.AppendText("\n\nIssue persists - forwarding to Necomplus");
    }

    private void button5_Click(object sender, EventArgs e)
    {
        notepad.AppendText("\n\nIssue persists - forwarding to Infosys");
    }

    private void button6_Click(object sender, EventArgs e)
    {
        notepad.AppendText("\n\nIssue not solved - forwarding to NCTT");
    }

    private void button8_Click(object sender, EventArgs e)
    {
        notepad.AppendText("\n\nInterrupted due to ");
    }

    private void button7_Click(object sender, EventArgs e)
    {
        notepad.AppendText("\n\nForwarding ticket to JIRA");
    }

    private void restartTroubleshoot_Click(object sender, EventArgs e)
    {
        troubleshootTimelineLabel.Visible = false;
        equipmentProblemComboBox.Items.Clear();
        equipmentProblemComboBox.Text = "";
        equipmentProblemComboBox.Enabled = false;
        equipmentComboBox.Enabled = true;
        timelineLbl.Visible = false;
        label8.Visible = false;
        label9.Visible = false;
        equipmentTimelineComboBox.Visible = false;
        actionTimelineComboBox.Visible = false;
        addToTimelineBtn.Visible = false;

        equipmentTimelineComboBox.Items.Clear();
        equipmentTimelineComboBox.Text = "";
        actionTimelineComboBox.Items.Clear();
        actionTimelineComboBox.Text = "";

        string fullText = notepad.Text;
        string marker = "\n\nSite reported that";
        int markerIndex = fullText.IndexOf(marker);

        if (markerIndex != -1)
        {
            notepad.Text = fullText.Substring(0, markerIndex);
        }
    }

    private void equipmentProblemComboBox_SelectionChangeCommitted(object sender, EventArgs e)
    {
        startTroubleshootBtn.Enabled = true;
    }

    private void copySiteDetailsBtn_Click(object sender, EventArgs e)
    {
        if (siteNameTextBox.Text != "" && sitePhoneTextBox.Text != "")
        {
            var template =
                "Name: " + siteNameTextBox.Text +
                "\nPhone: " + sitePhoneTextBox.Text;

            Clipboard.SetText(template);
        }
    }

    private void button9_Click(object sender, EventArgs e)
    {
        notepad.AppendText("\n\nForwarding ticket to BP RMS IT&S");
    }

    private void button2_Click(object sender, EventArgs e)
    {
        Clipboard.SetText("Resolving step: " + lastSelectedTroubleshootingStep.Split('-')[0]
            + "\nEP Followed: "
            + "\nConfirmed by: " + siteNameTextBox.Text
            + "\nProblem code updated: No");
    }

    private void commandsBtn_Click(object sender, EventArgs e)
    {
        using (Form commandDialog = new Form())
        {
            commandDialog.Text = "Command Selector";
            commandDialog.Width = 450;
            commandDialog.Height = 150;
            commandDialog.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            commandDialog.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            commandDialog.MaximizeBox = false;
            commandDialog.MinimizeBox = false;
            commandDialog.ShowInTaskbar = false;

            // 2. Create and configure the ComboBox
            System.Windows.Forms.ComboBox cb = new System.Windows.Forms.ComboBox();
            cb.Left = 20;
            cb.Top = 20;
            cb.Width = 380;
            cb.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            cb.Items.AddRange(new object[] {
                "cd Igsetude",
                "psikill",
                "psistart",
                "./kTools.exe",
                "./dbConfig.sh",
                "--------------------- LOGS -----------------------",
                "less /home/igsp/Igsetude/kEventLog/YYYYMMDD/kLog.txt",
                "less /home/igsp/Igsetude/kXMLTrace/YYYYMMDD/log_POSXX.txt",
                "----------------- EPS REPLACEMENT ----------------",
                "psql DB3500",
                "select eps_prefnumber,epi_epsid, epi_dealer from a4900_epsidentification;",
                "select * from a4900_pinpad order by ppd_prefnumber, ppd_pinpad;",
                "update a4900_batchnumber set bcn_batchnumber='XXXX';",
                "select * from a4900_batchnumber;",
                "----------------- REPLACE INI FILES ---------------",
                "rm /home/igsp/Igsetude/kFiles/kJobs.ini || touch /home/igsp/Igsetude/kFiles/kJobs.ini && echo -e '\n[000]\nFUNCTION=Automatic Batch Reports\nPERIOD=DAILY\nRUNTIME=04:00:00\nRUNCOMPLETION=2004-12-08 18:42:26\n\n[0000_0000_N]\nFUNCTION=Trigger Directory Scrutation\nPERIOD=CYCLIC\nRUNTIME=15\nRUNCOMPLETION=2004-12-08 19:09:20\n\n[0001_4900_N]\nFUNCTION=Cyclic call\nPERIOD=CYCLIC\nRUNTIME=300\nRUNCOMPLETION=2004-12-08 19:07:25\n' > /home/igsp/Igsetude/kFiles/kJobs.ini",
                "rm /home/igsp/Igsetude/kFiles/kSites.ini || touch /home/igsp/Igsetude/kFiles/kSites.ini && echo -e '\n[0001_3501]\nRUNSTARTUP=2005-06-15 14:54:10\n\n[0001_4900]\nRUNSTARTUP=2005-06-15 14:54:10\n\n[0001_4902]\nRUNSTARTUP=2005-06-15 14:54:10\n\n[0001_4905]\nRUNSTARTUP=2005-06-15 14:54:10\n' > /home/igsp/Igsetude/kFiles/kSites.ini",
            });

            // 3. Create the Button
            System.Windows.Forms.Button btnCopy = new System.Windows.Forms.Button();
            btnCopy.Text = "Copy to Clipboard";
            btnCopy.Left = 20;
            btnCopy.Top = 65;
            btnCopy.Width = 140;
            btnCopy.Height = 30;

            // 5. Handle the button click event
            btnCopy.Click += (s, args) =>
            {
                if (cb.SelectedItem != null)
                {
                    string selectedCommand = cb.SelectedItem.ToString();
                    try
                    {
                        Clipboard.SetText(selectedCommand);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Could not copy: {ex.Message}");
                    }
                }
                else
                {
                    MessageBox.Show("Please select a command first.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            };

            // 6. Add all controls to the form's control collection
            commandDialog.Controls.Add(cb);
            commandDialog.Controls.Add(btnCopy);

            // 7. Show the dialog
            commandDialog.ShowDialog(this);
        }
    }

    private void remindersBtn_Click(object sender, EventArgs e)
    {
        using (System.Windows.Forms.Form dlg = new System.Windows.Forms.Form())
        {
            dlg.Text = "Reminders";
            dlg.ClientSize = new Size(660, 560);
            dlg.Font = new Font("Segoe UI", 10f);
            dlg.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            dlg.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            dlg.MaximizeBox = false;
            dlg.MinimizeBox = false;
            dlg.ShowInTaskbar = false;

            // =====================  CREATE SECTION (top)  =====================

            // Type
            System.Windows.Forms.Label lblType = new System.Windows.Forms.Label();
            lblType.Text = "Type";
            lblType.Left = 20; lblType.Top = 23; lblType.AutoSize = true;

            System.Windows.Forms.ComboBox cmbType = new System.Windows.Forms.ComboBox();
            cmbType.Left = 120; cmbType.Top = 20; cmbType.Width = 520;
            cmbType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbType.Items.AddRange(new object[] { "Ticket", "Call", "Other" });
            cmbType.SelectedIndex = 0;

            // Phone number / ticket number (label + visibility depend on the type)
            System.Windows.Forms.Label lblRef = new System.Windows.Forms.Label();
            lblRef.Left = 20; lblRef.Top = 63; lblRef.AutoSize = true;

            System.Windows.Forms.TextBox txtRef = new System.Windows.Forms.TextBox();
            txtRef.Left = 120; txtRef.Top = 60; txtRef.Width = 520;

            // Remind in X minutes
            System.Windows.Forms.Label lblRemind = new System.Windows.Forms.Label();
            lblRemind.Text = "Remind me in";
            lblRemind.Left = 20; lblRemind.AutoSize = true;

            System.Windows.Forms.NumericUpDown nudMinutes = new System.Windows.Forms.NumericUpDown();
            nudMinutes.Left = 120; nudMinutes.Width = 70;
            nudMinutes.Minimum = 1;
            nudMinutes.Maximum = 1440;   // up to 24 hours
            nudMinutes.Value = 15;

            System.Windows.Forms.Label lblMin = new System.Windows.Forms.Label();
            lblMin.Text = "min";
            lblMin.Left = 196; lblMin.AutoSize = true;

            // Quick-pick buttons
            string[] quickLabels = { "5 min", "10 min", "30 min", "1 h" };
            int[] quickValues = { 5, 10, 30, 60 };
            System.Windows.Forms.Button[] quickButtons = new System.Windows.Forms.Button[quickLabels.Length];
            for (int i = 0; i < quickLabels.Length; i++)
            {
                int minutesValue = quickValues[i];
                System.Windows.Forms.Button b = new System.Windows.Forms.Button();
                b.Text = quickLabels[i];
                b.Left = 245 + i * 64; b.Width = 58; b.Height = 28;
                b.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
                b.FlatAppearance.BorderColor = Color.FromArgb(200, 203, 208);
                b.BackColor = Color.White;
                b.Cursor = System.Windows.Forms.Cursors.Hand;
                b.Click += (s, args) => { nudMinutes.Value = minutesValue; };
                quickButtons[i] = b;
            }

            // Shows the actual time the reminder will fire
            System.Windows.Forms.Label lblAt = new System.Windows.Forms.Label();
            lblAt.Left = 510; lblAt.AutoSize = true;
            lblAt.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            lblAt.ForeColor = Color.FromArgb(37, 99, 235);

            Action updatePreview = () =>
            {
                lblAt.Text = "at " + DateTime.Now.AddMinutes((double)nudMinutes.Value).ToString("HH:mm");
            };
            nudMinutes.ValueChanged += (s, args) => updatePreview();

            // Notes
            System.Windows.Forms.Label lblNotes = new System.Windows.Forms.Label();
            lblNotes.Text = "Notes";
            lblNotes.Left = 20; lblNotes.AutoSize = true;

            System.Windows.Forms.TextBox txtNotes = new System.Windows.Forms.TextBox();
            txtNotes.Left = 120; txtNotes.Width = 520; txtNotes.Height = 80;
            txtNotes.Multiline = true;
            txtNotes.AcceptsReturn = true;   // Enter = new line in notes
            txtNotes.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;

            // Add button
            System.Windows.Forms.Button btnSave = new System.Windows.Forms.Button();
            btnSave.Text = "Add reminder";
            btnSave.Left = 490; btnSave.Width = 150; btnSave.Height = 36;
            btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.BackColor = Color.FromArgb(37, 99, 235);
            btnSave.ForeColor = Color.White;
            btnSave.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            btnSave.Cursor = System.Windows.Forms.Cursors.Hand;

            // Shows/hides the phone / ticket field and moves the rows below it
            Action applyType = () =>
            {
                string type = cmbType.SelectedItem.ToString();
                bool showRef = (type == "Call" || type == "Ticket");

                lblRef.Visible = showRef;
                txtRef.Visible = showRef;
                lblRef.Text = (type == "Call") ? "Phone number" : "Ticket number";

                int y = showRef ? 100 : 60;   // top of the "Remind me in" row
                lblRemind.Top = y + 3;
                nudMinutes.Top = y;
                lblMin.Top = y + 3;
                foreach (System.Windows.Forms.Button b in quickButtons) b.Top = y - 2;
                lblAt.Top = y + 3;
                lblNotes.Top = y + 47;
                txtNotes.Top = y + 44;
                btnSave.Top = y + 136;
            };

            // Switching type clears the field, so a ticket number never ends up as a phone number
            cmbType.SelectedIndexChanged += (s, args) =>
            {
                txtRef.Clear();
                applyType();
            };

            // =====================  LIST SECTION (bottom)  =====================

            System.Windows.Forms.Label lblActive = new System.Windows.Forms.Label();
            lblActive.Text = "Active reminders";
            lblActive.Font = new Font("Segoe UI", 11f, FontStyle.Bold);
            lblActive.Left = 20; lblActive.Top = 290; lblActive.AutoSize = true;

            System.Windows.Forms.ListView lv = new System.Windows.Forms.ListView();
            lv.Left = 20; lv.Top = 320; lv.Width = 620; lv.Height = 175;
            lv.View = System.Windows.Forms.View.Details;
            lv.FullRowSelect = true;
            lv.MultiSelect = true;
            lv.HideSelection = false;
            lv.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            lv.Columns.Add("Type", 60);
            lv.Columns.Add("Phone / Ticket", 130);
            lv.Columns.Add("Due", 100);
            lv.Columns.Add("In", 80);
            lv.Columns.Add("Notes", 235);

            System.Windows.Forms.Label lblCount = new System.Windows.Forms.Label();
            lblCount.Left = 20; lblCount.Top = 516; lblCount.AutoSize = true;
            lblCount.ForeColor = Color.FromArgb(90, 90, 90);

            System.Windows.Forms.Button btnDelete = new System.Windows.Forms.Button();
            btnDelete.Text = "Delete selected";
            btnDelete.Left = 360; btnDelete.Top = 508; btnDelete.Width = 150; btnDelete.Height = 36;
            btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.BackColor = Color.FromArgb(220, 38, 38);
            btnDelete.ForeColor = Color.White;
            btnDelete.Cursor = System.Windows.Forms.Cursors.Hand;

            System.Windows.Forms.Button btnClose = new System.Windows.Forms.Button();
            btnClose.Text = "Close";
            btnClose.Left = 520; btnClose.Top = 508; btnClose.Width = 120; btnClose.Height = 36;
            btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnClose.FlatAppearance.BorderColor = Color.FromArgb(200, 203, 208);
            btnClose.BackColor = Color.White;
            btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;

            // ---- Rebuild the whole list (used when reminders are added/removed) ----
            Action refresh = () =>
            {
                lv.BeginUpdate();
                lv.Items.Clear();
                foreach (Reminder r in _reminders.OrderBy(x => x.DueTime))
                {
                    System.Windows.Forms.ListViewItem item = new System.Windows.Forms.ListViewItem(r.Type);
                    item.SubItems.Add(r.Reference);
                    item.SubItems.Add(r.DueTime.ToString("dd MMM HH:mm"));
                    item.SubItems.Add(FormatTimeLeft(r.DueTime));
                    item.SubItems.Add((r.Notes ?? "").Replace("\r", " ").Replace("\n", " "));
                    item.Tag = r;
                    lv.Items.Add(item);
                }
                lv.EndUpdate();
                lblCount.Text = _reminders.Count + (_reminders.Count == 1 ? " active reminder" : " active reminders");
            };

            // Keep the list in sync while the dialog is open
            // (e.g. a reminder fires, or one is snoozed back in)
            ListChangedEventHandler onChanged = (s, args) => refresh();
            _reminders.ListChanged += onChanged;

            // Every second: update the "In" column (keeps your selection intact)
            // and the "at HH:mm" preview
            System.Windows.Forms.Timer tick = new System.Windows.Forms.Timer();
            tick.Interval = 1000;
            tick.Tick += (s, args) =>
            {
                foreach (System.Windows.Forms.ListViewItem item in lv.Items)
                    item.SubItems[3].Text = FormatTimeLeft(((Reminder)item.Tag).DueTime);
                updatePreview();
            };
            tick.Start();

            // ---- Add: validates, adds to the list, clears the form for the next one ----
            btnSave.Click += (s, args) =>
            {
                string type = cmbType.SelectedItem.ToString();
                string reference = txtRef.Text.Trim();

                if (type == "Call" && !reference.Any(char.IsDigit))
                {
                    System.Windows.Forms.MessageBox.Show(dlg, "Please enter the phone number to call.", "Missing info");
                    txtRef.Focus();
                    return;
                }
                if (type == "Ticket" && reference.Length == 0)
                {
                    System.Windows.Forms.MessageBox.Show(dlg, "Please enter the ticket number.", "Missing info");
                    txtRef.Focus();
                    return;
                }
                if (type == "Other" && string.IsNullOrWhiteSpace(txtNotes.Text))
                {
                    System.Windows.Forms.MessageBox.Show(dlg, "Please write what the reminder is for in the notes.", "Missing info");
                    txtNotes.Focus();
                    return;
                }

                _reminders.Add(new Reminder
                {
                    Type = type,
                    PhoneNumber = (type == "Call") ? reference : "",
                    TicketNumber = (type == "Ticket") ? reference : "",
                    Notes = txtNotes.Text.Trim(),
                    DueTime = DateTime.Now.AddMinutes((double)nudMinutes.Value)
                });   // ListChanged triggers the list refresh

                txtRef.Clear();
                txtNotes.Clear();
                nudMinutes.Value = 15;
                if (txtRef.Visible) txtRef.Focus(); else txtNotes.Focus();
            };

            // ---- Delete selected ----
            Action deleteSelected = () =>
            {
                if (lv.SelectedItems.Count == 0)
                {
                    System.Windows.Forms.MessageBox.Show(dlg, "Select a reminder to delete first.",
                        "Nothing selected",
                        System.Windows.Forms.MessageBoxButtons.OK,
                        System.Windows.Forms.MessageBoxIcon.Information);
                    return;
                }

                string question = lv.SelectedItems.Count == 1
                    ? "Delete this reminder?"
                    : "Delete " + lv.SelectedItems.Count + " reminders?";

                if (System.Windows.Forms.MessageBox.Show(dlg, question, "Confirm delete",
                        System.Windows.Forms.MessageBoxButtons.YesNo,
                        System.Windows.Forms.MessageBoxIcon.Question) != System.Windows.Forms.DialogResult.Yes)
                    return;

                var toRemove = lv.SelectedItems.Cast<System.Windows.Forms.ListViewItem>()
                                 .Select(i => (Reminder)i.Tag).ToList();
                foreach (Reminder r in toRemove)
                    _reminders.Remove(r);
            };

            btnDelete.Click += (s, args) => deleteSelected();
            lv.KeyDown += (s, args) =>
            {
                if (args.KeyCode == System.Windows.Forms.Keys.Delete)
                    deleteSelected();
            };

            // ---- Cleanup when the dialog closes ----
            dlg.FormClosed += (s, args) =>
            {
                _reminders.ListChanged -= onChanged;
                tick.Stop();
                tick.Dispose();
            };

            dlg.Controls.Add(lblType); dlg.Controls.Add(cmbType);
            dlg.Controls.Add(lblRef); dlg.Controls.Add(txtRef);
            dlg.Controls.Add(lblRemind); dlg.Controls.Add(nudMinutes);
            dlg.Controls.Add(lblMin);
            foreach (System.Windows.Forms.Button b in quickButtons) dlg.Controls.Add(b);
            dlg.Controls.Add(lblAt);
            dlg.Controls.Add(lblNotes); dlg.Controls.Add(txtNotes);
            dlg.Controls.Add(btnSave);
            dlg.Controls.Add(lblActive); dlg.Controls.Add(lv);
            dlg.Controls.Add(lblCount); dlg.Controls.Add(btnDelete);
            dlg.Controls.Add(btnClose);

            dlg.AcceptButton = btnSave;   // Enter adds the reminder
            dlg.CancelButton = btnClose;  // Esc closes

            applyType();
            updatePreview();
            refresh();
            dlg.ShowDialog(this);
        }
    }

    // Timer tick: checks all active reminders
    private void ReminderTimer_Tick(object sender, EventArgs e)
    {
        DateTime now = DateTime.Now;
        var due = _reminders.Where(r => r.DueTime <= now).ToList();

        foreach (Reminder r in due)
        {
            // Remove BEFORE showing the alert so it can never fire twice
            _reminders.Remove(r);
            ShowReminder(r);
        }
    }

    // Snooze choices shown in the dropdown (label -> minutes)
    private static readonly string[] SnoozeLabels = { "5 minutes", "10 minutes", "15 minutes", "30 minutes", "1 hour" };
    private static readonly int[] SnoozeValues = { 5, 10, 15, 30, 60 };

    private void ShowReminder(Reminder r)
    {
        SystemSounds.Exclamation.Play();

        // Accent colour depends on the reminder type
        Color accent;
        switch (r.Type)
        {
            case "Ticket": accent = Color.FromArgb(37, 99, 235); break;   // blue
            case "Call": accent = Color.FromArgb(22, 163, 74); break;   // green
            default: accent = Color.FromArgb(234, 88, 12); break;   // orange
        }

        // Non-modal, so several reminders can be on screen at once
        System.Windows.Forms.Form alert = new System.Windows.Forms.Form();
        alert.Text = "Reminder";
        alert.ClientSize = new Size(460, 330);
        alert.BackColor = Color.White;
        alert.Font = new Font("Segoe UI", 10f);
        alert.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        alert.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        alert.MaximizeBox = false;
        alert.MinimizeBox = false;
        alert.TopMost = true;   // appear above other windows

        // ---------- Header (coloured band) ----------
        System.Windows.Forms.Panel header = new System.Windows.Forms.Panel();
        header.Left = 0; header.Top = 0; header.Width = 460; header.Height = 84;
        header.BackColor = accent;

        System.Windows.Forms.Label lblType = new System.Windows.Forms.Label();
        lblType.Text = r.Type.ToUpper() + " REMINDER";
        lblType.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
        lblType.ForeColor = Color.FromArgb(235, 240, 255);
        lblType.BackColor = Color.Transparent;
        lblType.Left = 24; lblType.Top = 16; lblType.AutoSize = true;

        System.Windows.Forms.Label lblTime = new System.Windows.Forms.Label();
        lblTime.Text = r.DueTime.ToString("HH:mm") + "   " + r.DueTime.ToString("ddd, d MMM");
        lblTime.Font = new Font("Segoe UI Semibold", 17f);
        lblTime.ForeColor = Color.White;
        lblTime.BackColor = Color.Transparent;
        lblTime.Left = 22; lblTime.Top = 38; lblTime.AutoSize = true;

        header.Controls.Add(lblType);
        header.Controls.Add(lblTime);

        // ---------- Body (phone/ticket, notes; wraps and scrolls if long) ----------
        System.Windows.Forms.FlowLayoutPanel body = new System.Windows.Forms.FlowLayoutPanel();
        body.Left = 24; body.Top = 100; body.Width = 412; body.Height = 150;
        body.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
        body.WrapContents = false;
        body.AutoScroll = true;

        // Phone number (calls) or ticket number (tickets)
        if (!string.IsNullOrWhiteSpace(r.Reference))
        {
            System.Windows.Forms.Label capRef = new System.Windows.Forms.Label();
            capRef.Text = (r.Type == "Call") ? "PHONE NUMBER" : "TICKET NUMBER";
            capRef.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
            capRef.ForeColor = Color.FromArgb(130, 130, 130);
            capRef.AutoSize = true;
            capRef.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            body.Controls.Add(capRef);

            System.Windows.Forms.Label valRef = new System.Windows.Forms.Label();
            valRef.Text = r.Reference;
            valRef.Font = new Font("Segoe UI", 18f, FontStyle.Bold);
            valRef.ForeColor = accent;
            valRef.AutoSize = true;
            valRef.MaximumSize = new Size(385, 0);
            valRef.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            body.Controls.Add(valRef);
        }

        if (!string.IsNullOrWhiteSpace(r.Notes))
        {
            System.Windows.Forms.Label capNotes = new System.Windows.Forms.Label();
            capNotes.Text = "NOTES";
            capNotes.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
            capNotes.ForeColor = Color.FromArgb(130, 130, 130);
            capNotes.AutoSize = true;
            capNotes.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            body.Controls.Add(capNotes);

            System.Windows.Forms.Label lblNotes = new System.Windows.Forms.Label();
            lblNotes.Text = r.Notes;
            lblNotes.Font = new Font("Segoe UI", 11f);
            lblNotes.ForeColor = Color.FromArgb(70, 70, 70);
            lblNotes.AutoSize = true;
            lblNotes.MaximumSize = new Size(385, 0);
            lblNotes.Margin = new System.Windows.Forms.Padding(0);
            body.Controls.Add(lblNotes);
        }

        // ---------- Footer (snooze picker + buttons) ----------
        System.Windows.Forms.Panel footer = new System.Windows.Forms.Panel();
        footer.Left = 0; footer.Top = 260; footer.Width = 460; footer.Height = 70;
        footer.BackColor = Color.FromArgb(245, 246, 248);

        System.Windows.Forms.Label lblSnooze = new System.Windows.Forms.Label();
        lblSnooze.Text = "Snooze for";
        lblSnooze.ForeColor = Color.FromArgb(90, 90, 90);
        lblSnooze.Left = 24; lblSnooze.Top = 25; lblSnooze.AutoSize = true;

        System.Windows.Forms.ComboBox cmbSnooze = new System.Windows.Forms.ComboBox();
        cmbSnooze.Left = 100; cmbSnooze.Top = 21; cmbSnooze.Width = 108;
        cmbSnooze.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        cmbSnooze.Items.AddRange(SnoozeLabels);
        cmbSnooze.SelectedIndex = 0;

        System.Windows.Forms.Button btnSnooze = new System.Windows.Forms.Button();
        btnSnooze.Text = "Snooze";
        btnSnooze.Left = 216; btnSnooze.Top = 17; btnSnooze.Width = 100; btnSnooze.Height = 36;
        btnSnooze.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnSnooze.FlatAppearance.BorderColor = Color.FromArgb(200, 203, 208);
        btnSnooze.BackColor = Color.White;
        btnSnooze.ForeColor = Color.FromArgb(40, 40, 40);
        btnSnooze.Cursor = System.Windows.Forms.Cursors.Hand;

        System.Windows.Forms.Button btnDismiss = new System.Windows.Forms.Button();
        btnDismiss.Text = "Dismiss";
        btnDismiss.Left = 324; btnDismiss.Top = 17; btnDismiss.Width = 112; btnDismiss.Height = 36;
        btnDismiss.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnDismiss.FlatAppearance.BorderSize = 0;
        btnDismiss.BackColor = accent;
        btnDismiss.ForeColor = Color.White;
        btnDismiss.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
        btnDismiss.Cursor = System.Windows.Forms.Cursors.Hand;

        footer.Controls.Add(lblSnooze);
        footer.Controls.Add(cmbSnooze);
        footer.Controls.Add(btnSnooze);
        footer.Controls.Add(btnDismiss);

        // ---------- Behaviour ----------
        btnSnooze.Click += (s, args) =>
        {
            int minutes = SnoozeValues[cmbSnooze.SelectedIndex];
            r.DueTime = DateTime.Now.AddMinutes(minutes);
            _reminders.Add(r);   // back into the active list
            alert.Close();
        };
        btnDismiss.Click += (s, args) => alert.Close();   // closing with X also dismisses

        alert.Controls.Add(header);
        alert.Controls.Add(body);
        alert.Controls.Add(footer);
        alert.AcceptButton = btnDismiss;

        alert.Show();
    }

    // "in 12m 30s", "in 2h 5m", "in 3d 4h" ...
    private static string FormatTimeLeft(DateTime due)
    {
        TimeSpan t = due - DateTime.Now;
        if (t.TotalSeconds <= 0) return "now";
        if (t.TotalDays >= 1) return (int)t.TotalDays + "d " + t.Hours + "h";
        if (t.TotalHours >= 1) return (int)t.TotalHours + "h " + t.Minutes + "m";
        return t.Minutes + "m " + t.Seconds + "s";
    }

    private void button11_Click(object sender, EventArgs e)
    {
        notepad.AppendText("\n\nForwarding to Exploitsys");
    }
}
