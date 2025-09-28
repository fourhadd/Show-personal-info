namespace MPL3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string output = "";
            if (kisi.Checked)
                output += "Cinsi: Kişi" + "\n";
            if (qadin.Checked)
                output += "Cinsi: Qadin" + "\n";
            if (diger.Checked)
                output += "Cinsi: Digər" + "\n";
            output += "Bildiyi Dillər: ";
            if (csharp.Checked)
                output += "C# ";
            if (cplus.Checked)
                output += "C++ ";
            if (java.Checked)
                output += "Java " + "\n";
            output +="Olke: " +olke.SelectedItem.ToString() +"\n";
            output += "Ixtisas: "+ixtisas.SelectedItem.ToString();
            MessageBox.Show(output);

        }
    }
}
