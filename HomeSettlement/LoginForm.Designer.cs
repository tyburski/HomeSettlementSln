namespace HomeSettlement
{
    partial class LoginForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoginForm));
            closeButton = new Button();
            loginTextBox = new TextBox();
            passwordTextBox = new TextBox();
            loginButton = new Button();
            lblResult = new Label();
            label1 = new Label();
            label2 = new Label();
            SuspendLayout();
            // 
            // closeButton
            // 
            closeButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            closeButton.BackColor = Color.Transparent;
            closeButton.BackgroundImage = Properties.Resources.close;
            closeButton.BackgroundImageLayout = ImageLayout.Stretch;
            closeButton.Cursor = Cursors.Hand;
            closeButton.FlatStyle = FlatStyle.Popup;
            closeButton.Location = new Point(477, 4);
            closeButton.Margin = new Padding(0);
            closeButton.Name = "closeButton";
            closeButton.Size = new Size(20, 20);
            closeButton.TabIndex = 0;
            closeButton.UseVisualStyleBackColor = false;
            closeButton.Click += closeButton_Click;
            // 
            // loginTextBox
            // 
            loginTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            loginTextBox.Cursor = Cursors.IBeam;
            loginTextBox.Font = new Font("Segoe UI Light", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            loginTextBox.Location = new Point(150, 127);
            loginTextBox.Name = "loginTextBox";
            loginTextBox.PlaceholderText = "Nazwa użytkownika";
            loginTextBox.Size = new Size(193, 23);
            loginTextBox.TabIndex = 1;
            // 
            // passwordTextBox
            // 
            passwordTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            passwordTextBox.Cursor = Cursors.IBeam;
            passwordTextBox.Font = new Font("Segoe UI Light", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            passwordTextBox.Location = new Point(150, 171);
            passwordTextBox.Name = "passwordTextBox";
            passwordTextBox.PlaceholderText = "Hasło";
            passwordTextBox.Size = new Size(193, 23);
            passwordTextBox.TabIndex = 2;
            // 
            // loginButton
            // 
            loginButton.BackColor = SystemColors.ControlLightLight;
            loginButton.Cursor = Cursors.Hand;
            loginButton.FlatStyle = FlatStyle.Popup;
            loginButton.Font = new Font("Segoe UI Light", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            loginButton.Location = new Point(150, 210);
            loginButton.Name = "loginButton";
            loginButton.Size = new Size(193, 23);
            loginButton.TabIndex = 3;
            loginButton.Text = "Logowanie";
            loginButton.UseVisualStyleBackColor = false;
            loginButton.Click += loginButton_Click;
            // 
            // lblResult
            // 
            lblResult.BackColor = Color.Transparent;
            lblResult.Font = new Font("Candara Light", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblResult.Location = new Point(12, 252);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(476, 39);
            lblResult.TabIndex = 4;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI Light", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(150, 111);
            label1.Margin = new Padding(0);
            label1.Name = "label1";
            label1.Size = new Size(95, 13);
            label1.TabIndex = 5;
            label1.Text = "Nazwa użytkownika";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI Light", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(150, 155);
            label2.Margin = new Padding(0);
            label2.Name = "label2";
            label2.Size = new Size(32, 13);
            label2.TabIndex = 6;
            label2.Text = "Hasło";
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(500, 300);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(lblResult);
            Controls.Add(loginButton);
            Controls.Add(passwordTextBox);
            Controls.Add(loginTextBox);
            Controls.Add(closeButton);
            FormBorderStyle = FormBorderStyle.None;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "LoginForm";
            ShowIcon = false;
            SizeGripStyle = SizeGripStyle.Hide;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Rozliczenie Domowe";
            TopMost = true;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button closeButton;
        private TextBox loginTextBox;
        private TextBox passwordTextBox;
        private Button loginButton;
        private Label lblResult;
        private Label label1;
        private Label label2;
    }
}
