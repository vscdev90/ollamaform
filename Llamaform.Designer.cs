namespace LlamaForms
{
    partial class LlamaForm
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
            textBoxInput = new RichTextBox();
            label1 = new Label();
            label2 = new Label();
            richTextBoxChat = new RichTextBox();
            buttonSend = new Button();
            buttonAbort = new Button();
            buttonCopyAnswer = new Button();
            SuspendLayout();
            // 
            // textBoxInput
            // 
            textBoxInput.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            textBoxInput.Location = new Point(12, 27);
            textBoxInput.Name = "textBoxInput";
            textBoxInput.Size = new Size(1262, 226);
            textBoxInput.TabIndex = 0;
            textBoxInput.Text = "";
            textBoxInput.KeyDown += textBoxInput_KeyDown;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(40, 15);
            label1.TabIndex = 1;
            label1.Text = "Invoer";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 273);
            label2.Name = "label2";
            label2.Size = new Size(45, 15);
            label2.TabIndex = 2;
            label2.Text = "Uitvoer";
            // 
            // richTextBoxChat
            // 
            richTextBoxChat.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            richTextBoxChat.Location = new Point(12, 291);
            richTextBoxChat.Name = "richTextBoxChat";
            richTextBoxChat.Size = new Size(1262, 431);
            richTextBoxChat.TabIndex = 3;
            richTextBoxChat.Text = "";
            // 
            // buttonSend
            // 
            buttonSend.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonSend.Location = new Point(1065, 259);
            buttonSend.Name = "buttonSend";
            buttonSend.Size = new Size(209, 26);
            buttonSend.TabIndex = 4;
            buttonSend.Text = "Send";
            buttonSend.UseVisualStyleBackColor = true;
            buttonSend.Click += buttonSend_Click;
            // 
            // buttonAbort
            // 
            buttonAbort.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonAbort.Location = new Point(728, 259);
            buttonAbort.Name = "buttonAbort";
            buttonAbort.Size = new Size(166, 26);
            buttonAbort.TabIndex = 5;
            buttonAbort.Text = "Abort";
            buttonAbort.UseVisualStyleBackColor = true;
            buttonAbort.Click += buttonAbort_Click;
            buttonAbort.KeyDown += buttonAbort_KeyDown;
            // 
            // buttonCopyAnswer
            // 
            buttonCopyAnswer.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonCopyAnswer.Enabled = false;
            buttonCopyAnswer.Location = new Point(900, 259);
            buttonCopyAnswer.Name = "buttonCopyAnswer";
            buttonCopyAnswer.Size = new Size(159, 26);
            buttonCopyAnswer.TabIndex = 6;
            buttonCopyAnswer.Text = "Kopieer laatste antwoord";
            buttonCopyAnswer.UseVisualStyleBackColor = true;
            buttonCopyAnswer.Click += buttonCopyAnswer_Click;
            // 
            // LlamaForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1286, 734);
            Controls.Add(buttonCopyAnswer);
            Controls.Add(buttonAbort);
            Controls.Add(buttonSend);
            Controls.Add(richTextBoxChat);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(textBoxInput);
            Name = "LlamaForm";
            Text = "Llama";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private RichTextBox textBoxInput;
        private Label label1;
        private Label label2;
        private RichTextBox richTextBoxChat;
        private Button buttonSend;
        private Button buttonAbort;
        private Button buttonCopyAnswer;
    }
}
