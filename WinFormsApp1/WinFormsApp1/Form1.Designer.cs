namespace WinFormsApp1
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
            buttonContainer = new FlowLayoutPanel();
            flowLayoutPanel2 = new FlowLayoutPanel();
            cardContainer = new FlowLayoutPanel();
            label1 = new Label();
            flowLayoutPanel2.SuspendLayout();
            SuspendLayout();
            // 
            // buttonContainer
            // 
            buttonContainer.Location = new Point(1, 1);
            buttonContainer.Name = "buttonContainer";
            buttonContainer.Size = new Size(201, 514);
            buttonContainer.TabIndex = 0;
            // 
            // flowLayoutPanel2
            // 
            flowLayoutPanel2.Controls.Add(label1);
            flowLayoutPanel2.Location = new Point(202, 1);
            flowLayoutPanel2.Name = "flowLayoutPanel2";
            flowLayoutPanel2.Size = new Size(765, 63);
            flowLayoutPanel2.TabIndex = 1;
            flowLayoutPanel2.Paint += flowLayoutPanel2_Paint;
            // 
            // cardContainer
            // 
            cardContainer.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            cardContainer.BackColor = Color.White;
            cardContainer.Location = new Point(202, 64);
            cardContainer.Name = "cardContainer";
            cardContainer.Size = new Size(765, 451);
            cardContainer.TabIndex = 2;
            // 
            // label1
            // 
            label1.BackColor = Color.White;
            label1.Location = new Point(3, 0);
            label1.Name = "label1";
            label1.Size = new Size(113, 60);
            label1.TabIndex = 0;
            label1.Text = "Main";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            label1.Click += label1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(968, 516);
            Controls.Add(cardContainer);
            Controls.Add(flowLayoutPanel2);
            Controls.Add(buttonContainer);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            flowLayoutPanel2.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private FlowLayoutPanel buttonContainer;
        private FlowLayoutPanel flowLayoutPanel2;
        private FlowLayoutPanel cardContainer;
        private Label label1;
        private Button btnMystudent;
    }
}
