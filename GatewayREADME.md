# TaskManager第三方系统集成网关扩展

## 功能概述

该网关扩展为TaskManager项目提供了第三方系统集成能力，支持以下功能：

1. **API映射配置**：可视化配置本地API与第三方API的映射关系
2. **参数转换**：支持请求参数的转换和映射
3. **身份认证**：支持多种认证方式（API Key、Basic、OAuth2、JWT等）
4. **限流策略**：支持多种限流算法（固定窗口、滑动窗口、令牌桶、漏桶）
5. **异常重试**：实现集成接口的异常重试机制
6. **兼容性适配**：确保不同系统间的接口兼容性

## 技术架构

### 核心组件

- **网关服务层**：`Ywdsoft.Utility.Gateway.GatewayService` - 实现核心网关逻辑
- **API模块**：`Ywdsoft.Modules.GatewayModule` - 提供网关管理API
- **数据模型**：`Ywdsoft.Model.Gateway` - 定义网关配置数据结构

### 数据库结构

网关扩展需要创建以下数据库表：

1. `ApiMapping` - API映射配置
2. `ParameterMapping` - 参数映射配置
3. `AuthConfig` - 身份认证配置
4. `RateLimitPolicy` - 限流策略配置
5. `ApiRequestLog` - API请求日志

**初始化脚本**：`GatewayDBInit.sql`

## 安装与配置

### 1. 数据库初始化

执行`GatewayDBInit.sql`脚本创建所需的数据库表结构。

### 2. 项目集成

网关扩展已集成到TaskManager项目中，无需额外安装。

### 3. 配置说明

#### API映射配置

```csharp
var apiMapping = new ApiMapping
{
    LocalPath = "/api/test",           // 本地API路径
    ThirdPartyPath = "http://api.example.com/test",  // 第三方API路径
    HttpMethod = "POST",                // HTTP方法
    MappingName = "测试API",            // 映射名称
    Description = "测试API映射",        // 描述
    IsEnabled = true                    // 是否启用
};
```

#### 参数映射配置

```csharp
var paramMapping = new ParameterMapping
{
    MappingId = apiMapping.MappingId,   // 关联的API映射ID
    LocalParamName = "localParam",      // 本地参数名
    ThirdPartyParamName = "thirdParam", // 第三方参数名
    Position = ParamPosition.Body,       // 参数位置
    ParamType = "string",               // 参数类型
    ConvertRule = "",                   // 转换规则
    DefaultValue = "default",           // 默认值
    IsRequired = true,                  // 是否必填
    SortOrder = 1                       // 排序
};
```

#### 身份认证配置

```csharp
var authConfig = new AuthConfig
{
    MappingId = apiMapping.MappingId,   // 关联的API映射ID
    AuthType = AuthType.ApiKey,         // 认证类型
    AuthParams = "{\"ApiKey\":\"test_key\"}",  // 认证参数
    IsEnabled = true                    // 是否启用
};
```

#### 限流策略配置

```csharp
var rateLimitPolicy = new RateLimitPolicy
{
    MappingId = apiMapping.MappingId,   // 关联的API映射ID
    PolicyName = "测试限流策略",        // 策略名称
    LimitType = RateLimitType.FixedWindow,  // 限流类型
    Limit = 100,                        // 限制数量
    Duration = 60,                      // 时间窗口（秒）
    BurstLimit = 200,                   // 突发限制
    IsEnabled = true                    // 是否启用
};
```

## API接口

### 网关管理API

- `GET /Gateway/ApiMapping/List` - 获取所有API映射
- `GET /Gateway/ApiMapping/{MappingId}` - 根据ID获取API映射
- `POST /Gateway/ApiMapping` - 保存API映射
- `PUT /Gateway/ApiMapping` - 更新API映射
- `DELETE /Gateway/ApiMapping/{MappingId}` - 删除API映射

- `GET /Gateway/ParameterMapping/{MappingId}` - 获取参数映射列表
- `POST /Gateway/ParameterMapping` - 保存参数映射
- `DELETE /Gateway/ParameterMapping/{ParamMappingId}` - 删除参数映射

- `GET /Gateway/AuthConfig/{MappingId}` - 获取认证配置
- `POST /Gateway/AuthConfig` - 保存认证配置
- `DELETE /Gateway/AuthConfig/{AuthId}` - 删除认证配置

- `GET /Gateway/RateLimitPolicy/{MappingId}` - 获取限流策略
- `POST /Gateway/RateLimitPolicy` - 保存限流策略
- `DELETE /Gateway/RateLimitPolicy/{PolicyId}` - 删除限流策略

### API代理入口

- `ANY /Gateway/Proxy/{*path}` - API代理入口

## 使用示例

### 配置API映射

```http
POST /Gateway/ApiMapping
Content-Type: application/json

{
    "LocalPath": "/api/users",
    "ThirdPartyPath": "http://api.example.com/v1/users",
    "HttpMethod": "GET",
    "MappingName": "用户列表API",
    "Description": "获取用户列表",
    "IsEnabled": true
}
```

### 调用代理API

```http
GET /Gateway/Proxy/api/users?id=123
```

网关会将请求转发到`http://api.example.com/v1/users?id=123`

## 测试

运行`GatewayTest.cs`中的测试用例，验证网关功能：

```csharp
GatewayTest.RunTests();
```

## 待实现功能

1. 参数转换逻辑
2. 身份认证逻辑
3. 限流策略实现
4. 第三方API调用
5. 异常重试机制
6. 可视化配置界面

## 技术支持

如有问题或建议，请联系项目开发团队。