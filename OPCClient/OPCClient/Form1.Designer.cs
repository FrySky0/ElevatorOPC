namespace OPCClient
{
    partial class Form1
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
            DiscoveryUrlCB = new TextBox();
            ConnectDisconnectBTN = new Button();
            CurrentFloorLabel = new Label();
            TargetFloorLabel = new Label();
            DirectionLabel = new Label();
            DoorOpenedLabel = new Label();
            tableLayoutPanel1 = new TableLayoutPanel();
            DoorOpenedValue = new Label();
            DirectionValue = new Label();
            CurrentFloorValue = new Label();
            TargetFloorValue = new Label();
            ElevatorImage = new PictureBox();
            tableLayoutPanel2 = new TableLayoutPanel();
            HallButton1 = new Button();
            HallButton2 = new Button();
            HallButton3 = new Button();
            HallButton4 = new Button();
            HallButton5 = new Button();
            HallButton6 = new Button();
            HallButton7 = new Button();
            HallButton8 = new Button();
            HallButton10 = new Button();
            HallButton9 = new Button();
            DebugLabel = new Label();
            tableElevatorPanel = new TableLayoutPanel();
            CabinButton2 = new Button();
            CabinButton4 = new Button();
            CabinButton3 = new Button();
            CabinButton6 = new Button();
            CabinButton5 = new Button();
            CabinButton8 = new Button();
            CabinButton7 = new Button();
            CabinButton10 = new Button();
            CabinButton9 = new Button();
            CabinButton1 = new Button();
            ElevatorPanel = new PictureBox();
            ElevatorPanelFloor = new Label();
            tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)ElevatorImage).BeginInit();
            tableLayoutPanel2.SuspendLayout();
            tableElevatorPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)ElevatorPanel).BeginInit();
            SuspendLayout();
            // 
            // DiscoveryUrlCB
            // 
            DiscoveryUrlCB.Location = new Point(12, 12);
            DiscoveryUrlCB.Name = "DiscoveryUrlCB";
            DiscoveryUrlCB.Size = new Size(162, 23);
            DiscoveryUrlCB.TabIndex = 1;
            DiscoveryUrlCB.Text = "opc.tcp://127.0.0.1:48030/";
            // 
            // ConnectDisconnectBTN
            // 
            ConnectDisconnectBTN.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 204);
            ConnectDisconnectBTN.Location = new Point(12, 41);
            ConnectDisconnectBTN.Name = "ConnectDisconnectBTN";
            ConnectDisconnectBTN.Size = new Size(91, 26);
            ConnectDisconnectBTN.TabIndex = 2;
            ConnectDisconnectBTN.Text = "Connect";
            ConnectDisconnectBTN.UseVisualStyleBackColor = true;
            ConnectDisconnectBTN.Click += ConnectDisconnectBTN_Click;
            // 
            // CurrentFloorLabel
            // 
            CurrentFloorLabel.AutoSize = true;
            CurrentFloorLabel.Location = new Point(4, 1);
            CurrentFloorLabel.Name = "CurrentFloorLabel";
            CurrentFloorLabel.Size = new Size(63, 18);
            CurrentFloorLabel.TabIndex = 3;
            CurrentFloorLabel.Text = "CurrentFloor";
            // 
            // TargetFloorLabel
            // 
            TargetFloorLabel.AutoSize = true;
            TargetFloorLabel.Location = new Point(4, 20);
            TargetFloorLabel.Name = "TargetFloorLabel";
            TargetFloorLabel.Size = new Size(67, 15);
            TargetFloorLabel.TabIndex = 4;
            TargetFloorLabel.Text = "TargetFloor";
            // 
            // DirectionLabel
            // 
            DirectionLabel.AutoSize = true;
            DirectionLabel.Location = new Point(4, 39);
            DirectionLabel.Name = "DirectionLabel";
            DirectionLabel.Size = new Size(55, 15);
            DirectionLabel.TabIndex = 5;
            DirectionLabel.Text = "Direction";
            // 
            // DoorOpenedLabel
            // 
            DoorOpenedLabel.AutoSize = true;
            DoorOpenedLabel.Location = new Point(4, 58);
            DoorOpenedLabel.Name = "DoorOpenedLabel";
            DoorOpenedLabel.Size = new Size(62, 19);
            DoorOpenedLabel.TabIndex = 6;
            DoorOpenedLabel.Text = "DoorOpened";
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.CellBorderStyle = TableLayoutPanelCellBorderStyle.Single;
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 54.6583862F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45.3416138F));
            tableLayoutPanel1.Controls.Add(DoorOpenedValue, 1, 3);
            tableLayoutPanel1.Controls.Add(DirectionValue, 1, 2);
            tableLayoutPanel1.Controls.Add(CurrentFloorLabel, 0, 0);
            tableLayoutPanel1.Controls.Add(DoorOpenedLabel, 0, 3);
            tableLayoutPanel1.Controls.Add(TargetFloorLabel, 0, 1);
            tableLayoutPanel1.Controls.Add(DirectionLabel, 0, 2);
            tableLayoutPanel1.Controls.Add(CurrentFloorValue, 1, 0);
            tableLayoutPanel1.Controls.Add(TargetFloorValue, 1, 1);
            tableLayoutPanel1.Location = new Point(12, 460);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 4;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.Size = new Size(138, 78);
            tableLayoutPanel1.TabIndex = 7;
            // 
            // DoorOpenedValue
            // 
            DoorOpenedValue.AutoSize = true;
            DoorOpenedValue.Location = new Point(78, 58);
            DoorOpenedValue.Name = "DoorOpenedValue";
            DoorOpenedValue.Size = new Size(13, 15);
            DoorOpenedValue.TabIndex = 10;
            DoorOpenedValue.Text = "0";
            // 
            // DirectionValue
            // 
            DirectionValue.AutoSize = true;
            DirectionValue.Location = new Point(78, 39);
            DirectionValue.Name = "DirectionValue";
            DirectionValue.Size = new Size(13, 15);
            DirectionValue.TabIndex = 9;
            DirectionValue.Text = "0";
            // 
            // CurrentFloorValue
            // 
            CurrentFloorValue.AutoSize = true;
            CurrentFloorValue.Location = new Point(78, 1);
            CurrentFloorValue.Name = "CurrentFloorValue";
            CurrentFloorValue.Size = new Size(13, 15);
            CurrentFloorValue.TabIndex = 7;
            CurrentFloorValue.Text = "1";
            // 
            // TargetFloorValue
            // 
            TargetFloorValue.AutoSize = true;
            TargetFloorValue.Location = new Point(78, 20);
            TargetFloorValue.Name = "TargetFloorValue";
            TargetFloorValue.Size = new Size(13, 15);
            TargetFloorValue.TabIndex = 8;
            TargetFloorValue.Text = "0";
            // 
            // ElevatorImage
            // 
            ElevatorImage.Image = Properties.Resources.elevatorClosed;
            ElevatorImage.ImageLocation = "";
            ElevatorImage.InitialImage = Properties.Resources.elevatorClosed;
            ElevatorImage.Location = new Point(204, 443);
            ElevatorImage.Name = "ElevatorImage";
            ElevatorImage.Size = new Size(54, 48);
            ElevatorImage.SizeMode = PictureBoxSizeMode.Zoom;
            ElevatorImage.TabIndex = 9;
            ElevatorImage.TabStop = false;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 1;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel2.Controls.Add(HallButton1, 0, 9);
            tableLayoutPanel2.Controls.Add(HallButton2, 0, 8);
            tableLayoutPanel2.Controls.Add(HallButton3, 0, 7);
            tableLayoutPanel2.Controls.Add(HallButton4, 0, 6);
            tableLayoutPanel2.Controls.Add(HallButton5, 0, 5);
            tableLayoutPanel2.Controls.Add(HallButton6, 0, 4);
            tableLayoutPanel2.Controls.Add(HallButton7, 0, 3);
            tableLayoutPanel2.Controls.Add(HallButton8, 0, 2);
            tableLayoutPanel2.Controls.Add(HallButton10, 0, 0);
            tableLayoutPanel2.Controls.Add(HallButton9, 1, 0);
            tableLayoutPanel2.Dock = DockStyle.Right;
            tableLayoutPanel2.Location = new Point(301, 0);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 10;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));
            tableLayoutPanel2.Size = new Size(70, 550);
            tableLayoutPanel2.TabIndex = 10;
            // 
            // HallButton1
            // 
            HallButton1.Dock = DockStyle.Fill;
            HallButton1.Location = new Point(3, 498);
            HallButton1.FlatAppearance.BorderColor = SystemColors.ActiveBorder;
            HallButton1.FlatStyle = FlatStyle.Flat;
            HallButton1.Name = "HallButton1";
            HallButton1.Size = new Size(64, 49);
            HallButton1.TabIndex = 9;
            HallButton1.Text = "Этаж 1";
            HallButton1.UseVisualStyleBackColor = true;
            HallButton1.Click += HallButton_Click;
            // 
            // HallButton2
            // 
            HallButton2.Dock = DockStyle.Fill;
            HallButton2.FlatAppearance.BorderColor = SystemColors.ActiveBorder;
            HallButton2.FlatStyle = FlatStyle.Flat;
            HallButton2.Location = new Point(3, 443);
            HallButton2.Name = "HallButton2";
            HallButton2.Size = new Size(64, 49);
            HallButton2.TabIndex = 8;
            HallButton2.Text = "Этаж 2";
            HallButton2.UseVisualStyleBackColor = true;
            HallButton2.Click += HallButton_Click;
            // 
            // HallButton3
            // 
            HallButton3.Dock = DockStyle.Fill;
            HallButton3.FlatAppearance.BorderColor = SystemColors.ActiveBorder;
            HallButton3.FlatStyle = FlatStyle.Flat;
            HallButton3.Location = new Point(3, 388);
            HallButton3.Name = "HallButton3";
            HallButton3.Size = new Size(64, 49);
            HallButton3.TabIndex = 7;
            HallButton3.Text = "Этаж 3";
            HallButton3.UseVisualStyleBackColor = true;
            HallButton3.Click += HallButton_Click;
            // 
            // HallButton4
            // 
            HallButton4.Dock = DockStyle.Fill;
            HallButton4.FlatAppearance.BorderColor = SystemColors.ActiveBorder;
            HallButton4.FlatStyle = FlatStyle.Flat;
            HallButton4.Location = new Point(3, 333);
            HallButton4.Name = "HallButton4";
            HallButton4.Size = new Size(64, 49);
            HallButton4.TabIndex = 6;
            HallButton4.Text = "Этаж 4";
            HallButton4.UseVisualStyleBackColor = true;
            HallButton4.Click += HallButton_Click;
            // 
            // HallButton5
            // 
            HallButton5.Dock = DockStyle.Fill;
            HallButton5.FlatAppearance.BorderColor = SystemColors.ActiveBorder;
            HallButton5.FlatStyle = FlatStyle.Flat;
            HallButton5.Location = new Point(3, 278);
            HallButton5.Name = "HallButton5";
            HallButton5.Size = new Size(64, 49);
            HallButton5.TabIndex = 5;
            HallButton5.Text = "Этаж 5";
            HallButton5.UseVisualStyleBackColor = true;
            HallButton5.Click += HallButton_Click;
            // 
            // HallButton6
            // 
            HallButton6.Dock = DockStyle.Fill;
            HallButton6.FlatAppearance.BorderColor = SystemColors.ActiveBorder;
            HallButton6.FlatStyle = FlatStyle.Flat;
            HallButton6.Location = new Point(3, 223);
            HallButton6.Name = "HallButton6";
            HallButton6.Size = new Size(64, 49);
            HallButton6.TabIndex = 4;
            HallButton6.Text = "Этаж 6";
            HallButton6.UseVisualStyleBackColor = true;
            HallButton6.Click += HallButton_Click;
            // 
            // HallButton7
            // 
            HallButton7.Dock = DockStyle.Fill;
            HallButton7.FlatAppearance.BorderColor = SystemColors.ActiveBorder;
            HallButton7.FlatStyle = FlatStyle.Flat;
            HallButton7.Location = new Point(3, 168);
            HallButton7.Name = "HallButton7";
            HallButton7.Size = new Size(64, 49);
            HallButton7.TabIndex = 3;
            HallButton7.Text = "Этаж 7";
            HallButton7.UseVisualStyleBackColor = true;
            HallButton7.Click += HallButton_Click;
            // 
            // HallButton8
            // 
            HallButton8.Dock = DockStyle.Fill;
            HallButton8.FlatAppearance.BorderColor = SystemColors.ActiveBorder;
            HallButton8.FlatStyle = FlatStyle.Flat;
            HallButton8.Location = new Point(3, 113);
            HallButton8.Name = "HallButton8";
            HallButton8.Size = new Size(64, 49);
            HallButton8.TabIndex = 2;
            HallButton8.Text = "Этаж 8";
            HallButton8.UseVisualStyleBackColor = true;
            HallButton8.Click += HallButton_Click;
            // 
            // HallButton10
            // 
            HallButton10.Dock = DockStyle.Fill;
            HallButton10.FlatAppearance.BorderColor = SystemColors.ActiveBorder;
            HallButton10.FlatStyle = FlatStyle.Flat;
            HallButton10.Location = new Point(3, 3);
            HallButton10.Name = "HallButton10";
            HallButton10.Size = new Size(64, 49);
            HallButton10.TabIndex = 1;
            HallButton10.Text = "Этаж 10";
            HallButton10.UseVisualStyleBackColor = true;
            HallButton10.Click += HallButton_Click;
            // 
            // HallButton9
            // 
            HallButton9.Dock = DockStyle.Fill;
            HallButton9.FlatAppearance.BorderColor = SystemColors.ActiveBorder;
            HallButton9.FlatStyle = FlatStyle.Flat;
            HallButton9.Location = new Point(3, 58);
            HallButton9.Name = "HallButton9";
            HallButton9.Size = new Size(64, 49);
            HallButton9.TabIndex = 0;
            HallButton9.Text = "Этаж 9";
            HallButton9.UseVisualStyleBackColor = true;
            HallButton9.Click += HallButton_Click;
            // 
            // DebugLabel
            // 
            DebugLabel.AutoSize = true;
            DebugLabel.Location = new Point(12, 92);
            DebugLabel.Name = "DebugLabel";
            DebugLabel.Size = new Size(42, 15);
            DebugLabel.TabIndex = 11;
            DebugLabel.Text = "Debug";
            DebugLabel.Visible = false;
            // 
            // tableElevatorPanel
            // 
            tableElevatorPanel.BackColor = Color.Transparent;
            tableElevatorPanel.ColumnCount = 2;
            tableElevatorPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableElevatorPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableElevatorPanel.Controls.Add(CabinButton2, 1, 4);
            tableElevatorPanel.Controls.Add(CabinButton4, 1, 3);
            tableElevatorPanel.Controls.Add(CabinButton3, 0, 3);
            tableElevatorPanel.Controls.Add(CabinButton6, 1, 2);
            tableElevatorPanel.Controls.Add(CabinButton5, 0, 2);
            tableElevatorPanel.Controls.Add(CabinButton8, 1, 1);
            tableElevatorPanel.Controls.Add(CabinButton7, 0, 1);
            tableElevatorPanel.Controls.Add(CabinButton10, 1, 0);
            tableElevatorPanel.Controls.Add(CabinButton9, 0, 0);
            tableElevatorPanel.Controls.Add(CabinButton1, 0, 4);
            tableElevatorPanel.Location = new Point(38, 206);
            tableElevatorPanel.Name = "tableElevatorPanel";
            tableElevatorPanel.RowCount = 5;
            tableElevatorPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableElevatorPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableElevatorPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableElevatorPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableElevatorPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableElevatorPanel.Size = new Size(87, 209);
            tableElevatorPanel.TabIndex = 12;
            // 
            // CabinButton2
            // 
            CabinButton2.AutoSize = true;
            CabinButton2.BackgroundImage = Properties.Resources.realisticButton;
            CabinButton2.BackgroundImageLayout = ImageLayout.Zoom;
            CabinButton2.Dock = DockStyle.Fill;
            CabinButton2.FlatAppearance.BorderSize = 0;
            CabinButton2.FlatStyle = FlatStyle.Flat;
            CabinButton2.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 204);
            CabinButton2.Location = new Point(43, 164);
            CabinButton2.Margin = new Padding(0);
            CabinButton2.Name = "CabinButton2";
            CabinButton2.RightToLeft = RightToLeft.Yes;
            CabinButton2.Size = new Size(44, 45);
            CabinButton2.TabIndex = 9;
            CabinButton2.Text = "2";
            CabinButton2.UseVisualStyleBackColor = true;
            CabinButton2.Click += CabinButton_Click;
            // 
            // CabinButton4
            // 
            CabinButton4.AutoSize = true;
            CabinButton4.BackgroundImage = Properties.Resources.realisticButton;
            CabinButton4.BackgroundImageLayout = ImageLayout.Zoom;
            CabinButton4.Dock = DockStyle.Fill;
            CabinButton4.FlatAppearance.BorderSize = 0;
            CabinButton4.FlatStyle = FlatStyle.Flat;
            CabinButton4.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 204);
            CabinButton4.Location = new Point(43, 123);
            CabinButton4.Margin = new Padding(0);
            CabinButton4.Name = "CabinButton4";
            CabinButton4.Size = new Size(44, 41);
            CabinButton4.TabIndex = 8;
            CabinButton4.Text = "4";
            CabinButton4.UseVisualStyleBackColor = true;
            CabinButton4.Click += CabinButton_Click;
            // 
            // CabinButton3
            // 
            CabinButton3.AutoSize = true;
            CabinButton3.BackgroundImage = Properties.Resources.realisticButton;
            CabinButton3.BackgroundImageLayout = ImageLayout.Zoom;
            CabinButton3.Dock = DockStyle.Fill;
            CabinButton3.FlatAppearance.BorderSize = 0;
            CabinButton3.FlatStyle = FlatStyle.Flat;
            CabinButton3.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 204);
            CabinButton3.Location = new Point(0, 123);
            CabinButton3.Margin = new Padding(0);
            CabinButton3.Name = "CabinButton3";
            CabinButton3.Size = new Size(43, 41);
            CabinButton3.TabIndex = 7;
            CabinButton3.Text = "3";
            CabinButton3.UseVisualStyleBackColor = true;
            CabinButton3.Click += CabinButton_Click;
            // 
            // CabinButton6
            // 
            CabinButton6.AutoSize = true;
            CabinButton6.BackgroundImage = Properties.Resources.realisticButton;
            CabinButton6.BackgroundImageLayout = ImageLayout.Zoom;
            CabinButton6.Dock = DockStyle.Fill;
            CabinButton6.FlatAppearance.BorderSize = 0;
            CabinButton6.FlatStyle = FlatStyle.Flat;
            CabinButton6.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 204);
            CabinButton6.Location = new Point(43, 82);
            CabinButton6.Margin = new Padding(0);
            CabinButton6.Name = "CabinButton6";
            CabinButton6.Size = new Size(44, 41);
            CabinButton6.TabIndex = 6;
            CabinButton6.Text = "6";
            CabinButton6.UseVisualStyleBackColor = true;
            CabinButton6.Click += CabinButton_Click;
            // 
            // CabinButton5
            // 
            CabinButton5.AutoSize = true;
            CabinButton5.BackgroundImage = Properties.Resources.realisticButton;
            CabinButton5.BackgroundImageLayout = ImageLayout.Zoom;
            CabinButton5.Dock = DockStyle.Fill;
            CabinButton5.FlatAppearance.BorderSize = 0;
            CabinButton5.FlatStyle = FlatStyle.Flat;
            CabinButton5.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 204);
            CabinButton5.Location = new Point(0, 82);
            CabinButton5.Margin = new Padding(0);
            CabinButton5.Name = "CabinButton5";
            CabinButton5.Size = new Size(43, 41);
            CabinButton5.TabIndex = 5;
            CabinButton5.Text = "5";
            CabinButton5.UseVisualStyleBackColor = true;
            CabinButton5.Click += CabinButton_Click;
            // 
            // CabinButton8
            // 
            CabinButton8.AutoSize = true;
            CabinButton8.BackgroundImage = Properties.Resources.realisticButton;
            CabinButton8.BackgroundImageLayout = ImageLayout.Zoom;
            CabinButton8.Dock = DockStyle.Fill;
            CabinButton8.FlatAppearance.BorderSize = 0;
            CabinButton8.FlatStyle = FlatStyle.Flat;
            CabinButton8.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 204);
            CabinButton8.Location = new Point(43, 41);
            CabinButton8.Margin = new Padding(0);
            CabinButton8.Name = "CabinButton8";
            CabinButton8.Size = new Size(44, 41);
            CabinButton8.TabIndex = 4;
            CabinButton8.Text = "8";
            CabinButton8.UseVisualStyleBackColor = true;
            CabinButton8.Click += CabinButton_Click;
            // 
            // CabinButton7
            // 
            CabinButton7.AutoSize = true;
            CabinButton7.BackgroundImage = Properties.Resources.realisticButton;
            CabinButton7.BackgroundImageLayout = ImageLayout.Zoom;
            CabinButton7.Dock = DockStyle.Fill;
            CabinButton7.FlatAppearance.BorderSize = 0;
            CabinButton7.FlatStyle = FlatStyle.Flat;
            CabinButton7.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 204);
            CabinButton7.Location = new Point(0, 41);
            CabinButton7.Margin = new Padding(0);
            CabinButton7.Name = "CabinButton7";
            CabinButton7.Size = new Size(43, 41);
            CabinButton7.TabIndex = 3;
            CabinButton7.Text = "7";
            CabinButton7.UseVisualStyleBackColor = true;
            CabinButton7.Click += CabinButton_Click;
            // 
            // CabinButton10
            // 
            CabinButton10.AutoSize = true;
            CabinButton10.BackgroundImage = Properties.Resources.realisticButton;
            CabinButton10.BackgroundImageLayout = ImageLayout.Zoom;
            CabinButton10.Dock = DockStyle.Fill;
            CabinButton10.FlatAppearance.BorderSize = 0;
            CabinButton10.FlatStyle = FlatStyle.Flat;
            CabinButton10.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 204);
            CabinButton10.Location = new Point(43, 0);
            CabinButton10.Margin = new Padding(0);
            CabinButton10.Name = "CabinButton10";
            CabinButton10.Size = new Size(44, 41);
            CabinButton10.TabIndex = 2;
            CabinButton10.Text = "10";
            CabinButton10.UseVisualStyleBackColor = true;
            CabinButton10.Click += CabinButton_Click;
            // 
            // CabinButton9
            // 
            CabinButton9.AutoSize = true;
            CabinButton9.BackgroundImage = Properties.Resources.realisticButton;
            CabinButton9.BackgroundImageLayout = ImageLayout.Zoom;
            CabinButton9.Dock = DockStyle.Fill;
            CabinButton9.FlatAppearance.BorderSize = 0;
            CabinButton9.FlatStyle = FlatStyle.Flat;
            CabinButton9.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 204);
            CabinButton9.Location = new Point(0, 0);
            CabinButton9.Margin = new Padding(0);
            CabinButton9.Name = "CabinButton9";
            CabinButton9.Size = new Size(43, 41);
            CabinButton9.TabIndex = 1;
            CabinButton9.Text = "9";
            CabinButton9.UseVisualStyleBackColor = true;
            CabinButton9.Click += CabinButton_Click;
            // 
            // CabinButton1
            // 
            CabinButton1.AutoSize = true;
            CabinButton1.BackgroundImage = Properties.Resources.realisticButton;
            CabinButton1.BackgroundImageLayout = ImageLayout.Zoom;
            CabinButton1.Dock = DockStyle.Fill;
            CabinButton1.FlatAppearance.BorderSize = 0;
            CabinButton1.FlatStyle = FlatStyle.Flat;
            CabinButton1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 204);
            CabinButton1.Location = new Point(0, 164);
            CabinButton1.Margin = new Padding(0);
            CabinButton1.Name = "CabinButton1";
            CabinButton1.RightToLeft = RightToLeft.Yes;
            CabinButton1.Size = new Size(43, 45);
            CabinButton1.TabIndex = 0;
            CabinButton1.Text = "1";
            CabinButton1.UseVisualStyleBackColor = true;
            CabinButton1.Click += CabinButton_Click;
            // 
            // ElevatorPanel
            // 
            ElevatorPanel.BackgroundImage = Properties.Resources.elevatorPanel;
            ElevatorPanel.BackgroundImageLayout = ImageLayout.Stretch;
            ElevatorPanel.Location = new Point(12, 125);
            ElevatorPanel.Name = "ElevatorPanel";
            ElevatorPanel.Size = new Size(138, 312);
            ElevatorPanel.TabIndex = 13;
            ElevatorPanel.TabStop = false;
            // 
            // ElevatorPanelFloor
            // 
            ElevatorPanelFloor.BackColor = Color.Transparent;
            ElevatorPanelFloor.Font = new Font("Impact", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            ElevatorPanelFloor.ForeColor = Color.LawnGreen;
            ElevatorPanelFloor.Location = new Point(71, 142);
            ElevatorPanelFloor.Name = "ElevatorPanelFloor";
            ElevatorPanelFloor.Size = new Size(53, 40);
            ElevatorPanelFloor.TabIndex = 14;
            ElevatorPanelFloor.Text = "10";
            ElevatorPanelFloor.TextAlign = ContentAlignment.MiddleRight;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            ClientSize = new Size(371, 550);
            Controls.Add(ElevatorPanelFloor);
            Controls.Add(ElevatorPanel);
            Controls.Add(tableElevatorPanel);
            Controls.Add(DebugLabel);
            Controls.Add(tableLayoutPanel2);
            Controls.Add(ElevatorImage);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(ConnectDisconnectBTN);
            Controls.Add(DiscoveryUrlCB);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            Text = "Лиифт";
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)ElevatorImage).EndInit();
            tableLayoutPanel2.ResumeLayout(false);
            tableElevatorPanel.ResumeLayout(false);
            tableElevatorPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)ElevatorPanel).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox DiscoveryUrlCB;
        private Button ConnectDisconnectBTN;
        private Label CurrentFloorLabel;
        private Label TargetFloorLabel;
        private Label DirectionLabel;
        private Label DoorOpenedLabel;
        private TableLayoutPanel tableLayoutPanel1;
        private Label DoorOpenedValue;
        private Label DirectionValue;
        private Label CurrentFloorValue;
        private Label TargetFloorValue;
        private PictureBox ElevatorImage;
        private TableLayoutPanel tableLayoutPanel2;
        private Button HallButton9;
        private Button HallButton1;
        private Button HallButton2;
        private Button HallButton3;
        private Button HallButton4;
        private Button HallButton5;
        private Button HallButton6;
        private Button HallButton7;
        private Button HallButton8;
        private Button HallButton10;
        private Label DebugLabel;
        private TableLayoutPanel tableElevatorPanel;
        private Button CabinButton1;
        private Button CabinButton2;
        private Button CabinButton4;
        private Button CabinButton3;
        private Button CabinButton6;
        private Button CabinButton5;
        private Button CabinButton8;
        private Button CabinButton7;
        private Button CabinButton10;
        private Button CabinButton9;
        private PictureBox ElevatorPanel;
        private Label ElevatorPanelFloor;
    }
}
