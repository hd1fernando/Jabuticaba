#!/usr/bin/env bash
# Roda os testes e compara o desempenho do código atual com uma referência do git.
# Uso: validar.sh [testes|performance|tudo] [referência git, padrão HEAD]
set -euo pipefail

modo="${1:-tudo}"
ref="${2:-HEAD}"
case "$modo" in testes|performance|tudo) ;; *) echo "Modo inválido: $modo" >&2; exit 2 ;; esac

aqui="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
raiz="$(git -C "$aqui" rev-parse --show-toplevel)"
cd "$raiz"

testes() {
    dotnet build test/JabuticabaTests -c Release --nologo -v quiet
    local fw versao
    for fw in net10.0 net11.0; do
        versao="${fw#net}"
        if dotnet --list-runtimes | grep -q "^Microsoft.NETCore.App ${versao%.0}\."; then
            dotnet test test/JabuticabaTests -c Release --no-build --nologo -f "$fw"
        else
            echo "AVISO: testes em $fw NÃO executados (runtime não instalado); o CI cobre essa versão."
        fi
    done
}

performance() {
    local commit tmp
    commit="$(git rev-parse --verify "$ref^{commit}")"
    tmp="$(mktemp -d)"
    trap "rm -rf '$tmp'" EXIT
    mkdir "$tmp/ref" "$tmp/atual"
    git archive "$commit" src/Jabuticaba | tar x -C "$tmp/ref"
    # Copia só os fontes, para não alterar bin/ e obj/ do projeto.
    mkdir -p "$tmp/atual/src/Jabuticaba"
    cp src/Jabuticaba/*.cs src/Jabuticaba/*.csproj "$tmp/atual/src/Jabuticaba/"
    cp -r "$aqui/comparar" "$tmp/comparar"

    local opcoes=(-c Release --nologo -v quiet -p:GeneratePackageOnBuild=false)
    dotnet build "$tmp/ref/src/Jabuticaba" "${opcoes[@]}" -f net11.0 -p:AssemblyName=JabuticabaAntes -o "$tmp/antes"
    dotnet build "$tmp/atual/src/Jabuticaba" "${opcoes[@]}" -f net11.0 -p:AssemblyName=JabuticabaDepois -o "$tmp/depois"
    dotnet build "$tmp/comparar" "${opcoes[@]}" -p:PastaAntes="$tmp/antes" -p:PastaDepois="$tmp/depois" -o "$tmp/exe"

    echo "Comparando: Antes = $ref (${commit:0:7}), Depois = código atual"
    (cd "$tmp" && dotnet exe/Comparar.dll > saida.log) || { tail -40 "$tmp/saida.log"; return 1; }
    cat "$tmp"/BenchmarkDotNet.Artifacts/results/*-report-github.md
}

if [[ "$modo" != performance ]]; then testes; fi
if [[ "$modo" != testes ]]; then performance; fi
