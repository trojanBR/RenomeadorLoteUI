@"
# RenomeadorLoteUI

Utilitário desktop leve em C# / WPF (.NET 8) para simular e renomear arquivos de uma pasta em lote com numeração sequencial.

## Como usar
1. Selecione a pasta com os arquivos.
2. Informe o prefixo e, se quiser, filtre por extensão (ex.: `.jpg`).
3. Clique em **Simular** para conferir a prévia e depois em **Renomear Agora**.
"@ | Set-Content -Path README.md -Encoding UTF8

git add README.md
git commit -m "docs: adiciona README.md"
git push
