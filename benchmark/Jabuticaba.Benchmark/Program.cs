using System.Collections.Generic;
using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Jobs;
using BenchmarkDotNet.Running;
using BenchmarkDotNet.Toolchains.InProcess.Emit;

namespace Jabuticaba.Benchmark
{
    class Program
    {
        static void Main(string[] args)
        {
#if RELEASE
            // O BenchmarkDotNet 0.15.8 ainda não reconhece o .NET 11 ao gerar um processo separado,
            // por isso a medição é feita no próprio processo.
            var config = DefaultConfig.Instance
                .AddJob(Job.Default.WithToolchain(InProcessEmitToolchain.Instance));

             var summaryCpf = BenchmarkRunner.Run<CpfBenchmarkDiagnoser>(config);
             var summaryCnpj = BenchmarkRunner.Run<CnpjBenchmarkDiagnoser>(config);
#endif

            List<IBenchmarkLocal> benchmarks = new()
            {
                new CnpjBenchmark(),
                new CpfBenchmark(),
            };

            benchmarks.ForEach(
                b => b.Executar(numeroTentativas: 1_000_000)
            );
        }
    }
}
