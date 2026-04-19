namespace DenisGYM;

partial class Form1
{
    private System.ComponentModel.IContainer components = null;
    private System.Windows.Forms.Button btnTest;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.btnTest = new System.Windows.Forms.Button();
        this.SuspendLayout();

        // btnTest
        this.btnTest.Location = new System.Drawing.Point(100, 100);
        this.btnTest.Size = new System.Drawing.Size(150, 40);
        this.btnTest.Text = "Testeaza conexiunea";
        this.btnTest.Click += new System.EventHandler(this.btnTest_Click);

        // Form1
        this.ClientSize = new System.Drawing.Size(400, 300);
        this.Controls.Add(this.btnTest);
        this.Text = "DenisGYM";

        this.ResumeLayout(false);
    }
}