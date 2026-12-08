namespace YMH219_Translator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            string[] diller = { "tr", "en", "de", "fr" };
            cmbKaynakDil.Items.AddRange(diller);
            cmbHedefDil.Items.AddRange(diller);
            cmbKaynakDil.SelectedIndex = 0; //tr
            cmbHedefDil.SelectedIndex = 1; //en

        }
    }
}
