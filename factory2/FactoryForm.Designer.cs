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
            SinkTime = new Label();
            srcConveyorBelt = new Label();
            currentTime = new Label();
            sourceProcessingTime = new Label();
            sourceCreatedTime = new Label();
            sourcePartId = new Label();
            createdParts = new DataGridView();
            label3 = new Label();
            label2 = new Label();
            lablle1 = new Label();
            label1 = new Label();
            startSim = new Button();
            ((System.ComponentModel.ISupportInitialize)createdParts).BeginInit();
            SuspendLayout();
            // 
            // SinkTime
            // 
            SinkTime.AutoSize = true;
            SinkTime.Font = new Font("Malgun Gothic", 20F, FontStyle.Bold);
            SinkTime.Location = new Point(413, 19);
            SinkTime.Name = "SinkTime";
            SinkTime.Size = new Size(0, 37);
            SinkTime.TabIndex = 26;
            // 
            // srcConveyorBelt
            // 
            srcConveyorBelt.BackColor = SystemColors.ActiveCaption;
            srcConveyorBelt.Location = new Point(174, 119);
            srcConveyorBelt.Name = "srcConveyorBelt";
            srcConveyorBelt.Size = new Size(500, 5);
            srcConveyorBelt.TabIndex = 25;
            // 
            // currentTime
            // 
            currentTime.AutoSize = true;
            currentTime.Font = new Font("Malgun Gothic", 20F, FontStyle.Bold);
            currentTime.Location = new Point(222, 19);
            currentTime.Name = "currentTime";
            currentTime.Size = new Size(172, 37);
            currentTime.TabIndex = 24;
            currentTime.Text = "currentTime";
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
            // FactoryForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1557, 837);
            Controls.Add(SinkTime);
            Controls.Add(srcConveyorBelt);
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
            Name = "FactoryForm";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)createdParts).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label SinkTime;
        private Label srcConveyorBelt;
        private Label currentTime;
        private Label sourceProcessingTime;
        private Label sourceCreatedTime;
        private Label sourcePartId;
        private DataGridView createdParts;
        private Label label3;
        private Label label2;
        private Label lablle1;
        private Label label1;
        private Button startSim;
    }
}
