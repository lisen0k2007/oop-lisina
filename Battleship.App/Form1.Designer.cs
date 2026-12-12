namespace Battleship.App
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.PictureBox boardPictureBox;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            button1 = new Button();
            boardPictureBox = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)boardPictureBox).BeginInit();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(37, 43);
            button1.Margin = new Padding(6, 6, 6, 6);
            button1.Name = "button1";
            button1.Size = new Size(279, 64);
            button1.TabIndex = 0;
            button1.Text = "Расставить флот";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // boardPictureBox
            // 
            boardPictureBox.BackColor = Color.White;
            boardPictureBox.Location = new Point(37, 128);
            boardPictureBox.Margin = new Padding(6, 6, 6, 6);
            boardPictureBox.Name = "boardPictureBox";
            boardPictureBox.Size = new Size(743, 853);
            boardPictureBox.TabIndex = 1;
            boardPictureBox.TabStop = false;
            boardPictureBox.Paint += boardPictureBox_Paint;
            boardPictureBox.MouseDown += boardPictureBox_MouseDown;
            boardPictureBox.MouseMove += boardPictureBox_MouseMove;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(2003, 1067);
            Controls.Add(boardPictureBox);
            Controls.Add(button1);
            KeyPreview = true;
            Margin = new Padding(6, 6, 6, 6);
            Name = "Form1";
            Text = "Морской бой";
            KeyDown += Form1_KeyDown;
            ((System.ComponentModel.ISupportInitialize)boardPictureBox).EndInit();
            ResumeLayout(false);
        }
    }
}