``` bash

// * Detailed results *
CpfBenchmarkDiagnoser.ObterCpf: Job-JWQWGO(Toolchain=InProcessEmitToolchain)
Runtime = ; GC = 
Mean = 61.921 ns, StdErr = 0.558 ns (0.90%), N = 93, StdDev = 5.377 ns
Min = 53.808 ns, Q1 = 57.586 ns, Median = 61.175 ns, Q3 = 64.873 ns, Max = 78.298 ns
IQR = 7.287 ns, LowerFence = 46.656 ns, UpperFence = 75.803 ns
ConfidenceInterval = [60.026 ns; 63.817 ns] (CI 99.9%), Margin = 1.896 ns (3.06% of Mean)
Skewness = 0.7, Kurtosis = 3.08, MValue = 3.45
-------------------- Histogram --------------------
[52.250 ns ; 54.860 ns) | @@@
[54.860 ns ; 57.976 ns) | @@@@@@@@@@@@@@@@@@@@@@@@
[57.976 ns ; 59.377 ns) | @@@@@
[59.377 ns ; 62.492 ns) | @@@@@@@@@@@@@@@@@@@@@@@@
[62.492 ns ; 65.651 ns) | @@@@@@@@@@@@@@@@@@
[65.651 ns ; 68.330 ns) | @@@@@@
[68.330 ns ; 71.445 ns) | @@@@@@@@@
[71.445 ns ; 75.029 ns) | @@
[75.029 ns ; 79.015 ns) | @@
---------------------------------------------------

CpfBenchmarkDiagnoser.CpfApenasDigitosRepetidos: Job-JWQWGO(Toolchain=InProcessEmitToolchain)
Runtime = ; GC = 
Mean = 62.443 ns, StdErr = 0.460 ns (0.74%), N = 89, StdDev = 4.340 ns
Min = 56.718 ns, Q1 = 58.887 ns, Median = 61.506 ns, Q3 = 65.291 ns, Max = 76.873 ns
IQR = 6.404 ns, LowerFence = 49.280 ns, UpperFence = 74.898 ns
ConfidenceInterval = [60.877 ns; 64.009 ns] (CI 99.9%), Margin = 1.566 ns (2.51% of Mean)
Skewness = 1.04, Kurtosis = 3.68, MValue = 2.42
-------------------- Histogram --------------------
[55.442 ns ; 57.301 ns) | @
[57.301 ns ; 60.341 ns) | @@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@
[60.341 ns ; 62.893 ns) | @@@@@@@@@@@@@@@@@@@@
[62.893 ns ; 66.342 ns) | @@@@@@@@@@@@@@@@@@@@
[66.342 ns ; 69.067 ns) | @@@@@@@
[69.067 ns ; 72.476 ns) | @@@@@
[72.476 ns ; 74.748 ns) | 
[74.748 ns ; 77.299 ns) | @@
---------------------------------------------------

CpfBenchmarkDiagnoser.CpfPrimeiroDigitoInvalido: Job-JWQWGO(Toolchain=InProcessEmitToolchain)
Runtime = ; GC = 
Mean = 79.685 ns, StdErr = 0.463 ns (0.58%), N = 41, StdDev = 2.963 ns
Min = 75.446 ns, Q1 = 77.552 ns, Median = 79.000 ns, Q3 = 81.011 ns, Max = 87.084 ns
IQR = 3.459 ns, LowerFence = 72.363 ns, UpperFence = 86.199 ns
ConfidenceInterval = [78.042 ns; 81.329 ns] (CI 99.9%), Margin = 1.643 ns (2.06% of Mean)
Skewness = 0.92, Kurtosis = 2.99, MValue = 2
-------------------- Histogram --------------------
[74.318 ns ; 76.297 ns) | @
[76.297 ns ; 78.553 ns) | @@@@@@@@@@@@@@@@@@
[78.553 ns ; 81.091 ns) | @@@@@@@@@@@@@
[81.091 ns ; 82.748 ns) | @@
[82.748 ns ; 85.542 ns) | @@@@
[85.542 ns ; 88.212 ns) | @@@
---------------------------------------------------

CpfBenchmarkDiagnoser.CpfSegundoDigitoInvalido: Job-JWQWGO(Toolchain=InProcessEmitToolchain)
Runtime = ; GC = 
Mean = 87.903 ns, StdErr = 0.732 ns (0.83%), N = 91, StdDev = 6.981 ns
Min = 77.887 ns, Q1 = 82.889 ns, Median = 84.282 ns, Q3 = 91.724 ns, Max = 109.657 ns
IQR = 8.834 ns, LowerFence = 69.637 ns, UpperFence = 104.975 ns
ConfidenceInterval = [85.413 ns; 90.393 ns] (CI 99.9%), Margin = 2.490 ns (2.83% of Mean)
Skewness = 1.13, Kurtosis = 3.45, MValue = 2.74
-------------------- Histogram --------------------
[ 75.850 ns ;  80.356 ns) | @@@
[ 80.356 ns ;  84.430 ns) | @@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@
[ 84.430 ns ;  86.454 ns) | @@@
[ 86.454 ns ;  90.529 ns) | @@@@@@@@@@@@@@@
[ 90.529 ns ;  94.955 ns) | @@@@@@@@@@@
[ 94.955 ns ;  98.572 ns) | @@
[ 98.572 ns ; 102.646 ns) | @@@@@@@@@
[102.646 ns ; 105.694 ns) | 
[105.694 ns ; 109.768 ns) | @@@
---------------------------------------------------

CpfBenchmarkDiagnoser.CpfTamanhoMenorDoQue11Digitos: Job-JWQWGO(Toolchain=InProcessEmitToolchain)
Runtime = ; GC = 
Mean = 90.393 ns, StdErr = 0.431 ns (0.48%), N = 16, StdDev = 1.723 ns
Min = 88.060 ns, Q1 = 88.945 ns, Median = 89.904 ns, Q3 = 91.591 ns, Max = 94.268 ns
IQR = 2.646 ns, LowerFence = 84.976 ns, UpperFence = 95.560 ns
ConfidenceInterval = [88.638 ns; 92.147 ns] (CI 99.9%), Margin = 1.754 ns (1.94% of Mean)
Skewness = 0.52, Kurtosis = 2.26, MValue = 2
-------------------- Histogram --------------------
[87.912 ns ; 90.866 ns) | @@@@@@@@@
[90.866 ns ; 95.166 ns) | @@@@@@@
---------------------------------------------------

CpfBenchmarkDiagnoser.CpfTamanhoMaiorDoQue11Digitos: Job-JWQWGO(Toolchain=InProcessEmitToolchain)
Runtime = ; GC = 
Mean = 97.386 ns, StdErr = 0.486 ns (0.50%), N = 18, StdDev = 2.064 ns
Min = 93.664 ns, Q1 = 96.071 ns, Median = 97.606 ns, Q3 = 98.412 ns, Max = 101.702 ns
IQR = 2.341 ns, LowerFence = 92.559 ns, UpperFence = 101.923 ns
ConfidenceInterval = [95.457 ns; 99.315 ns] (CI 99.9%), Margin = 1.929 ns (1.98% of Mean)
Skewness = 0.05, Kurtosis = 2.53, MValue = 2
-------------------- Histogram --------------------
[92.631 ns ;  95.050 ns) | @@
[95.050 ns ;  98.909 ns) | @@@@@@@@@@@@@
[98.909 ns ; 101.799 ns) | @@@
---------------------------------------------------

CpfBenchmarkDiagnoser.CpfContendoValorNaoNumerico: Job-JWQWGO(Toolchain=InProcessEmitToolchain)
Runtime = ; GC = 
Mean = 109.392 ns, StdErr = 0.619 ns (0.57%), N = 36, StdDev = 3.716 ns
Min = 101.956 ns, Q1 = 106.885 ns, Median = 108.225 ns, Q3 = 112.265 ns, Max = 116.716 ns
IQR = 5.380 ns, LowerFence = 98.816 ns, UpperFence = 120.334 ns
ConfidenceInterval = [107.168 ns; 111.617 ns] (CI 99.9%), Margin = 2.224 ns (2.03% of Mean)
Skewness = 0.26, Kurtosis = 2, MValue = 2.4
-------------------- Histogram --------------------
[101.854 ns ; 105.015 ns) | @@
[105.015 ns ; 107.969 ns) | @@@@@@@@@@@@@@@
[107.969 ns ; 111.229 ns) | @@@@@@
[111.229 ns ; 114.184 ns) | @@@@@@@@@
[114.184 ns ; 117.120 ns) | @@@@
---------------------------------------------------

// * Summary *

BenchmarkDotNet v0.15.8, Linux Manjaro Linux
11th Gen Intel Core i5-1135G7 2.40GHz (Max: 1,825.47GHz), 1 CPU, 8 logical and 4 physical cores
.NET SDK 11.0.101
  [Host] : .NET 11.0.1 (11.0.1, 42.42.42.42424), X64 RyuJIT x86-64-v4

Toolchain=InProcessEmitToolchain  

| Method                        | Mean      | Error    | StdDev   | Median    | Rank | Gen0   | Allocated |
|------------------------------ |----------:|---------:|---------:|----------:|-----:|-------:|----------:|
| ObterCpf                      |  61.92 ns | 1.896 ns | 5.377 ns |  61.17 ns |    1 |      - |         - |
| CpfApenasDigitosRepetidos     |  62.44 ns | 1.566 ns | 4.340 ns |  61.51 ns |    1 |      - |         - |
| CpfPrimeiroDigitoInvalido     |  79.69 ns | 1.643 ns | 2.963 ns |  79.00 ns |    2 | 0.0210 |      88 B |
| CpfSegundoDigitoInvalido      |  87.90 ns | 2.490 ns | 6.981 ns |  84.28 ns |    3 | 0.0210 |      88 B |
| CpfTamanhoMenorDoQue11Digitos |  90.39 ns | 1.754 ns | 1.723 ns |  89.90 ns |    3 | 0.0305 |     128 B |
| CpfTamanhoMaiorDoQue11Digitos |  97.39 ns | 1.929 ns | 2.064 ns |  97.61 ns |    4 | 0.0324 |     136 B |
| CpfContendoValorNaoNumerico   | 109.39 ns | 2.224 ns | 3.716 ns | 108.22 ns |    5 | 0.0572 |     240 B |

// * Warnings *
MultimodalDistribution
  CpfBenchmarkDiagnoser.ObterCpf: Toolchain=InProcessEmitToolchain -> It seems that the distribution is bimodal (mValue = 3.45)

// * Hints *
Outliers
  CpfBenchmarkDiagnoser.ObterCpf: Toolchain=InProcessEmitToolchain                      -> 7 outliers were removed (83.05 ns..125.69 ns)
  CpfBenchmarkDiagnoser.CpfApenasDigitosRepetidos: Toolchain=InProcessEmitToolchain     -> 11 outliers were removed (85.71 ns..126.50 ns)
  CpfBenchmarkDiagnoser.CpfPrimeiroDigitoInvalido: Toolchain=InProcessEmitToolchain     -> 3 outliers were removed (91.11 ns..94.93 ns)
  CpfBenchmarkDiagnoser.CpfSegundoDigitoInvalido: Toolchain=InProcessEmitToolchain      -> 9 outliers were removed (113.77 ns..174.81 ns)
  CpfBenchmarkDiagnoser.CpfTamanhoMaiorDoQue11Digitos: Toolchain=InProcessEmitToolchain -> 1 outlier  was  removed (108.28 ns)

// * Legends *
  Mean      : Arithmetic mean of all measurements
  Error     : Half of 99.9% confidence interval
  StdDev    : Standard deviation of all measurements
  Median    : Value separating the higher half of all measurements (50th percentile)
  Rank      : Relative position of current benchmark mean among all benchmarks (Arabic style)
  Gen0      : GC Generation 0 collects per 1000 operations
  Allocated : Allocated memory per single operation (managed only, inclusive, 1KB = 1024B)
  1 ns      : 1 Nanosecond (0.000000001 sec)

// * Diagnostic Output - MemoryDiagnoser *


// ***** BenchmarkRunner: End *****
Run time: 00:06:27 (387.46 sec), executed benchmarks: 7

Global total time: 00:06:27 (387.77 sec), executed benchmarks: 7
// * Artifacts cleanup *
Artifacts cleanup is finished

// * Detailed results *
CnpjBenchmarkDiagnoser.CnpjSemMascara: Job-JWQWGO(Toolchain=InProcessEmitToolchain)
Runtime = ; GC = 
Mean = 29.195 ns, StdErr = 0.149 ns (0.51%), N = 14, StdDev = 0.557 ns
Min = 28.546 ns, Q1 = 28.753 ns, Median = 28.958 ns, Q3 = 29.566 ns, Max = 30.276 ns
IQR = 0.812 ns, LowerFence = 27.535 ns, UpperFence = 30.784 ns
ConfidenceInterval = [28.566 ns; 29.823 ns] (CI 99.9%), Margin = 0.628 ns (2.15% of Mean)
Skewness = 0.6, Kurtosis = 1.79, MValue = 2
-------------------- Histogram --------------------
[28.485 ns ; 29.091 ns) | @@@@@@@@
[29.091 ns ; 30.579 ns) | @@@@@@
---------------------------------------------------

CnpjBenchmarkDiagnoser.CnpjAlfanumericoSemMascara: Job-JWQWGO(Toolchain=InProcessEmitToolchain)
Runtime = ; GC = 
Mean = 31.820 ns, StdErr = 0.162 ns (0.51%), N = 15, StdDev = 0.628 ns
Min = 30.885 ns, Q1 = 31.250 ns, Median = 31.870 ns, Q3 = 32.233 ns, Max = 32.832 ns
IQR = 0.983 ns, LowerFence = 29.775 ns, UpperFence = 33.708 ns
ConfidenceInterval = [31.149 ns; 32.492 ns] (CI 99.9%), Margin = 0.672 ns (2.11% of Mean)
Skewness = 0.13, Kurtosis = 1.53, MValue = 2
-------------------- Histogram --------------------
[30.791 ns ; 31.460 ns) | @@@@@@
[31.460 ns ; 32.401 ns) | @@@@@@
[32.401 ns ; 33.166 ns) | @@@
---------------------------------------------------

CnpjBenchmarkDiagnoser.ObterCnpj: Job-JWQWGO(Toolchain=InProcessEmitToolchain)
Runtime = ; GC = 
Mean = 32.799 ns, StdErr = 0.180 ns (0.55%), N = 19, StdDev = 0.784 ns
Min = 31.658 ns, Q1 = 32.169 ns, Median = 32.880 ns, Q3 = 33.341 ns, Max = 34.573 ns
IQR = 1.171 ns, LowerFence = 30.412 ns, UpperFence = 35.097 ns
ConfidenceInterval = [32.094 ns; 33.504 ns] (CI 99.9%), Margin = 0.705 ns (2.15% of Mean)
Skewness = 0.38, Kurtosis = 2.29, MValue = 2
-------------------- Histogram --------------------
[31.460 ns ; 32.224 ns) | @@@@@
[32.224 ns ; 32.995 ns) | @@@@@@@@
[32.995 ns ; 33.957 ns) | @@@@@
[33.957 ns ; 34.958 ns) | @
---------------------------------------------------

CnpjBenchmarkDiagnoser.CnpjAlfanumerico: Job-JWQWGO(Toolchain=InProcessEmitToolchain)
Runtime = ; GC = 
Mean = 38.493 ns, StdErr = 0.189 ns (0.49%), N = 14, StdDev = 0.706 ns
Min = 37.572 ns, Q1 = 38.063 ns, Median = 38.324 ns, Q3 = 38.913 ns, Max = 40.009 ns
IQR = 0.850 ns, LowerFence = 36.789 ns, UpperFence = 40.188 ns
ConfidenceInterval = [37.697 ns; 39.290 ns] (CI 99.9%), Margin = 0.796 ns (2.07% of Mean)
Skewness = 0.77, Kurtosis = 2.26, MValue = 2
-------------------- Histogram --------------------
[37.187 ns ; 38.515 ns) | @@@@@@@@@@
[38.515 ns ; 40.393 ns) | @@@@
---------------------------------------------------

CnpjBenchmarkDiagnoser.CnpjSegundoDigitoInvalido: Job-JWQWGO(Toolchain=InProcessEmitToolchain)
Runtime = ; GC = 
Mean = 55.176 ns, StdErr = 0.310 ns (0.56%), N = 30, StdDev = 1.698 ns
Min = 52.692 ns, Q1 = 53.732 ns, Median = 55.115 ns, Q3 = 56.262 ns, Max = 59.311 ns
IQR = 2.530 ns, LowerFence = 49.938 ns, UpperFence = 60.056 ns
ConfidenceInterval = [54.042 ns; 56.311 ns] (CI 99.9%), Margin = 1.134 ns (2.06% of Mean)
Skewness = 0.51, Kurtosis = 2.45, MValue = 2
-------------------- Histogram --------------------
[51.975 ns ; 53.447 ns) | @@@
[53.447 ns ; 54.881 ns) | @@@@@@@@@@@
[54.881 ns ; 56.645 ns) | @@@@@@@@@@@
[56.645 ns ; 58.435 ns) | @@@@
[58.435 ns ; 60.028 ns) | @
---------------------------------------------------

CnpjBenchmarkDiagnoser.CnpjPrimeiroDigitoInvalido: Job-JWQWGO(Toolchain=InProcessEmitToolchain)
Runtime = ; GC = 
Mean = 55.587 ns, StdErr = 0.322 ns (0.58%), N = 60, StdDev = 2.495 ns
Min = 51.883 ns, Q1 = 53.754 ns, Median = 55.115 ns, Q3 = 57.054 ns, Max = 61.356 ns
IQR = 3.300 ns, LowerFence = 48.805 ns, UpperFence = 62.004 ns
ConfidenceInterval = [54.472 ns; 56.703 ns] (CI 99.9%), Margin = 1.115 ns (2.01% of Mean)
Skewness = 0.68, Kurtosis = 2.46, MValue = 2.29
-------------------- Histogram --------------------
[51.047 ns ; 52.995 ns) | @@@@@@
[52.995 ns ; 54.668 ns) | @@@@@@@@@@@@@@@@@@@@@
[54.668 ns ; 56.462 ns) | @@@@@@@@@@@@@@@@@
[56.462 ns ; 58.268 ns) | @@@@@@
[58.268 ns ; 60.732 ns) | @@@@@@@@@
[60.732 ns ; 62.192 ns) | @
---------------------------------------------------

CnpjBenchmarkDiagnoser.CnpjMenorDoQue14Digitos: Job-JWQWGO(Toolchain=InProcessEmitToolchain)
Runtime = ; GC = 
Mean = 81.584 ns, StdErr = 0.286 ns (0.35%), N = 14, StdDev = 1.070 ns
Min = 79.714 ns, Q1 = 80.960 ns, Median = 81.359 ns, Q3 = 82.142 ns, Max = 83.781 ns
IQR = 1.182 ns, LowerFence = 79.188 ns, UpperFence = 83.915 ns
ConfidenceInterval = [80.377 ns; 82.792 ns] (CI 99.9%), Margin = 1.207 ns (1.48% of Mean)
Skewness = 0.28, Kurtosis = 2.34, MValue = 2
-------------------- Histogram --------------------
[79.131 ns ; 82.314 ns) | @@@@@@@@@@@
[82.314 ns ; 84.087 ns) | @@@
---------------------------------------------------

CnpjBenchmarkDiagnoser.CnpjMaiorDoQue14Digitos: Job-JWQWGO(Toolchain=InProcessEmitToolchain)
Runtime = ; GC = 
Mean = 82.574 ns, StdErr = 0.458 ns (0.55%), N = 32, StdDev = 2.592 ns
Min = 78.474 ns, Q1 = 80.091 ns, Median = 82.481 ns, Q3 = 83.941 ns, Max = 88.424 ns
IQR = 3.849 ns, LowerFence = 74.317 ns, UpperFence = 89.715 ns
ConfidenceInterval = [80.909 ns; 84.239 ns] (CI 99.9%), Margin = 1.665 ns (2.02% of Mean)
Skewness = 0.44, Kurtosis = 2.26, MValue = 2.62
-------------------- Histogram --------------------
[77.403 ns ; 79.463 ns) | @@
[79.463 ns ; 81.606 ns) | @@@@@@@@@@@
[81.606 ns ; 84.351 ns) | @@@@@@@@@@@@@
[84.351 ns ; 86.401 ns) | @
[86.401 ns ; 88.544 ns) | @@@@@
---------------------------------------------------

CnpjBenchmarkDiagnoser.CnpjValorNaoNumerico: Job-JWQWGO(Toolchain=InProcessEmitToolchain)
Runtime = ; GC = 
Mean = 111.838 ns, StdErr = 0.570 ns (0.51%), N = 17, StdDev = 2.350 ns
Min = 108.099 ns, Q1 = 110.105 ns, Median = 112.253 ns, Q3 = 113.455 ns, Max = 115.354 ns
IQR = 3.349 ns, LowerFence = 105.081 ns, UpperFence = 118.478 ns
ConfidenceInterval = [109.550 ns; 114.127 ns] (CI 99.9%), Margin = 2.289 ns (2.05% of Mean)
Skewness = -0.04, Kurtosis = 1.62, MValue = 2
-------------------- Histogram --------------------
[106.900 ns ; 110.649 ns) | @@@@@@@
[110.649 ns ; 116.554 ns) | @@@@@@@@@@
---------------------------------------------------

// * Summary *

BenchmarkDotNet v0.15.8, Linux Manjaro Linux
11th Gen Intel Core i5-1135G7 2.40GHz (Max: 1,825.47GHz), 1 CPU, 8 logical and 4 physical cores
.NET SDK 11.0.101
  [Host] : .NET 11.0.1 (11.0.1, 42.42.42.42424), X64 RyuJIT x86-64-v4

Toolchain=InProcessEmitToolchain  

| Method                     | Mean      | Error    | StdDev   | Rank | Gen0   | Allocated |
|--------------------------- |----------:|---------:|---------:|-----:|-------:|----------:|
| CnpjSemMascara             |  29.19 ns | 0.628 ns | 0.557 ns |    1 |      - |         - |
| CnpjAlfanumericoSemMascara |  31.82 ns | 0.672 ns | 0.628 ns |    2 |      - |         - |
| ObterCnpj                  |  32.80 ns | 0.705 ns | 0.784 ns |    2 |      - |         - |
| CnpjAlfanumerico           |  38.49 ns | 0.796 ns | 0.706 ns |    3 |      - |         - |
| CnpjSegundoDigitoInvalido  |  55.18 ns | 1.134 ns | 1.698 ns |    4 | 0.0229 |      96 B |
| CnpjPrimeiroDigitoInvalido |  55.59 ns | 1.115 ns | 2.495 ns |    4 | 0.0229 |      96 B |
| CnpjMenorDoQue14Digitos    |  81.58 ns | 1.207 ns | 1.070 ns |    5 | 0.0324 |     136 B |
| CnpjMaiorDoQue14Digitos    |  82.57 ns | 1.665 ns | 2.592 ns |    5 | 0.0324 |     136 B |
| CnpjValorNaoNumerico       | 111.84 ns | 2.289 ns | 2.350 ns |    6 | 0.0688 |     288 B |

// * Hints *
Outliers
  CnpjBenchmarkDiagnoser.CnpjSemMascara: Toolchain=InProcessEmitToolchain             -> 1 outlier  was  removed (34.76 ns)
  CnpjBenchmarkDiagnoser.ObterCnpj: Toolchain=InProcessEmitToolchain                  -> 3 outliers were removed (40.56 ns..42.62 ns)
  CnpjBenchmarkDiagnoser.CnpjAlfanumerico: Toolchain=InProcessEmitToolchain           -> 2 outliers were removed (44.11 ns, 45.62 ns)
  CnpjBenchmarkDiagnoser.CnpjPrimeiroDigitoInvalido: Toolchain=InProcessEmitToolchain -> 3 outliers were removed (65.37 ns..66.42 ns)
  CnpjBenchmarkDiagnoser.CnpjMenorDoQue14Digitos: Toolchain=InProcessEmitToolchain    -> 3 outliers were removed (88.61 ns..93.29 ns)
  CnpjBenchmarkDiagnoser.CnpjValorNaoNumerico: Toolchain=InProcessEmitToolchain       -> 1 outlier  was  removed (134.05 ns)

// * Legends *
  Mean      : Arithmetic mean of all measurements
  Error     : Half of 99.9% confidence interval
  StdDev    : Standard deviation of all measurements
  Rank      : Relative position of current benchmark mean among all benchmarks (Arabic style)
  Gen0      : GC Generation 0 collects per 1000 operations
  Allocated : Allocated memory per single operation (managed only, inclusive, 1KB = 1024B)
  1 ns      : 1 Nanosecond (0.000000001 sec)

// * Diagnostic Output - MemoryDiagnoser *


// ***** BenchmarkRunner: End *****
Run time: 00:04:05 (245.12 sec), executed benchmarks: 9

Global total time: 00:04:05 (245.2 sec), executed benchmarks: 9
// * Artifacts cleanup *
Artifacts cleanup is finished
Cnpj:
Quantidade de cnpjs 1000000
Tempo execução: 47ms
GC geração 2 - 0
GC geração 1 - 0
GC geração 0 - 0
27/12/2026 20:38:33

Cpf:
Quantidade de cpfs 1000000
Tempo execução: 66ms
GC geração 2 - 0
GC geração 1 - 0
GC geração 0 - 0
27/12/2026 20:38:33

```
