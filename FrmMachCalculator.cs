namespace CSHARP26041702;

public partial class FrmMachCalculator : Form
{
    public FrmMachCalculator()
    {
        InitializeComponent();
        btnCalculate.Click += BtnCalculateClick;
    }

    private void BtnCalculateClick(object? sender, EventArgs e)
    {
        bool qp = double.TryParse(txtImpactPressure.Text.Replace('.', ','), out double q);
        bool pp = double.TryParse(txtStaticPressure.Text.Replace('.', ','), out double p);

        if (!qp && !pp)
        {
            MessageBox.Show(text: "Nem megfelelő a bemeneti karakterlánc formátuma!");
            return;
        }

        double m = Math.Sqrt(5 * (Math.Pow(q / p + 1, 2.0/7.0) - 1));

        if (m < 1)
        {
            lsxResults.Items.Add($"qc = {q:000.000} p₀ = {p:000.000} Mₐ = {m:0.000}");
        }

        
    }
}
