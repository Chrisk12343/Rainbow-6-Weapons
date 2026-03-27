namespace RainbowSix
{
    partial class Maps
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
            dataGridViewMaps = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dataGridViewMaps).BeginInit();
            SuspendLayout();
            // 
            // dataGridViewMaps
            // 
            dataGridViewMaps.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewMaps.Location = new Point(148, 53);
            dataGridViewMaps.Name = "dataGridViewMaps";
            dataGridViewMaps.RowHeadersWidth = 51;
            dataGridViewMaps.Size = new Size(517, 333);
            dataGridViewMaps.TabIndex = 0;
            // 
            // Maps
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dataGridViewMaps);
            Name = "Maps";
            Text = "Maps";
            Load += Maps_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewMaps).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridViewMaps;
    }
}