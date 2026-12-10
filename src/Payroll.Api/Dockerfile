# Build context: repository root
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /source
COPY Payroll.sln ./
COPY src/Payroll.Domain/*.csproj src/Payroll.Domain/
COPY src/Payroll.Application/*.csproj src/Payroll.Application/
COPY src/Payroll.Infrastructure/*.csproj src/Payroll.Infrastructure/
COPY src/Payroll.Api/*.csproj src/Payroll.Api/
RUN dotnet restore src/Payroll.Api/Payroll.Api.csproj
COPY src/ src/
RUN dotnet publish src/Payroll.Api/Payroll.Api.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0-alpine
# SqlClient needs ICU; busybox wget is used by the compose healthcheck.
RUN apk add --no-cache icu-libs
ENV DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=false
WORKDIR /app
COPY --from=build /app ./
USER app
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "Payroll.Api.dll"]
