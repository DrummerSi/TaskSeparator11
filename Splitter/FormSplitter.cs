namespace Splitter
{
    public partial class FormSplitter : Form
    {
        public FormSplitter()
        {
            InitializeComponent();
            DropShadow.ApplyShadows(this);
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}