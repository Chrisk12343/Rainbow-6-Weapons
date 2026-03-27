namespace RainbowSix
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
            dataGridViewRainbow = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dataGridViewRainbow).BeginInit();
            SuspendLayout();
            // 
            // dataGridViewRainbow
            // 
            dataGridViewRainbow.BackgroundColor = SystemColors.ControlLightLight;
            dataGridViewRainbow.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewRainbow.Location = new Point(186, 49);
            dataGridViewRainbow.Name = "dataGridViewRainbow";
            dataGridViewRainbow.RowHeadersWidth = 51;
            dataGridViewRainbow.Size = new Size(432, 287);
            dataGridViewRainbow.TabIndex = 0;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlDark;
            ClientSize = new Size(800, 450);
            Controls.Add(dataGridViewRainbow);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewRainbow).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridViewRainbow;
    }
}
