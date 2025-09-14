# Руководство по развертыванию BookShop API

## Локальная разработка

### Требования
- .NET 9.0 SDK
- SQL Server LocalDB или SQL Server
- Visual Studio 2022 или VS Code

### Шаги установки

1. **Клонирование и настройка**
   ```bash
   git clone <repository-url>
   cd backbookship/backend
   dotnet restore
   ```

2. **Настройка базы данных**
   
   Убедитесь, что SQL Server LocalDB установлен. Строка подключения в `appsettings.json`:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=BookShopDb;Trusted_Connection=true;MultipleActiveResultSets=true"
   }
   ```

3. **Запуск приложения**
   ```bash
   dotnet run
   ```

4. **Проверка работы**
   - Откройте https://localhost:7000 для Swagger UI
   - API будет доступно на https://localhost:7000/api

## Docker развертывание

### Создание Dockerfile

```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY ["backend.csproj", "."]
RUN dotnet restore "./backend.csproj"
COPY . .
WORKDIR "/src/."
RUN dotnet build "backend.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "backend.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "backend.dll"]
```

### Docker Compose

```yaml
version: '3.8'

services:
  bookshop-api:
    build: .
    ports:
      - "5000:80"
      - "5001:443"
    environment:
      - ASPNETCORE_ENVIRONMENT=Production
      - ConnectionStrings__DefaultConnection=Server=db;Database=BookShopDb;User Id=sa;Password=YourStrong@Passw0rd;TrustServerCertificate=true
    depends_on:
      - db

  db:
    image: mcr.microsoft.com/mssql/server:2022-latest
    environment:
      - ACCEPT_EULA=Y
      - SA_PASSWORD=YourStrong@Passw0rd
    ports:
      - "1433:1433"
    volumes:
      - sqlserver_data:/var/opt/mssql

volumes:
  sqlserver_data:
```

### Команды Docker

```bash
# Сборка образа
docker build -t bookshop-api .

# Запуск с Docker Compose
docker-compose up -d

# Просмотр логов
docker-compose logs -f bookshop-api
```

## Azure развертывание

### 1. Создание ресурсов Azure

```bash
# Создание группы ресурсов
az group create --name BookShopRG --location "East US"

# Создание App Service Plan
az appservice plan create --name BookShopPlan --resource-group BookShopRG --sku B1 --is-linux

# Создание App Service
az webapp create --resource-group BookShopRG --plan BookShopPlan --name bookshop-api --runtime "DOTNET|9.0"

# Создание Azure SQL Database
az sql server create --name bookshop-sql-server --resource-group BookShopRG --location "East US" --admin-user bookshopadmin --admin-password YourStrong@Passw0rd

az sql db create --resource-group BookShopRG --server bookshop-sql-server --name BookShopDb --service-objective S0
```

### 2. Настройка строки подключения

```bash
az webapp config connection-string set --resource-group BookShopRG --name bookshop-api --connection-string-type SQLServer --settings DefaultConnection="Server=tcp:bookshop-sql-server.database.windows.net,1433;Initial Catalog=BookShopDb;Persist Security Info=False;User ID=bookshopadmin;Password=YourStrong@Passw0rd;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;"
```

### 3. Настройка переменных окружения

```bash
az webapp config appsettings set --resource-group BookShopRG --name bookshop-api --settings ASPNETCORE_ENVIRONMENT=Production
az webapp config appsettings set --resource-group BookShopRG --name bookshop-api --settings JwtSettings__SecretKey="YourProductionSecretKeyThatIsAtLeast32CharactersLong!"
```

### 4. Развертывание

```bash
# Через Azure CLI
az webapp deployment source config-zip --resource-group BookShopRG --name bookshop-api --src ./publish.zip

# Через Visual Studio
# Правый клик на проекте -> Publish -> Azure -> Azure App Service
```

## AWS развертывание

### 1. Elastic Beanstalk

```bash
# Установка EB CLI
pip install awsebcli

# Инициализация
eb init

# Создание окружения
eb create production

