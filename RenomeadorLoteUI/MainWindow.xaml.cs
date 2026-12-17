using System.IO;
using System.Windows;
using Microsoft.Win32;

namespace RenomeadorLoteUI;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void BtnProcurar_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFolderDialog
        {
            Title = "Selecione a pasta com os arquivos"
        };

        if (dialog.ShowDialog() == true)
        {
            TxtPasta.Text = dialog.FolderName;
            ProcessarArquivos(executar: false);
        }
    }

    private void BtnSimular_Click(object sender, RoutedEventArgs e)
    {
        ProcessarArquivos(executar: false);
    }

    private void BtnExecutar_Click(object sender, RoutedEventArgs e)
    {
        ProcessarArquivos(executar: true);
    }

    private void ProcessarArquivos(bool executar)
    {
        LstPrevia.Items.Clear();

        string pasta = TxtPasta.Text.Trim();
        string prefixo = TxtPrefixo.Text.Trim();
        string ext = TxtExtensao.Text.Trim();

        if (string.IsNullOrWhiteSpace(pasta) || !Directory.Exists(pasta))
        {
            TxtStatus.Text = "Selecione uma pasta válida.";
            return;
        }

        if (string.IsNullOrWhiteSpace(prefixo))
        {
            TxtStatus.Text = "Informe um prefixo antes de continuar.";
            return;
        }

        if (!string.IsNullOrWhiteSpace(ext) && !ext.StartsWith('.'))
            ext = "." + ext;

        var arquivos = Directory.GetFiles(pasta)
            .Where(f => string.IsNullOrWhiteSpace(ext) ||
                        Path.GetExtension(f).Equals(ext, StringComparison.OrdinalIgnoreCase))
            .OrderBy(f => f)
            .ToList();

        if (arquivos.Count == 0)
        {
            TxtStatus.Text = "Nenhum arquivo encontrado com esse filtro.";
            return;
        }

        int digitos = Math.Max(2, arquivos.Count.ToString().Length);
        string formato = new string('0', digitos);
        int contador = 1;
        int renomeados = 0;

        foreach (var caminhoAntigo in arquivos)
        {
            string nomeAntigo = Path.GetFileName(caminhoAntigo);
            string extensaoArquivo = Path.GetExtension(caminhoAntigo);
            string novoNome = $"{prefixo}-{contador.ToString(formato)}{extensaoArquivo}";
            string caminhoNovo = Path.Combine(pasta, novoNome);

            if (nomeAntigo.Equals(novoNome, StringComparison.OrdinalIgnoreCase))
            {
                LstPrevia.Items.Add($"[=] {nomeAntigo} (já está nesse padrão)");
                contador++;
                continue;
            }

            if (File.Exists(caminhoNovo))
            {
                LstPrevia.Items.Add($"[!] Pulado: '{novoNome}' já existe na pasta");
                contador++;
                continue;
            }

            LstPrevia.Items.Add($"{nomeAntigo}  ->  {novoNome}");

            if (executar)
            {
                File.Move(caminhoAntigo, caminhoNovo);
                renomeados++;
            }

            contador++;
        }

        TxtStatus.Text = executar
            ? $"Concluído: {renomeados} arquivo(s) renomeado(s)."
            : $"Simulação: {arquivos.Count} arquivo(s) prontos para renomear.";
    }
}