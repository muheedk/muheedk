FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["src/OrderService/OrderService.csproj", "src/OrderService/"]
COPY ["src/Shared/Shared.csproj", "src/Shared/"]
RUN dotnet restore "src/OrderService/OrderService.csproj"
COPY . .
WORKDIR "/src/src/OrderService"
RUN dotnet build "OrderService.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "OrderService.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .

# AppDynamics .NET agent (uncomment when agent is available)
# COPY --from=appdynamics/dotnet-core-agent:latest /opt/appdynamics /opt/appdynamics
# ENV CORECLR_PROFILER={57e1aa68-2229-41aa-9931-a6e93bbc64d8}
# ENV CORECLR_ENABLE_PROFILING=1
# ENV CORECLR_PROFILER_PATH=/opt/appdynamics/libappdprofiler.so

ENTRYPOINT ["dotnet", "OrderService.dll"]
