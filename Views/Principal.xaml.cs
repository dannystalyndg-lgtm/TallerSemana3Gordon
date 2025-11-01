using System.Text.RegularExpressions;

namespace TallerSemana3Gordon.Views;

public partial class Principal : ContentPage
{
    private const decimal TasaIess = 0.0945m; // 9.45%

    public Principal()
    {
        InitializeComponent();

        pkTipo.ItemsSource = new List<string> { "CI (10)", "RUC (13)", "Pasaporte" };
        pkTipo.SelectedIndex = 0;
        dpFecha.Date = DateTime.Today;
    }

    // ===== Validaciones =====
    bool EsEmailValido(string email) =>
        !string.IsNullOrWhiteSpace(email) &&
        Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.IgnoreCase);

    bool EsSoloDigitos(string s) => s.All(char.IsDigit);

    async Task<bool> ValidarAsync()
    {
        var tipo = pkTipo.SelectedItem?.ToString() ?? "";
        var id = (txtIdent.Text ?? "").Trim();

        if (string.IsNullOrWhiteSpace(tipo)) return await Alerta("Seleccione el tipo de identificación.");
        if (string.IsNullOrWhiteSpace(id)) return await Alerta("Ingrese la identificación.");
        if (tipo.StartsWith("CI") && (!EsSoloDigitos(id) || id.Length != 10))
            return await Alerta("La CI debe tener exactamente 10 dígitos.");
        if (tipo.StartsWith("RUC") && (!EsSoloDigitos(id) || id.Length != 13))
            return await Alerta("El RUC debe tener exactamente 13 dígitos.");
        if (string.IsNullOrWhiteSpace(txtNombres.Text)) return await Alerta("Ingrese nombres.");
        if (string.IsNullOrWhiteSpace(txtApellidos.Text)) return await Alerta("Ingrese apellidos.");
        if (!EsEmailValido(txtCorreo.Text ?? "")) return await Alerta("Correo no válido.");

        if (!decimal.TryParse((txtSalario.Text ?? "").Replace(',', '.'),
            System.Globalization.NumberStyles.Any,
            System.Globalization.CultureInfo.InvariantCulture, out var salario) || salario <= 0)
            return await Alerta("Ingrese un salario válido mayor a 0.");

        return true;
    }

    Task<bool> Alerta(string msg) =>
        DisplayAlert("Validación", msg, "OK").ContinueWith(_ => false);

    // ===== Mostrar "Vista 2" (Resumen) =====
    async void BtnVisualizar_Clicked(object sender, EventArgs e)
    {
        if (!await ValidarAsync()) return;

        var tipo = pkTipo.SelectedItem?.ToString() ?? "";
        var id = (txtIdent.Text ?? "").Trim();
        var nombres = (txtNombres.Text ?? "").Trim();
        var apellidos = (txtApellidos.Text ?? "").Trim();
        var fecha = dpFecha.Date;
        var correo = (txtCorreo.Text ?? "").Trim();
        var salario = decimal.Parse((txtSalario.Text ?? "0").Replace(',', '.'),
                           System.Globalization.CultureInfo.InvariantCulture);
        var iess = Math.Round(salario * TasaIess, 2);

        // Pinta labels
        lblTipoId.Text = tipo;
        lblIdent.Text = id;
        lblNombres.Text = nombres;
        lblApellidos.Text = apellidos;
        lblFecha.Text = fecha.ToString("dd/MM/yyyy");
        lblCorreo.Text = correo;
        lblSalario.Text = salario.ToString("C2");
        lblIess.Text = iess.ToString("C2");

        frResumen.IsVisible = true; // muestra la "vista 2" debajo
    }

    // ===== Exportar a TXT =====
    async void BtnExportar_Clicked(object sender, EventArgs e)
    {
        if (!frResumen.IsVisible)
        {
            await DisplayAlert("Info", "Primero visualice el resumen.", "OK");
            return;
        }

        var contenido =
$@"Resumen de Contacto
--------------------
Identificación: {lblTipoId.Text}
Número: {lblIdent.Text}
Nombres: {lblNombres.Text}
Apellidos: {lblApellidos.Text}
Fecha: {lblFecha.Text}
Correo: {lblCorreo.Text}
Salario: {lblSalario.Text}
Aporte IESS (9.45%): {lblIess.Text}";

        var fileName = $"contacto_{DateTime.Now:yyyyMMdd_HHmmss}.txt";
        var path = Path.Combine(FileSystem.AppDataDirectory, fileName);
        File.WriteAllText(path, contenido);

        await DisplayAlert("Exportado", $"Archivo guardado en:\n{path}", "OK");

        await Share.Default.RequestAsync(new ShareFileRequest
        {
            Title = "Exportar contacto",
            File = new ShareFile(path)
        });
    }
}
