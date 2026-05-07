# Giai đoạn 1: Mượn bếp nấu ăn của .NET 10 (Build code)
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy TOÀN BỘ thư mục Medi vào trong Docker
COPY . .

# Build thẳng vào project WebApi
RUN dotnet restore "MediConnect.WebApi/MediConnect.WebApi.csproj"
RUN dotnet publish "MediConnect.WebApi/MediConnect.WebApi.csproj" -c Release -o /app/publish

# Giai đoạn 2: Bưng ra đĩa với Runtime .NET 10 (Chạy thực tế)
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

# Copy thành phẩm từ Giai đoạn 1 sang
COPY --from=build /app/publish .

# Mở cổng 8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "MediConnect.WebApi.dll"]