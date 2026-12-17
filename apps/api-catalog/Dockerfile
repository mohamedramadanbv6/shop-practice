# ---------------------------------------------------------------------------
# Stage 1: build. This image has the .NET SDK, the compilers, everything.
# Stage 2: run.  This image has only the ASP.NET Core runtime.
# The final image never contains the SDK, so it is much smaller and has less
# in it that could be exploited.
#
# The build context is the repository root, not this folder: the shared build
# rules live in /Directory.Build.props, and Render sets dockerContext for that.
# ---------------------------------------------------------------------------
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# The repository-wide build rules live at the root. Copying them first means the
# image compiles with the same analyzers and warnings-as-errors as CI does.
COPY Directory.Build.props ./
COPY .editorconfig ./

# Copy the project files on their own first. Docker caches this layer, so a code
# change does not force NuGet to download every package again. The API project
# pulls the other three in through project references, so restoring it restores
# the whole graph.
COPY apps/api-catalog/src/Catalog.Domain/Catalog.Domain.csproj apps/api-catalog/src/Catalog.Domain/
COPY apps/api-catalog/src/Catalog.Application/Catalog.Application.csproj apps/api-catalog/src/Catalog.Application/
COPY apps/api-catalog/src/Catalog.Infrastructure/Catalog.Infrastructure.csproj apps/api-catalog/src/Catalog.Infrastructure/
COPY apps/api-catalog/src/Catalog.Api/Catalog.Api.csproj apps/api-catalog/src/Catalog.Api/
RUN dotnet restore apps/api-catalog/src/Catalog.Api/Catalog.Api.csproj

# Now copy the rest of the source and publish.
COPY apps/api-catalog/src/ apps/api-catalog/src/
RUN dotnet publish apps/api-catalog/src/Catalog.Api/Catalog.Api.csproj \
    -c Release \
    -o /app/publish \
    /p:UseAppHost=false

# ---------------------------------------------------------------------------
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

COPY --from=build /app/publish ./

# Render sends traffic to port 10000 unless you change it in the dashboard.
# The app must listen on 0.0.0.0, not localhost, or Render cannot reach it.
ENV ASPNETCORE_URLS=http://0.0.0.0:10000
EXPOSE 10000

ENTRYPOINT ["dotnet", "Catalog.Api.dll"]
