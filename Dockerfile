FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["docuServiceCards.csproj", "./"]
RUN dotnet restore "docuServiceCards.csproj"
COPY . .
WORKDIR "/src"
RUN dotnet publish "docuServiceCards.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 3465
ENV ASPNETCORE_URLS=http://+:3465

# Копируем шаблон (если он не в ресурсах проекта)
COPY Templates/ ./Templates/

ENTRYPOINT ["dotnet", "docuServiceCards.dll"]