# 📘 Basics - Elasticsearch + .NET 8  

Exemplo de projeto **.NET 8 Web API** que envia logs para **Elasticsearch** utilizando **Serilog** e o **Elastic Common Schema (ECS)**.  

---

## 🚀 Tecnologias  

- [.NET 8](https://dotnet.microsoft.com/)  
- [Elasticsearch](https://www.elastic.co/elasticsearch/) → Armazenamento e busca de logs  
- [Serilog](https://serilog.net/) → Logging estruturado para .NET  
- [Serilog.Sinks.Elasticsearch](https://github.com/serilog/serilog-sinks-elasticsearch) → Sink oficial do Elasticsearch para Serilog  
- [Elastic.CommonSchema.Serilog](https://github.com/elastic/ecs-dotnet-serilog) → Formato ECS para logs  

---

## 🗄️ Estrutura do Projeto  

- `Program.cs` → Configuração do WebApplication e Serilog  
- `ElasticsearchSettings` → Configuração de URI, índice padrão e credenciais no `appsettings.json`  
- Logs são enviados para:  
  - Elasticsearch (indexado usando ECS)  
  - Console (para visualização local)  

---

## 🔧 Configuração do Serilog  

A configuração central de logging inclui:  

- **Nível mínimo de logs**: `Information`  
- **Exclusão de logs triviais** do framework (`Microsoft` e `System`)  
- **Enrichers**:  
  - `ApplicationName` → identifica a aplicação  
  - `CorrelationId` → rastreia requisições  
  - `ExceptionDetails` → detalhes completos de exceções  
- **Filtro**: envia apenas logs manuais que possuem `ApplicationName`  
- **Sinks**:  
  - Elasticsearch (Async)  
  - Console (Async)  