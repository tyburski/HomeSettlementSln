namespace HomeSettlement
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            TreeNode treeNode1 = new TreeNode("Rozliczenia");
            panel2 = new Panel();
            addGroupBtn = new Button();
            changeUserBtn = new Button();
            changePasswordBtn = new Button();
            backgroundColorBtn = new Button();
            usernameLbl = new Label();
            userPictureBox = new PictureBox();
            addColumnBtn = new Button();
            backgroundColorPnl = new FlowLayoutPanel();
            imageList1 = new ImageList(components);
            panel1 = new Panel();
            addMonthReportBtn = new Button();
            label1 = new Label();
            copyColumnsCheckBox = new CheckBox();
            monthReportsTreeView = new TreeView();
            columnsPnl = new FlowLayoutPanel();
            label2 = new Label();
            budgetTextBox = new TextBox();
            saveBudgetBtn = new Button();
            selectedNodeLbl = new Label();
            label3 = new Label();
            groupUsersFl = new FlowLayoutPanel();
            newColumnFl = new FlowLayoutPanel();
            newColumnTextBox = new TextBox();
            newColumnBtn = new Button();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)userPictureBox).BeginInit();
            panel1.SuspendLayout();
            newColumnFl.SuspendLayout();
            SuspendLayout();
            // 
            // panel2
            // 
            panel2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel2.AutoSize = true;
            panel2.BackColor = SystemColors.ActiveBorder;
            panel2.BackgroundImage = Properties.Resources.F38CMFMIBJ7447W1;
            panel2.BackgroundImageLayout = ImageLayout.Stretch;
            panel2.Controls.Add(addGroupBtn);
            panel2.Controls.Add(changeUserBtn);
            panel2.Controls.Add(changePasswordBtn);
            panel2.Controls.Add(backgroundColorBtn);
            panel2.Controls.Add(usernameLbl);
            panel2.Controls.Add(userPictureBox);
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(1264, 40);
            panel2.TabIndex = 0;
            // 
            // addGroupBtn
            // 
            addGroupBtn.BackColor = SystemColors.Control;
            addGroupBtn.BackgroundImageLayout = ImageLayout.Zoom;
            addGroupBtn.Cursor = Cursors.Hand;
            addGroupBtn.FlatStyle = FlatStyle.Popup;
            addGroupBtn.Font = new Font("Segoe UI Light", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            addGroupBtn.Image = Properties.Resources.icons8_plus_24;
            addGroupBtn.ImageAlign = ContentAlignment.MiddleLeft;
            addGroupBtn.Location = new Point(191, 7);
            addGroupBtn.Name = "addGroupBtn";
            addGroupBtn.Size = new Size(79, 25);
            addGroupBtn.TabIndex = 2;
            addGroupBtn.Text = "GRUPA";
            addGroupBtn.TextAlign = ContentAlignment.MiddleRight;
            addGroupBtn.UseVisualStyleBackColor = false;
            addGroupBtn.Click += addGroupBtn_Click;
            // 
            // changeUserBtn
            // 
            changeUserBtn.BackColor = Color.Transparent;
            changeUserBtn.BackgroundImage = Properties.Resources.exchange;
            changeUserBtn.BackgroundImageLayout = ImageLayout.Stretch;
            changeUserBtn.Cursor = Cursors.Hand;
            changeUserBtn.FlatStyle = FlatStyle.Popup;
            changeUserBtn.ForeColor = Color.Transparent;
            changeUserBtn.Location = new Point(1222, 5);
            changeUserBtn.Name = "changeUserBtn";
            changeUserBtn.Size = new Size(30, 30);
            changeUserBtn.TabIndex = 0;
            changeUserBtn.TabStop = false;
            changeUserBtn.UseVisualStyleBackColor = false;
            changeUserBtn.Click += changeUserBtn_Click;
            // 
            // changePasswordBtn
            // 
            changePasswordBtn.BackColor = SystemColors.ActiveBorder;
            changePasswordBtn.BackgroundImage = Properties.Resources.password;
            changePasswordBtn.BackgroundImageLayout = ImageLayout.Stretch;
            changePasswordBtn.Cursor = Cursors.Hand;
            changePasswordBtn.FlatStyle = FlatStyle.Popup;
            changePasswordBtn.ForeColor = Color.Transparent;
            changePasswordBtn.Location = new Point(1186, 5);
            changePasswordBtn.Name = "changePasswordBtn";
            changePasswordBtn.Size = new Size(30, 30);
            changePasswordBtn.TabIndex = 0;
            changePasswordBtn.TabStop = false;
            changePasswordBtn.UseVisualStyleBackColor = false;
            // 
            // backgroundColorBtn
            // 
            backgroundColorBtn.BackColor = SystemColors.ActiveBorder;
            backgroundColorBtn.BackgroundImage = Properties.Resources.palette;
            backgroundColorBtn.BackgroundImageLayout = ImageLayout.Stretch;
            backgroundColorBtn.Cursor = Cursors.Hand;
            backgroundColorBtn.FlatStyle = FlatStyle.Popup;
            backgroundColorBtn.ForeColor = SystemColors.ActiveBorder;
            backgroundColorBtn.Location = new Point(1150, 5);
            backgroundColorBtn.Name = "backgroundColorBtn";
            backgroundColorBtn.Size = new Size(30, 30);
            backgroundColorBtn.TabIndex = 0;
            backgroundColorBtn.TabStop = false;
            backgroundColorBtn.UseVisualStyleBackColor = false;
            backgroundColorBtn.Click += backgroundColorBtn_Click;
            // 
            // usernameLbl
            // 
            usernameLbl.AutoSize = true;
            usernameLbl.BackColor = SystemColors.ActiveBorder;
            usernameLbl.BorderStyle = BorderStyle.Fixed3D;
            usernameLbl.Font = new Font("Segoe UI Light", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            usernameLbl.Location = new Point(45, 12);
            usernameLbl.Name = "usernameLbl";
            usernameLbl.Size = new Size(58, 17);
            usernameLbl.TabIndex = 0;
            usernameLbl.Text = "username";
            usernameLbl.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // userPictureBox
            // 
            userPictureBox.BackColor = Color.Transparent;
            userPictureBox.BackgroundImageLayout = ImageLayout.Zoom;
            userPictureBox.Location = new Point(3, 4);
            userPictureBox.Name = "userPictureBox";
            userPictureBox.Size = new Size(36, 33);
            userPictureBox.TabIndex = 0;
            userPictureBox.TabStop = false;
            // 
            // addColumnBtn
            // 
            addColumnBtn.BackColor = SystemColors.Control;
            addColumnBtn.BackgroundImageLayout = ImageLayout.Zoom;
            addColumnBtn.Cursor = Cursors.Hand;
            addColumnBtn.FlatStyle = FlatStyle.Popup;
            addColumnBtn.Font = new Font("Segoe UI Light", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            addColumnBtn.Image = Properties.Resources.icons8_plus_24;
            addColumnBtn.ImageAlign = ContentAlignment.MiddleLeft;
            addColumnBtn.Location = new Point(456, 51);
            addColumnBtn.Name = "addColumnBtn";
            addColumnBtn.Size = new Size(94, 25);
            addColumnBtn.TabIndex = 3;
            addColumnBtn.Text = "KOLUMNA";
            addColumnBtn.TextAlign = ContentAlignment.MiddleRight;
            addColumnBtn.UseVisualStyleBackColor = false;
            addColumnBtn.Click += addColumnBtn_Click;
            // 
            // backgroundColorPnl
            // 
            backgroundColorPnl.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            backgroundColorPnl.BackColor = SystemColors.Control;
            backgroundColorPnl.BorderStyle = BorderStyle.FixedSingle;
            backgroundColorPnl.Location = new Point(974, 41);
            backgroundColorPnl.Name = "backgroundColorPnl";
            backgroundColorPnl.Size = new Size(192, 173);
            backgroundColorPnl.TabIndex = 2;
            // 
            // imageList1
            // 
            imageList1.ColorDepth = ColorDepth.Depth32Bit;
            imageList1.ImageStream = (ImageListStreamer)resources.GetObject("imageList1.ImageStream");
            imageList1.TransparentColor = Color.Transparent;
            imageList1.Images.SetKeyName(0, "folder.png");
            imageList1.Images.SetKeyName(1, "icons8-note-48.png");
            imageList1.Images.SetKeyName(2, "right-arrow.png");
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            panel1.BackColor = SystemColors.ActiveBorder;
            panel1.Controls.Add(addMonthReportBtn);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(copyColumnsCheckBox);
            panel1.Controls.Add(monthReportsTreeView);
            panel1.Location = new Point(0, 40);
            panel1.Name = "panel1";
            panel1.Size = new Size(190, 643);
            panel1.TabIndex = 2;
            // 
            // addMonthReportBtn
            // 
            addMonthReportBtn.BackColor = SystemColors.Control;
            addMonthReportBtn.BackgroundImageLayout = ImageLayout.Zoom;
            addMonthReportBtn.Cursor = Cursors.Hand;
            addMonthReportBtn.FlatStyle = FlatStyle.Popup;
            addMonthReportBtn.Font = new Font("Segoe UI Light", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            addMonthReportBtn.Image = Properties.Resources.icons8_plus_24;
            addMonthReportBtn.ImageAlign = ContentAlignment.MiddleLeft;
            addMonthReportBtn.Location = new Point(3, 4);
            addMonthReportBtn.Name = "addMonthReportBtn";
            addMonthReportBtn.Padding = new Padding(10, 0, 10, 0);
            addMonthReportBtn.Size = new Size(184, 25);
            addMonthReportBtn.TabIndex = 1;
            addMonthReportBtn.Text = "NOWY RAPORT";
            addMonthReportBtn.UseVisualStyleBackColor = false;
            addMonthReportBtn.Click += addMonthReportBtn_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Light", 8F);
            label1.Location = new Point(3, 58);
            label1.Name = "label1";
            label1.Size = new Size(81, 13);
            label1.TabIndex = 3;
            label1.Text = "Wybierz miesiąc";
            // 
            // copyColumnsCheckBox
            // 
            copyColumnsCheckBox.Checked = true;
            copyColumnsCheckBox.CheckState = CheckState.Checked;
            copyColumnsCheckBox.Font = new Font("Segoe UI Light", 7F);
            copyColumnsCheckBox.Location = new Point(10, 25);
            copyColumnsCheckBox.MaximumSize = new Size(180, 0);
            copyColumnsCheckBox.Name = "copyColumnsCheckBox";
            copyColumnsCheckBox.Size = new Size(148, 36);
            copyColumnsCheckBox.TabIndex = 2;
            copyColumnsCheckBox.Text = "Kopiuj prywatne kolumny z poprzedniego miesiąca";
            copyColumnsCheckBox.UseVisualStyleBackColor = true;
            // 
            // monthReportsTreeView
            // 
            monthReportsTreeView.ImageIndex = 0;
            monthReportsTreeView.ImageList = imageList1;
            monthReportsTreeView.Location = new Point(3, 72);
            monthReportsTreeView.Name = "monthReportsTreeView";
            treeNode1.Name = "mainNode";
            treeNode1.Text = "Rozliczenia";
            monthReportsTreeView.Nodes.AddRange(new TreeNode[] { treeNode1 });
            monthReportsTreeView.SelectedImageIndex = 0;
            monthReportsTreeView.Size = new Size(184, 567);
            monthReportsTreeView.TabIndex = 0;
            monthReportsTreeView.AfterSelect += monthReportsTreeView_AfterSelect;
            // 
            // columnsPnl
            // 
            columnsPnl.AutoScroll = true;
            columnsPnl.BackColor = Color.Transparent;
            columnsPnl.Location = new Point(191, 83);
            columnsPnl.Name = "columnsPnl";
            columnsPnl.Size = new Size(1073, 596);
            columnsPnl.TabIndex = 3;
            columnsPnl.WrapContents = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.FlatStyle = FlatStyle.Popup;
            label2.Font = new Font("Segoe UI Light", 7F);
            label2.Location = new Point(286, 43);
            label2.Name = "label2";
            label2.Size = new Size(90, 12);
            label2.TabIndex = 5;
            label2.Text = "Przewidziane środki:";
            label2.TextAlign = ContentAlignment.BottomLeft;
            // 
            // budgetTextBox
            // 
            budgetTextBox.BorderStyle = BorderStyle.FixedSingle;
            budgetTextBox.Cursor = Cursors.IBeam;
            budgetTextBox.Font = new Font("Segoe UI Light", 8F);
            budgetTextBox.Location = new Point(288, 54);
            budgetTextBox.Name = "budgetTextBox";
            budgetTextBox.Size = new Size(111, 22);
            budgetTextBox.TabIndex = 6;
            // 
            // saveBudgetBtn
            // 
            saveBudgetBtn.BackColor = SystemColors.Control;
            saveBudgetBtn.BackgroundImage = Properties.Resources.icons8_save_48;
            saveBudgetBtn.BackgroundImageLayout = ImageLayout.Zoom;
            saveBudgetBtn.Cursor = Cursors.Hand;
            saveBudgetBtn.FlatStyle = FlatStyle.Popup;
            saveBudgetBtn.Font = new Font("Segoe UI Light", 6.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            saveBudgetBtn.ImageAlign = ContentAlignment.TopCenter;
            saveBudgetBtn.Location = new Point(402, 54);
            saveBudgetBtn.Margin = new Padding(0);
            saveBudgetBtn.Name = "saveBudgetBtn";
            saveBudgetBtn.Size = new Size(24, 22);
            saveBudgetBtn.TabIndex = 7;
            saveBudgetBtn.TextAlign = ContentAlignment.TopCenter;
            saveBudgetBtn.UseVisualStyleBackColor = false;
            saveBudgetBtn.Click += saveBudgetBtn_Click;
            // 
            // selectedNodeLbl
            // 
            selectedNodeLbl.AutoSize = true;
            selectedNodeLbl.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            selectedNodeLbl.Location = new Point(192, 60);
            selectedNodeLbl.Name = "selectedNodeLbl";
            selectedNodeLbl.Size = new Size(43, 17);
            selectedNodeLbl.TabIndex = 9;
            selectedNodeLbl.Text = "label3";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(191, 41);
            label3.Name = "label3";
            label3.Size = new Size(65, 21);
            label3.TabIndex = 10;
            label3.Text = "Raport ";
            // 
            // groupUsersFl
            // 
            groupUsersFl.BackColor = SystemColors.Control;
            groupUsersFl.BorderStyle = BorderStyle.FixedSingle;
            groupUsersFl.Location = new Point(227, 36);
            groupUsersFl.Name = "groupUsersFl";
            groupUsersFl.Size = new Size(200, 100);
            groupUsersFl.TabIndex = 11;
            // 
            // newColumnFl
            // 
            newColumnFl.BackColor = SystemColors.Control;
            newColumnFl.BorderStyle = BorderStyle.FixedSingle;
            newColumnFl.Controls.Add(newColumnTextBox);
            newColumnFl.Controls.Add(newColumnBtn);
            newColumnFl.Location = new Point(502, 79);
            newColumnFl.Name = "newColumnFl";
            newColumnFl.Size = new Size(115, 64);
            newColumnFl.TabIndex = 12;
            // 
            // newColumnTextBox
            // 
            newColumnTextBox.Location = new Point(3, 3);
            newColumnTextBox.Name = "newColumnTextBox";
            newColumnTextBox.PlaceholderText = "Wpisz nazwę";
            newColumnTextBox.Size = new Size(105, 23);
            newColumnTextBox.TabIndex = 0;
            // 
            // newColumnBtn
            // 
            newColumnBtn.FlatStyle = FlatStyle.Popup;
            newColumnBtn.Location = new Point(3, 32);
            newColumnBtn.Name = "newColumnBtn";
            newColumnBtn.Size = new Size(105, 23);
            newColumnBtn.TabIndex = 1;
            newColumnBtn.Text = "Utwórz kolumnę";
            newColumnBtn.UseVisualStyleBackColor = true;
            newColumnBtn.Click += newColumnBtn_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            BackgroundImageLayout = ImageLayout.Center;
            ClientSize = new Size(1264, 681);
            Controls.Add(groupUsersFl);
            Controls.Add(addColumnBtn);
            Controls.Add(newColumnFl);
            Controls.Add(label3);
            Controls.Add(selectedNodeLbl);
            Controls.Add(budgetTextBox);
            Controls.Add(saveBudgetBtn);
            Controls.Add(label2);
            Controls.Add(backgroundColorPnl);
            Controls.Add(columnsPnl);
            Controls.Add(panel1);
            Controls.Add(panel2);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Rozliczenie Domowe";
            TopMost = true;
            Load += MainForm_Load;
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)userPictureBox).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            newColumnFl.ResumeLayout(false);
            newColumnFl.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel2;
        private PictureBox userPictureBox;
        private Label usernameLbl;
        private Button backgroundColorBtn;
        private Button changePasswordBtn;
        private Button changeUserBtn;
        private ImageList imageList1;
        private Panel panel1;
        private Button addMonthReportBtn;
        private TreeView monthReportsTreeView;
        private CheckBox copyColumnsCheckBox;
        private Label label1;
        private FlowLayoutPanel columnsPnl;
        private FlowLayoutPanel backgroundColorPnl;
        private Label label2;
        private TextBox budgetTextBox;
        private Button saveBudgetBtn;
        private PictureBox pictureBox1;
        private Label selectedNodeLbl;
        private Label label3;
        private Button addGroupBtn;
        private FlowLayoutPanel groupUsersFl;
        private Button addColumnBtn;
        private FlowLayoutPanel newColumnFl;
        private TextBox newColumnTextBox;
        private Button newColumnBtn;
    }
}