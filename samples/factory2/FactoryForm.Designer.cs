namespace factory2
{
    partial class FactoryForm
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
            components = new System.ComponentModel.Container();
            timelbl = new Label();
            srcConveyorBelt = new Label();
            RealTime = new Label();
            sourceProcessingTime = new Label();
            sourceCreatedTime = new Label();
            sourcePartId = new Label();
            createdParts = new DataGridView();
            label3 = new Label();
            label2 = new Label();
            lablle1 = new Label();
            label1 = new Label();
            startSim = new Button();
            trackBar = new TrackBar();
            speedlbl = new Label();
            eqpLabel5 = new Label();
            eqpLabel4 = new Label();
            eqpLabel3 = new Label();
            eqpLabel2 = new Label();
            eqpLabel1 = new Label();
            waitingList = new DataGridView();
            label9 = new Label();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            progressBar5 = new ProgressBar();
            progressBar4 = new ProgressBar();
            progressBar3 = new ProgressBar();
            progressBar2 = new ProgressBar();
            progressBar1 = new ProgressBar();
            label4 = new Label();
            eqpConveyorBelt = new Label();
            label11 = new Label();
            syncList = new DataGridView();
            timer1 = new System.Windows.Forms.Timer(components);
            simTime = new Label();
            simTimelbl = new Label();
            pause = new Button();
            ((System.ComponentModel.ISupportInitialize)createdParts).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trackBar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)waitingList).BeginInit();
            ((System.ComponentModel.ISupportInitialize)syncList).BeginInit();
            SuspendLayout();
            // 
            // timelbl
            // 
            timelbl.AutoSize = true;
            timelbl.Font = new Font("Malgun Gothic", 20F, FontStyle.Bold);
            timelbl.Location = new Point(413, 19);
            timelbl.Name = "timelbl";
            timelbl.Size = new Size(0, 37);
            timelbl.TabIndex = 26;
            // 
            // srcConveyorBelt
            // 
            srcConveyorBelt.BackColor = SystemColors.ActiveCaption;
            srcConveyorBelt.Location = new Point(174, 119);
            srcConveyorBelt.Name = "srcConveyorBelt";
            srcConveyorBelt.Size = new Size(500, 5);
            srcConveyorBelt.TabIndex = 25;
            // 
            // RealTime
            // 
            RealTime.AutoSize = true;
            RealTime.Font = new Font("Malgun Gothic", 20F, FontStyle.Bold);
            RealTime.Location = new Point(222, 19);
            RealTime.Name = "RealTime";
            RealTime.Size = new Size(135, 37);
            RealTime.TabIndex = 24;
            RealTime.Text = "RealTime";
            // 
            // sourceProcessingTime
            // 
            sourceProcessingTime.AutoSize = true;
            sourceProcessingTime.Font = new Font("Malgun Gothic", 12F, FontStyle.Bold);
            sourceProcessingTime.Location = new Point(174, 238);
            sourceProcessingTime.Name = "sourceProcessingTime";
            sourceProcessingTime.Size = new Size(0, 21);
            sourceProcessingTime.TabIndex = 23;
            // 
            // sourceCreatedTime
            // 
            sourceCreatedTime.AutoSize = true;
            sourceCreatedTime.Font = new Font("Malgun Gothic", 12F, FontStyle.Bold);
            sourceCreatedTime.Location = new Point(164, 200);
            sourceCreatedTime.Name = "sourceCreatedTime";
            sourceCreatedTime.Size = new Size(0, 21);
            sourceCreatedTime.TabIndex = 22;
            // 
            // sourcePartId
            // 
            sourcePartId.AutoSize = true;
            sourcePartId.Font = new Font("Malgun Gothic", 12F, FontStyle.Bold);
            sourcePartId.Location = new Point(134, 163);
            sourcePartId.Name = "sourcePartId";
            sourcePartId.Size = new Size(0, 21);
            sourcePartId.TabIndex = 21;
            // 
            // createdParts
            // 
            createdParts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            createdParts.Location = new Point(24, 276);
            createdParts.Name = "createdParts";
            createdParts.Size = new Size(357, 433);
            createdParts.TabIndex = 20;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Malgun Gothic", 12F, FontStyle.Bold);
            label3.Location = new Point(24, 238);
            label3.Name = "label3";
            label3.Size = new Size(144, 21);
            label3.TabIndex = 19;
            label3.Text = "ProcessingTime : ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Malgun Gothic", 12F, FontStyle.Bold);
            label2.Location = new Point(35, 200);
            label2.Name = "label2";
            label2.Size = new Size(114, 21);
            label2.TabIndex = 18;
            label2.Text = "createdTime :";
            // 
            // lablle1
            // 
            lablle1.AutoSize = true;
            lablle1.Font = new Font("Malgun Gothic", 12F, FontStyle.Bold);
            lablle1.Location = new Point(56, 163);
            lablle1.Name = "lablle1";
            lablle1.Size = new Size(72, 21);
            lablle1.TabIndex = 17;
            lablle1.Text = "PartId : ";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Malgun Gothic", 20F, FontStyle.Bold);
            label1.Location = new Point(45, 100);
            label1.Name = "label1";
            label1.Size = new Size(104, 37);
            label1.TabIndex = 16;
            label1.Text = "Source";
            // 
            // startSim
            // 
            startSim.AutoSize = true;
            startSim.Font = new Font("Malgun Gothic", 15F);
            startSim.Location = new Point(24, 18);
            startSim.Name = "startSim";
            startSim.Size = new Size(166, 38);
            startSim.TabIndex = 15;
            startSim.Text = "start Simulation";
            startSim.UseVisualStyleBackColor = true;
            startSim.Click += startSim_Click;
            // 
            // trackBar
            // 
            trackBar.Location = new Point(1389, 11);
            trackBar.Name = "trackBar";
            trackBar.Size = new Size(639, 45);
            trackBar.TabIndex = 27;
            trackBar.Scroll += trackBar_Scroll;
            trackBar.MouseUp += trackBar_MouseUp;
            // 
            // speedlbl
            // 
            speedlbl.AutoSize = true;
            speedlbl.Font = new Font("Malgun Gothic", 15F, FontStyle.Bold, GraphicsUnit.Point, 129);
            speedlbl.Location = new Point(1234, 9);
            speedlbl.Name = "speedlbl";
            speedlbl.Size = new Size(90, 28);
            speedlbl.TabIndex = 28;
            speedlbl.Text = "Speed : ";
            // 
            // eqpLabel5
            // 
            eqpLabel5.AutoSize = true;
            eqpLabel5.Font = new Font("Malgun Gothic", 12F, FontStyle.Bold);
            eqpLabel5.Location = new Point(735, 427);
            eqpLabel5.Name = "eqpLabel5";
            eqpLabel5.Size = new Size(0, 21);
            eqpLabel5.TabIndex = 47;
            // 
            // eqpLabel4
            // 
            eqpLabel4.AutoSize = true;
            eqpLabel4.Font = new Font("Malgun Gothic", 12F, FontStyle.Bold);
            eqpLabel4.Location = new Point(735, 365);
            eqpLabel4.Name = "eqpLabel4";
            eqpLabel4.Size = new Size(0, 21);
            eqpLabel4.TabIndex = 46;
            // 
            // eqpLabel3
            // 
            eqpLabel3.AutoSize = true;
            eqpLabel3.Font = new Font("Malgun Gothic", 12F, FontStyle.Bold);
            eqpLabel3.Location = new Point(738, 304);
            eqpLabel3.Name = "eqpLabel3";
            eqpLabel3.Size = new Size(0, 21);
            eqpLabel3.TabIndex = 45;
            // 
            // eqpLabel2
            // 
            eqpLabel2.AutoSize = true;
            eqpLabel2.Font = new Font("Malgun Gothic", 12F, FontStyle.Bold);
            eqpLabel2.Location = new Point(735, 239);
            eqpLabel2.Name = "eqpLabel2";
            eqpLabel2.Size = new Size(0, 21);
            eqpLabel2.TabIndex = 44;
            // 
            // eqpLabel1
            // 
            eqpLabel1.AutoSize = true;
            eqpLabel1.Font = new Font("Malgun Gothic", 12F, FontStyle.Bold);
            eqpLabel1.Location = new Point(735, 174);
            eqpLabel1.Name = "eqpLabel1";
            eqpLabel1.Size = new Size(0, 21);
            eqpLabel1.TabIndex = 43;
            // 
            // waitingList
            // 
            waitingList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            waitingList.Location = new Point(617, 506);
            waitingList.Name = "waitingList";
            waitingList.Size = new Size(490, 343);
            waitingList.TabIndex = 42;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Malgun Gothic", 12F, FontStyle.Bold);
            label9.Location = new Point(666, 427);
            label9.Name = "label9";
            label9.Size = new Size(72, 21);
            label9.TabIndex = 41;
            label9.Text = "PartId : ";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Malgun Gothic", 12F, FontStyle.Bold);
            label8.Location = new Point(666, 365);
            label8.Name = "label8";
            label8.Size = new Size(72, 21);
            label8.TabIndex = 40;
            label8.Text = "PartId : ";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Malgun Gothic", 12F, FontStyle.Bold);
            label7.Location = new Point(666, 304);
            label7.Name = "label7";
            label7.Size = new Size(72, 21);
            label7.TabIndex = 39;
            label7.Text = "PartId : ";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Malgun Gothic", 12F, FontStyle.Bold);
            label6.Location = new Point(666, 239);
            label6.Name = "label6";
            label6.Size = new Size(72, 21);
            label6.TabIndex = 38;
            label6.Text = "PartId : ";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Malgun Gothic", 12F, FontStyle.Bold);
            label5.Location = new Point(666, 174);
            label5.Name = "label5";
            label5.Size = new Size(72, 21);
            label5.TabIndex = 37;
            label5.Text = "PartId : ";
            // 
            // progressBar5
            // 
            progressBar5.Location = new Point(666, 451);
            progressBar5.Name = "progressBar5";
            progressBar5.Size = new Size(232, 26);
            progressBar5.TabIndex = 36;
            // 
            // progressBar4
            // 
            progressBar4.Location = new Point(666, 389);
            progressBar4.Name = "progressBar4";
            progressBar4.Size = new Size(232, 26);
            progressBar4.TabIndex = 35;
            // 
            // progressBar3
            // 
            progressBar3.Location = new Point(666, 328);
            progressBar3.Name = "progressBar3";
            progressBar3.Size = new Size(232, 26);
            progressBar3.TabIndex = 34;
            // 
            // progressBar2
            // 
            progressBar2.Location = new Point(666, 263);
            progressBar2.Name = "progressBar2";
            progressBar2.Size = new Size(232, 26);
            progressBar2.TabIndex = 33;
            // 
            // progressBar1
            // 
            progressBar1.Location = new Point(666, 198);
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(232, 26);
            progressBar1.TabIndex = 32;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Malgun Gothic", 20F, FontStyle.Bold);
            label4.Location = new Point(706, 100);
            label4.Name = "label4";
            label4.Size = new Size(155, 37);
            label4.TabIndex = 31;
            label4.Text = "Equipment";
            // 
            // eqpConveyorBelt
            // 
            eqpConveyorBelt.BackColor = SystemColors.ActiveCaption;
            eqpConveyorBelt.Location = new Point(893, 122);
            eqpConveyorBelt.Name = "eqpConveyorBelt";
            eqpConveyorBelt.Size = new Size(500, 5);
            eqpConveyorBelt.TabIndex = 48;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Malgun Gothic", 20F, FontStyle.Bold);
            label11.Location = new Point(1428, 100);
            label11.Name = "label11";
            label11.Size = new Size(75, 37);
            label11.TabIndex = 49;
            label11.Text = "Sync";
            // 
            // syncList
            // 
            syncList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            syncList.Location = new Point(1428, 163);
            syncList.Name = "syncList";
            syncList.Size = new Size(604, 686);
            syncList.TabIndex = 50;
            // 
            // simTime
            // 
            simTime.AutoSize = true;
            simTime.Font = new Font("Malgun Gothic", 20F, FontStyle.Bold);
            simTime.Location = new Point(680, 19);
            simTime.Name = "simTime";
            simTime.Size = new Size(127, 37);
            simTime.TabIndex = 51;
            simTime.Text = "SimTime";
            // 
            // simTimelbl
            // 
            simTimelbl.AutoSize = true;
            simTimelbl.Font = new Font("Malgun Gothic", 20F, FontStyle.Bold);
            simTimelbl.Location = new Point(796, 19);
            simTimelbl.Name = "simTimelbl";
            simTimelbl.Size = new Size(0, 37);
            simTimelbl.TabIndex = 52;
            // 
            // pause
            // 
            pause.Location = new Point(1118, 12);
            pause.Name = "pause";
            pause.Size = new Size(99, 47);
            pause.TabIndex = 53;
            pause.Text = "pause";
            pause.UseVisualStyleBackColor = true;
            pause.Click += pause_Click;
            // 
            // FactoryForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(2073, 933);
            Controls.Add(pause);
            Controls.Add(simTimelbl);
            Controls.Add(simTime);
            Controls.Add(syncList);
            Controls.Add(label11);
            Controls.Add(eqpConveyorBelt);
            Controls.Add(eqpLabel5);
            Controls.Add(eqpLabel4);
            Controls.Add(eqpLabel3);
            Controls.Add(eqpLabel2);
            Controls.Add(eqpLabel1);
            Controls.Add(waitingList);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(progressBar5);
            Controls.Add(progressBar4);
            Controls.Add(progressBar3);
            Controls.Add(progressBar2);
            Controls.Add(progressBar1);
            Controls.Add(label4);
            Controls.Add(speedlbl);
            Controls.Add(trackBar);
            Controls.Add(timelbl);
            Controls.Add(srcConveyorBelt);
            Controls.Add(RealTime);
            Controls.Add(sourceProcessingTime);
            Controls.Add(sourceCreatedTime);
            Controls.Add(sourcePartId);
            Controls.Add(createdParts);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(lablle1);
            Controls.Add(label1);
            Controls.Add(startSim);
            Name = "FactoryForm";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)createdParts).EndInit();
            ((System.ComponentModel.ISupportInitialize)trackBar).EndInit();
            ((System.ComponentModel.ISupportInitialize)waitingList).EndInit();
            ((System.ComponentModel.ISupportInitialize)syncList).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label timelbl;
        private Label srcConveyorBelt;
        private Label RealTime;
        private Label sourceProcessingTime;
        private Label sourceCreatedTime;
        private Label sourcePartId;
        private DataGridView createdParts;
        private Label label3;
        private Label label2;
        private Label lablle1;
        private Label label1;
        private Button startSim;
        private TrackBar trackBar;
        private Label speedlbl;
        private Label eqpLabel5;
        private Label eqpLabel4;
        private Label eqpLabel3;
        private Label eqpLabel2;
        private Label eqpLabel1;
        private DataGridView waitingList;
        private Label label9;
        private Label label8;
        private Label label7;
        private Label label6;
        private Label label5;
        private ProgressBar progressBar5;
        private ProgressBar progressBar4;
        private ProgressBar progressBar3;
        private ProgressBar progressBar2;
        private ProgressBar progressBar1;
        private Label label4;
        private Label eqpConveyorBelt;
        private Label label11;
        private DataGridView syncList;
        private System.Windows.Forms.Timer timer1;
        private Label simTime;
        private Label simTimelbl;
        private Button pause;
    }
}
