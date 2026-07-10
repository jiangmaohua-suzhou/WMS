# WMS 仓储管理系统（学习项目）

前后端分离的仓库管理系统，采用 DDD 分层架构，集成 JWT、SqlSugar、**MassTransit**、RabbitMQ、MQTT 与 SignalR。

## 文档

- [业务说明文档](docs/业务说明.md) — 业务场景、单据流程、状态机、API 速查
- [技术说明文档](docs/技术说明.md) — 架构、MassTransit、中间件、日志、部署

## 技术栈

| 层级 | 技术 |
|------|------|
| 前端 | Vue 3 + TypeScript + Element Plus + Pinia + SignalR |
| 后端 | .NET 8 Web API（DDD 四层） |
| ORM | SqlSugar + SQLite |
| 消息总线 | **MassTransit** + RabbitMQ |
| 日志 | Serilog（控制台 + 按日滚动文件） |
| 中间件 | 全局异常处理、请求日志、Correlation ID |
| 实时 | SignalR + MQTT |

## 业务功能

- 主数据：仓库、产品
- 库存：入库/出库/调整、流水、低库存预警
- 单据：入库单、出库单、调拨单、盘点单（草稿→提交→审核→异步落账）
- 鉴权：JWT（Admin 可审核单据）

## 快速启动

### 1. 启动 RabbitMQ（单据异步处理必需）

```bash
docker run -d --name wms-rabbitmq -p 5672:5672 -p 15672:15672 rabbitmq:3-management
```

### 2. 启动后端

```bash
cd WMS
dotnet run --project WMS/WMS.csproj
```

Swagger: http://localhost:5204/swagger

### 3. 启动前端

```bash
cd frontend/wms-web
npm install
npm run dev
```

前端: http://localhost:5173

## 默认账号

| 用户名 | 密码 | 角色 |
|--------|------|------|
| admin | admin123 | Admin |
| operator | 123456 | Operator |

## 项目结构

```
WMS.Domain/          领域实体
WMS.Application/     应用服务、DTO、消息契约
WMS.Infrastructure/  SqlSugar、MassTransit、MQTT、Consumers
WMS/                 API、中间件、SignalR
frontend/wms-web/    Vue 前端
docs/                业务 & 技术文档
```
