# RenomeadorLoteUI

Sabe aquela pasta cheia de `IMG_20261217_WA0042.jpg`, `documento_final_agora_vai_v3.pdf` ou backups com nomes aleatórios?  
O **RenomeadorLoteUI** existe para resolver isso em dois cliques — sem terminal, sem fórmula mágica e sem dor de cabeça.

Um utilitário desktop leve em **C# / WPF (.NET 8)** com visual escuro, feito para organizar sua bagunça num piscar de olhos.

---

## O que ele faz

- **Simulação antes da ação:** mostra exatamente como os nomes vão ficar *antes* de encostar em qualquer arquivo. Zero sustos.
- **Filtro por extensão:** quer renomear só os `.jpg` e deixar os vídeos quietos? Ele faz.
- **Numeração inteligente:** coloca os zeros à esquerda automaticamente conforme a quantidade de arquivos (`01`, `02`... ou `001`, `002`...).
- **Trava de segurança:** se já existir um arquivo com o mesmo nome na pasta, ele pula em vez de sobrescrever.
- **Leve e direto ao ponto:** abriu, escolheu a pasta, conferiu e renomeou.

---

## Como usar

1. Baixe o executável portátil na aba **[Releases](https://github.com/trojanBR/RenomeadorLoteUI/releases)** e abra o `RenomeadorLoteUI.exe`.
2. Clique em **Procurar** e escolha a pasta dos arquivos.
3. Digite o **Prefixo** desejado (ex.: `Viagem`, `Cliente-X`, `Foto`).
4. *(Opcional)* Informe a **Extensão** para filtrar (ex.: `.jpg`, `.png`, `.pdf`).
5. Clique em **Simular** para conferir a prévia.
6. Curtiu o resultado? Manda ver em **Renomear Agora**!

---

## Para quem quiser compilar

Se preferir gerar o executável único direto do código-fonte:

```bash
dotnet publish -c Release -r win-x64 --self-contained false -p:PublishSingleFile=true
```

**Requisitos:** Windows x64 com [.NET 8 Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/8.0).

---

## Apoiar o projeto

Se esse utilitário te poupou tempo (ou salvou uma pasta inteira do caos) e você quiser pagar um café para manter a cafeína em dia ☕:

<p align="center">
  <img width="198" height="200" alt="pix" src="https://github.com/user-attachments/assets/8dd3d825-dcf4-4ba4-82b0-309b703288b3" />
</p>

<p align="center">
  <sub>Escaneie o QR Code acima pelo app do seu banco — qualquer valor já ajuda a manter os projetos vivos!</sub>
</p>

---

## Feito por

Desenvolvido por **[trojanBR](https://github.com/trojanBR)** — entre cafés, testes de bancada e pequenos utilitários que facilitam o dia a dia.

> Gostou? Deixa uma ⭐ no repositório!