# Развертывание
eb deploy
```

### 2. ECS с Fargate

```yaml
# task-definition.json
{
  "family": "bookshop-api",
  "networkMode": "awsvpc",
  "requiresCompatibilities": ["FARGATE"],
  "cpu": "256",
  "memory": "512",
  "executionRoleArn": "arn:aws:iam::account:role/ecsTaskExecutionRole",
  "containerDefinitions": [
    {
      "name": "bookshop-api",
      "image": "your-account.dkr.ecr.region.amazonaws.com/bookshop-api:latest",
      "portMappings": [
        {
          "containerPort": 80,
          "protocol": "tcp"
        }
      ],
      "environment": [
        {
          "name": "ASPNETCORE_ENVIRONMENT",
          "value": "Production"
        }
      ],
      "logConfiguration": {
        "logDriver": "awslogs",
        "options": {
          "awslogs-group": "/ecs/bookshop-api",
          "awslogs-region": "us-east-1",
          "awslogs-stream-prefix": "ecs"
        }
      }
    }
  ]
}
```

## Мониторинг и логирование

### Application Insights (Azure)

```csharp
// В Program.cs
builder.Services.AddApplicationInsightsTelemetry();
```

### CloudWatch (AWS)

```csharp
// В Program.cs
builder.Services.AddCloudWatchLogging();
```

### Health Checks

```csharp
// В Program.cs
builder.Services.AddHealthChecks()
    .AddDbContextCheck<BookShopDbContext>()
    .AddSqlServer(connectionString);

app.MapHealthChecks("/health");
```

## Безопасность в продакшене

### 1. Обновление JWT настроек

```json
{
  "JwtSettings": {
    "SecretKey": "YourVeryLongAndSecureSecretKeyForProduction!",
    "Issuer": "https://yourdomain.com",
    "Audience": "https://yourdomain.com",
    "ExpiryHours": 1
  }
}
```

### 2. HTTPS принудительно

```csharp
// В Program.cs
app.UseHttpsRedirection();
```

### 3. CORS настройки

```csharp
// В Program.cs
builder.Services.AddCors(options =>
{
    options.AddPolicy("Production", policy =>
    {
        policy.WithOrigins("https://yourdomain.com")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});
```

## Резервное копирование

### Azure SQL Database

```bash
# Автоматическое резервное копирование включено по умолчанию
# Настройка долгосрочного хранения
az sql db ltr-policy set --resource-group BookShopRG --server bookshop-sql-server --database BookShopDb --weekly-retention "P4W" --monthly-retention "P12M" --yearly-retention "P5Y"
```

### AWS RDS

```bash
# Создание снапшота
aws rds create-db-snapshot --db-instance-identifier bookshop-db --db-snapshot-identifier bookshop-backup-$(date +%Y%m%d)
```

## Масштабирование

### Azure

```bash
# Масштабирование App Service
az appservice plan update --name BookShopPlan --resource-group BookShopRG --sku P1V2

# Автомасштабирование
az monitor autoscale create --resource-group BookShopRG --resource bookshop-api --resource-type Microsoft.Web/sites --name BookShopAutoscale --min-count 1 --max-count 10 --count 2
```

### AWS

```bash
# Масштабирование ECS сервиса
aws ecs update-service --cluster bookshop-cluster --service bookshop-api --desired-count 3
```

## Troubleshooting

### Общие проблемы

1. **Ошибка подключения к БД**
   - Проверьте строку подключения
   - Убедитесь, что БД доступна
   - Проверьте firewall настройки

2. **JWT токены не работают**
   - Проверьте SecretKey в настройках
   - Убедитесь, что время на сервере корректно
   - Проверьте Issuer и Audience

3. **CORS ошибки**
   - Проверьте настройки CORS
   - Убедитесь, что фронтенд URL добавлен в разрешенные

### Логи

```bash
# Azure App Service
az webapp log tail --resource-group BookShopRG --name bookshop-api

# AWS ECS
aws logs tail /ecs/bookshop-api --follow
```

## CI/CD Pipeline

### GitHub Actions

```yaml
name: Deploy to Azure

on:
  push:
    branches: [ main ]

jobs:
  deploy:
    runs-on: ubuntu-latest
    steps:
    - uses: actions/checkout@v2
    
    - name: Setup .NET
      uses: actions/setup-dotnet@v1
      with:
        dotnet-version: '9.0.x'
    
    - name: Restore dependencies
      run: dotnet restore
    
    - name: Build
      run: dotnet build --no-restore
    
    - name: Test
      run: dotnet test --no-build --verbosity normal
    
    - name: Publish
      run: dotnet publish -c Release -o ./publish
    
    - name: Deploy to Azure
      uses: azure/webapps-deploy@v2
      with:
        app-name: 'bookshop-api'
        publish-profile: ${{ secrets.AZURE_WEBAPP_PUBLISH_PROFILE }}
        package: './publish'
```
