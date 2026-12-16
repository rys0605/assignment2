namespace factory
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
            components = new System.ComponentModel.Container();
            startSim = new Button();
            label1 = new Label();
            timer1 = new System.Windows.Forms.Timer(components);
            lablle1 = new Label();
            label2 = new Label();
            label3 = new Label();
            createdParts = new DataGridView();
            sourcePartId = new Label();
            sourceCreatedTime = new Label();
            sourceProcessingTime = new Label();
            currentTime = new Label();
            label4 = new Label();
            srcConveyorBelt = new Label();
            SinkTime = new Label();
            progressBar1 = new ProgressBar();
            progressBar2 = new ProgressBar();
            progressBar3 = new ProgressBar();
            progressBar4 = new ProgressBar();
            progressBar5 = new ProgressBar();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            waitingList = new DataGridView();
            eqpLabel1 = new Label();
            eqpLabel2 = new Label();
            eqpLabel3 = new Label();
            eqpLabel4 = new Label();
            eqpLabel5 = new Label();
            ((System.ComponentModel.ISupportInitialize)createdParts).BeginInit();
            ((System.ComponentModel.ISupportInitialize)waitingList).BeginInit();
            SuspendLayout();
            // 
            // startSim
            // 
            startSim.AutoSize = true;
            startSim.Font = new Font("Malgun Gothic", 15F);
            startSim.Location = new Point(22, 21);
            startSim.Name = "startSim";
            startSim.Size = new Size(166, 38);
            startSim.TabIndex = 0;
            startSim.Text = "start Simulation";
            startSim.UseVisualStyleBackColor = true;
            startSim.Click += startSim_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Malgun Gothic", 20F, FontStyle.Bold);
            label1.Location = new Point(43, 103);
            label1.Name = "label1";
            label1.Size = new Size(104, 37);
            label1.TabIndex = 1;
            label1.Text = "Source";
            // 
            // lablle1
            // 
            lablle1.AutoSize = true;
            lablle1.Font = new Font("Malgun Gothic", 12F, FontStyle.Bold);
            lablle1.Location = new Point(54, 166);
            lablle1.Name = "lablle1";
            lablle1.Size = new Size(72, 21);
            lablle1.TabIndex = 2;
            lablle1.Text = "PartId : ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Malgun Gothic", 12F, FontStyle.Bold);
            label2.Location = new Point(33, 203);
            label2.Name = "label2";
            label2.Size = new Size(114, 21);
            label2.TabIndex = 3;
            label2.Text = "createdTime :";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Malgun Gothic", 12F, FontStyle.Bold);
            label3.Location = new Point(22, 241);
            label3.Name = "label3";
            label3.Size = new Size(144, 21);
            label3.TabIndex = 4;
            label3.Text = "ProcessingTime : ";
            // 
            // createdParts
            // 
            createdParts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            createdParts.Location = new Point(22, 279);
            createdParts.Name = "createdParts";
            createdParts.Size = new Size(357, 433);
            createdParts.TabIndex = 5;
            // 
            // sourcePartId
            // 
            sourcePartId.AutoSize = true;
            sourcePartId.Font = new Font("Malgun Gothic", 12F, FontStyle.Bold);
            sourcePartId.Location = new Point(132, 166);
            sourcePartId.Name = "sourcePartId";
            sourcePartId.Size = new Size(0, 21);
            sourcePartId.TabIndex = 7;
            // 
            // sourceCreatedTime
            // 
            sourceCreatedTime.AutoSize = true;
            sourceCreatedTime.Font = new Font("Malgun Gothic", 12F, FontStyle.Bold);
            sourceCreatedTime.Location = new Point(162, 203);
            sourceCreatedTime.Name = "sourceCreatedTime";
            sourceCreatedTime.Size = new Size(0, 21);
            sourceCreatedTime.TabIndex = 8;
            // 
            // sourceProcessingTime
            // 
            sourceProcessingTime.AutoSize = true;
            sourceProcessingTime.Font = new Font("Malgun Gothic", 12F, FontStyle.Bold);
            sourceProcessingTime.Location = new Point(172, 241);
            sourceProcessingTime.Name = "sourceProcessingTime";
            sourceProcessingTime.Size = new Size(0, 21);
            sourceProcessingTime.TabIndex = 9;
            // 
            // currentTime
            // 
            currentTime.AutoSize = true;
            currentTime.Font = new Font("Malgun Gothic", 20F, FontStyle.Bold);
            currentTime.Location = new Point(220, 22);
            currentTime.Name = "currentTime";
            currentTime.Size = new Size(172, 37);
            currentTime.TabIndex = 10;
            currentTime.Text = "currentTime";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Malgun Gothic", 20F, FontStyle.Bold);
            label4.Location = new Point(696, 103);
            label4.Name = "label4";
            label4.Size = new Size(155, 37);
            label4.TabIndex = 11;
            label4.Text = "Equipment";
            // 
            // srcConveyorBelt
            // 
            srcConveyorBelt.BackColor = SystemColors.ActiveCaption;
            srcConveyorBelt.Location = new Point(172, 122);
            srcConveyorBelt.Name = "srcConveyorBelt";
            srcConveyorBelt.Size = new Size(500, 5);
            srcConveyorBelt.TabIndex = 13;
            // 
            // SinkTime
            // 
            SinkTime.AutoSize = true;
            SinkTime.Font = new Font("Malgun Gothic", 20F, FontStyle.Bold);
            SinkTime.Location = new Point(411, 22);
            SinkTime.Name = "SinkTime";
            SinkTime.Size = new Size(0, 37);
            SinkTime.TabIndex = 14;
            // 
            // progressBar1
            // 
            progressBar1.Location = new Point(666, 200);
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(232, 26);
            progressBar1.TabIndex = 15;
            // 
            // progressBar2
            // 
            progressBar2.Location = new Point(666, 265);
            progressBar2.Name = "progressBar2";
            progressBar2.Size = new Size(232, 26);
            progressBar2.TabIndex = 16;
            // 
            // progressBar3
            // 
            progressBar3.Location = new Point(666, 330);
            progressBar3.Name = "progressBar3";
            progressBar3.Size = new Size(232, 26);
            progressBar3.TabIndex = 17;
            // 
            // progressBar4
            // 
            progressBar4.Location = new Point(666, 391);
            progressBar4.Name = "progressBar4";
            progressBar4.Size = new Size(232, 26);
            progressBar4.TabIndex = 18;
            // 
            // progressBar5
            // 
            progressBar5.Location = new Point(666, 453);
            progressBar5.Name = "progressBar5";
            progressBar5.Size = new Size(232, 26);
            progressBar5.TabIndex = 19;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Malgun Gothic", 12F, FontStyle.Bold);
            label5.Location = new Point(666, 176);
            label5.Name = "label5";
            label5.Size = new Size(72, 21);
            label5.TabIndex = 20;
            label5.Text = "PartId : ";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Malgun Gothic", 12F, FontStyle.Bold);
            label6.Location = new Point(666, 241);
            label6.Name = "label6";
            label6.Size = new Size(72, 21);
            label6.TabIndex = 21;
            label6.Text = "PartId : ";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Malgun Gothic", 12F, FontStyle.Bold);
            label7.Location = new Point(666, 306);
            label7.Name = "label7";
            label7.Size = new Size(72, 21);
            label7.TabIndex = 22;
            label7.Text = "PartId : ";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Malgun Gothic", 12F, FontStyle.Bold);
            label8.Location = new Point(666, 367);
            label8.Name = "label8";
            label8.Size = new Size(72, 21);
            label8.TabIndex = 23;
            label8.Text = "PartId : ";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Malgun Gothic", 12F, FontStyle.Bold);
            label9.Location = new Point(666, 429);
            label9.Name = "label9";
            label9.Size = new Size(72, 21);
            label9.TabIndex = 24;
            label9.Text = "PartId : ";
            // 
            // waitingList
            // 
            waitingList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            waitingList.Location = new Point(617, 508);
            waitingList.Name = "waitingList";
            waitingList.Size = new Size(357, 433);
            waitingList.TabIndex = 25;
            // 
            // eqpLabel1
            // 
            eqpLabel1.AutoSize = true;
            eqpLabel1.Font = new Font("Malgun Gothic", 12F, FontStyle.Bold);
            eqpLabel1.Location = new Point(735, 176);
            eqpLabel1.Name = "eqpLabel1";
            eqpLabel1.Size = new Size(0, 21);
            eqpLabel1.TabIndex = 26;
            // 
            // eqpLabel2
            // 
            eqpLabel2.AutoSize = true;
            eqpLabel2.Font = new Font("Malgun Gothic", 12F, FontStyle.Bold);
            eqpLabel2.Location = new Point(735, 241);
            eqpLabel2.Name = "eqpLabel2";
            eqpLabel2.Size = new Size(0, 21);
            eqpLabel2.TabIndex = 27;
            // 
            // eqpLabel3
            // 
            eqpLabel3.AutoSize = true;
            eqpLabel3.Font = new Font("Malgun Gothic", 12F, FontStyle.Bold);
            eqpLabel3.Location = new Point(738, 306);
            eqpLabel3.Name = "eqpLabel3";
            eqpLabel3.Size = new Size(0, 21);
            eqpLabel3.TabIndex = 28;
            // 
            // eqpLabel4
            // 
            eqpLabel4.AutoSize = true;
            eqpLabel4.Font = new Font("Malgun Gothic", 12F, FontStyle.Bold);
            eqpLabel4.Location = new Point(735, 367);
            eqpLabel4.Name = "eqpLabel4";
            eqpLabel4.Size = new Size(0, 21);
            eqpLabel4.TabIndex = 29;
            // 
            // eqpLabel5
            // 
            eqpLabel5.AutoSize = true;
            eqpLabel5.Font = new Font("Malgun Gothic", 12F, FontStyle.Bold);
            eqpLabel5.Location = new Point(735, 429);
            eqpLabel5.Name = "eqpLabel5";
            eqpLabel5.Size = new Size(0, 21);
            eqpLabel5.TabIndex = 30;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1705, 991);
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
            Controls.Add(SinkTime);
            Controls.Add(srcConveyorBelt);
            Controls.Add(label4);
            Controls.Add(currentTime);
            Controls.Add(sourceProcessingTime);
            Controls.Add(sourceCreatedTime);
            Controls.Add(sourcePartId);
            Controls.Add(createdParts);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(lablle1);
            Controls.Add(label1);
            Controls.Add(startSim);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)createdParts).EndInit();
            ((System.ComponentModel.ISupportInitialize)waitingList).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button startSim;
        private Label label1;
        private System.Windows.Forms.Timer timer1;
        private Label lablle1;
        private Label label2;
        private Label label3;
        private DataGridView createdParts;
        private Label sourcePartId;
        private Label sourceCreatedTime;
        private Label sourceProcessingTime;
        private Label currentTime;
        private Label label4;
        private Label srcConveyorBelt;
        private Label SinkTime;
        private ProgressBar progressBar1;
        private ProgressBar progressBar2;
        private ProgressBar progressBar3;
        private ProgressBar progressBar4;
        private ProgressBar progressBar5;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private DataGridView waitingList;
        private Label eqpLabel1;
        private Label eqpLabel2;
        private Label eqpLabel3;
        private Label eqpLabel4;
        private Label eqpLabel5;
    }
}
