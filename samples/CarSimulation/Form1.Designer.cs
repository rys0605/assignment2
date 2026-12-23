namespace CarSimulation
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
            parsingXml = new Button();
            SuspendLayout();
            // 
            // parsingXml
            // 
            parsingXml.Location = new Point(32, 20);
            parsingXml.Name = "parsingXml";
            parsingXml.Size = new Size(75, 23);
            parsingXml.TabIndex = 0;
            parsingXml.Text = "parsingXml";
            parsingXml.UseVisualStyleBackColor = true;
            parsingXml.Click += parsingXml_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1375, 742);
            Controls.Add(parsingXml);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
        }

        #endregion

        private Button parsingXml;
    }
}
