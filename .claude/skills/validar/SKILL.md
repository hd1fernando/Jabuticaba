---
name: validar
description: Roda os testes e compara o desempenho do Jabuticaba antes e depois de uma mudança. Use sempre que alterar código em src/Jabuticaba, atualizar o .NET ou preparar uma publicação, antes de dizer que a tarefa terminou ou fazer commit.
---

# Validar testes e desempenho

Desempenho e baixa alocação são o diferencial da biblioteca: uma regressão conta como defeito.

## Como rodar

```bash
.claude/skills/validar/validar.sh tudo          # testes + desempenho contra o HEAD
.claude/skills/validar/validar.sh testes        # só os testes
.claude/skills/validar/validar.sh performance main  # compara com outra referência
```

- Antes do commit, compare com `HEAD`. Depois do commit, use `HEAD~1`, `main` ou uma tag; comparar com `HEAD` sem mudanças locais só mede ruído.
- A comparação leva cerca de 40 s. Não rode builds, testes ou outros agentes ao mesmo tempo.

## Como interpretar

- **Testes:** todos devem passar. Se houver aviso de runtime ausente, diga que essa versão não foi testada localmente.
- **Allocated:** CPF e CNPJ válidos não podem alocar memória (`-`). Nos inválidos, a alocação não deve aumentar sem motivo.
- **Ratio:** `Depois` / `Antes`. Até 1,05 é ruído. Acima de 1,10, rode de novo; se repetir, é regressão: corrija ou apresente o custo ao usuário antes do commit.
- Um tipo cujo código não mudou serve de controle: se o Ratio dele se afastar de 1, a máquina está instável e a medição deve ser repetida.
- Um valor que mudou de inválido para válido (ou o contrário) não é comparável.

Informe ao usuário o total de testes e a tabela resumida de tempo e alocação.

## Ao mudar a biblioteca

- Novo formato ou tipo: inclua um caso em `comparar/Program.cs` e em `benchmark/Jabuticaba.Benchmark`. Um tipo que não existe na referência só pode entrar no comparador depois do commit.
- Antes de publicar uma versão, rode também o benchmark completo (`./executar-benchmark.sh`, alguns minutos) e atualize `benchmark/DiagnoseResult.md`.
