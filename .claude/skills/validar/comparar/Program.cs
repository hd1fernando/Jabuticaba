extern alias antes;
extern alias depois;

using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Jobs;
using BenchmarkDotNet.Running;
using BenchmarkDotNet.Toolchains.InProcess.Emit;
using Perfolizer.Horology;

// As duas versões rodam no mesmo processo, uma logo após a outra, para que o ruído
// da máquina (turbo, temperatura, outros programas) afete ambas igualmente.
var config = DefaultConfig.Instance.AddJob(Job.Default
    .WithToolchain(InProcessEmitToolchain.Instance)
    .WithWarmupCount(5)
    .WithIterationCount(15)
    .WithIterationTime(TimeInterval.FromMilliseconds(100)));

BenchmarkRunner.Run([typeof(CompararCnpj), typeof(CompararCpf)], config);

[MemoryDiagnoser]
public class CompararCnpj
{
    [Params("02.055.097/0001-65", "78322994000150", "12.ABC.345/01DE-35", "02.055.097/0001-60")]
    public string Valor;

    [Benchmark(Baseline = true)]
    public antes::Jabuticaba.Cnpj Antes() => Valor;

    [Benchmark]
    public depois::Jabuticaba.Cnpj Depois() => Valor;
}

[MemoryDiagnoser]
public class CompararCpf
{
    [Params("529.982.247-25", "529.982.247-20")]
    public string Valor;

    [Benchmark(Baseline = true)]
    public antes::Jabuticaba.Cpf Antes() => Valor;

    [Benchmark]
    public depois::Jabuticaba.Cpf Depois() => Valor;
}
