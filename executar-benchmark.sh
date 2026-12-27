cd benchmark/Jabuticaba.Benchmark && \
	dotnet build -c Release \
	&& cd bin/Release/net11.0 \
	&& dotnet Jabuticaba.Benchmark.dll
