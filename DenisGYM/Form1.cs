namespace DenisGYM;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
    }
    private void btnTest_Click(object sender, EventArgs e)
    {
        using var con = DatabaseHelper.GetConnection();
        try
        {
            con.Open();
            MessageBox.Show("Conectat cu succes la " + con.DataSource);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Eroare: " + ex.Message);
        }
    }
}