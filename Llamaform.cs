using LLama;
using LLama.Common;
using LLama.Sampling;
using System;
using System.Drawing;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LlamaForms
{
    public partial class LlamaForm : Form
    {
        private ChatSession session;
        private InferenceParams inferenceParams;
        private CancellationTokenSource _cts;

        public LlamaForm()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
            InitializeLlm();
        }

        private void InitializeLlm()
        {
            string modelPath = @"models\llama-2-7b-chat-hf-q4_k_m.gguf";
            var modelParams = new ModelParams(modelPath)
            {
                ContextSize = 1024,
                GpuLayerCount = 0 // CPU-only
            };

            var model = LLamaWeights.LoadFromFile(modelParams);
            var context = model.CreateContext(modelParams);

            var executor = new InteractiveExecutor(context);
            var chatHistory = new ChatHistory();
            chatHistory.AddMessage(AuthorRole.System, "Je bent een behulpzame programmeerassistent. Beantwoord vragen helder en volledig.");

            session = new ChatSession(executor, chatHistory);

            inferenceParams = new InferenceParams
            {
                MaxTokens = 1000,
                AntiPrompts = new System.Collections.Generic.List<string> { "User:" },
                SamplingPipeline = new DefaultSamplingPipeline()
            };

            richTextBoxChat.AppendText("AI klaar voor chat...\n");
        }

        private void ResetSession()
        {
            var chatHistory = new ChatHistory();
            chatHistory.AddMessage(AuthorRole.System, "Je bent een behulpzame programmeerassistent. Beantwoord vragen helder en volledig.");
            session = new ChatSession(session.Executor, chatHistory);
        }

        private string _laatsteAntwoord = "";

        private async void buttonSend_Click(object sender, EventArgs e)
        {
            string prompt = textBoxInput.Text.Trim();
            if (string.IsNullOrEmpty(prompt) || session == null) return;

            // Stop vorige query
            _cts?.Cancel();
            _cts = new CancellationTokenSource();

            // Reset sessie en tekst
            ResetSession();
            richTextBoxChat.Clear();
            buttonCopyAnswer.Enabled = false; // Disable copy tijdens genereren
            _laatsteAntwoord = "";

            AppendChat($"You: {prompt}\n", Color.Black);
            textBoxInput.Clear();

            AppendChat("Assistant: ", Color.Green);

            try
            {
                await foreach (var output in session.ChatAsync(new ChatHistory.Message(AuthorRole.User, prompt), inferenceParams, _cts.Token))
                {
                    AppendChat(output, Color.Green);
                    _laatsteAntwoord += output;
                }

                AppendChat("\n");

                // Strip trailing "User:" als het voorkomt op het einde
                _laatsteAntwoord = _laatsteAntwoord.TrimEnd();
                if (_laatsteAntwoord.EndsWith("User:"))
                {
                    _laatsteAntwoord = _laatsteAntwoord.Substring(0, _laatsteAntwoord.Length - "User:".Length).TrimEnd();
                }

                // Enable knop zodra volledig antwoord is binnen
                buttonCopyAnswer.Enabled = !string.IsNullOrWhiteSpace(_laatsteAntwoord);
            }
            catch (OperationCanceledException)
            {
                AppendChat("\n[Generatie afgebroken]\n", Color.Red);
                _laatsteAntwoord = "";
                buttonCopyAnswer.Enabled = false;
            }
        }


        private void buttonAbort_Click(object sender, EventArgs e)
        {
            _cts?.Cancel();
        }

        private void AppendChat(string text, Color? color = null)
        {
            richTextBoxChat.SelectionStart = richTextBoxChat.TextLength;
            richTextBoxChat.SelectionLength = 0;

            richTextBoxChat.SelectionColor = color ?? Color.Black;
            richTextBoxChat.AppendText(text);
            richTextBoxChat.SelectionColor = richTextBoxChat.ForeColor;
            richTextBoxChat.ScrollToCaret();
        }

        private void textBoxInput_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && !e.Shift)
            {
                e.SuppressKeyPress = true; // voorkom newline
                buttonSend.PerformClick();
            }
        }

        private void buttonAbort_KeyDown(object sender, KeyEventArgs e)
        {

        }

        private DateTime _lastCtrlCTime = DateTime.MinValue;
        private const int DoubleCtrlCTimeMs = 500;

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == (Keys.Control | Keys.C))
            {
                DateTime now = DateTime.Now;
                if ((now - _lastCtrlCTime).TotalMilliseconds <= DoubleCtrlCTimeMs)
                {
                    buttonAbort.PerformClick();
                    _lastCtrlCTime = DateTime.MinValue;
                    return true;
                }
                else
                {
                    _lastCtrlCTime = now;
                    return base.ProcessCmdKey(ref msg, keyData);
                }
            }
            else if (keyData == (Keys.Alt | Keys.Enter))
            {
                // Ctrl+Enter maximaliseren
                if (this.WindowState == FormWindowState.Maximized)
                    this.WindowState = FormWindowState.Normal;
                else
                    this.WindowState = FormWindowState.Maximized;

                return true; // event afgehandeld
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void buttonCopyAnswer_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(_laatsteAntwoord))
            {
                

                Clipboard.SetText(_laatsteAntwoord.Trim());
            }
        }
    }
}