namespace RainbowSix
{
    partial class Weapons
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
            dataGridViewWeapons = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dataGridViewWeapons).BeginInit();
            SuspendLayout();
            // 
            // dataGridViewWeapons
            // 
            dataGridViewWeapons.BackgroundColor = Color.CornflowerBlue;
            dataGridViewWeapons.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewWeapons.Location = new Point(163, 49);
            dataGridViewWeapons.Name = "dataGridViewWeapons";
            dataGridViewWeapons.RowHeadersWidth = 51;
            dataGridViewWeapons.Size = new Size(470, 332);
            dataGridViewWeapons.TabIndex = 0;
            // 
            // Weapons
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlText;
            ClientSize = new Size(800, 450);
            Controls.Add(dataGridViewWeapons);
            Name = "Weapons";
            Text = "Weapons";
            Load += Weapons_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewWeapons).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridViewWeapons;
    }
}