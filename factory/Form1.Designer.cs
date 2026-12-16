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
            ((System.ComponentModel.ISupportInitialize)createdParts).BeginInit();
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
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1705, 724);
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
            ((System.ComponentModel.ISupportInitialize)createdParts).EndInit();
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
    }
}
