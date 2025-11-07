-- 创建API映射表
CREATE TABLE [dbo].[ApiMapping](
    [MappingId] [nvarchar](50) NOT NULL PRIMARY KEY,
    [LocalPath] [nvarchar](200) NOT NULL,
    [ThirdPartyPath] [nvarchar](200) NOT NULL,
    [HttpMethod] [nvarchar](10) NOT NULL,
    [MappingName] [nvarchar](100) NOT NULL,
    [Description] [nvarchar](500) NULL,
    [IsEnabled] [bit] NOT NULL DEFAULT(1),
    [CreateTime] [datetime] NOT NULL DEFAULT(GETDATE()),
    [UpdateTime] [datetime] NOT NULL DEFAULT(GETDATE())
);

-- 创建参数映射表
CREATE TABLE [dbo].[ParameterMapping](
    [ParamMappingId] [nvarchar](50) NOT NULL PRIMARY KEY,
    [MappingId] [nvarchar](50) NOT NULL,
    [LocalParamName] [nvarchar](100) NOT NULL,
    [ThirdPartyParamName] [nvarchar](100) NOT NULL,
    [Position] [int] NOT NULL DEFAULT(0),
    [ParamType] [nvarchar](50) NULL,
    [ConvertRule] [nvarchar](500) NULL,
    [DefaultValue] [nvarchar](200) NULL,
    [IsRequired] [bit] NOT NULL DEFAULT(0),
    [SortOrder] [int] NOT NULL DEFAULT(0),
    CONSTRAINT [FK_ParameterMapping_ApiMapping] FOREIGN KEY([MappingId]) REFERENCES [dbo].[ApiMapping]([MappingId]) ON DELETE CASCADE
);

-- 创建身份认证配置表
CREATE TABLE [dbo].[AuthConfig](
    [AuthId] [nvarchar](50) NOT NULL PRIMARY KEY,
    [MappingId] [nvarchar](50) NOT NULL,
    [AuthType] [int] NOT NULL DEFAULT(0),
    [AuthParams] [nvarchar](max) NULL,
    [IsEnabled] [bit] NOT NULL DEFAULT(1),
    CONSTRAINT [FK_AuthConfig_ApiMapping] FOREIGN KEY([MappingId]) REFERENCES [dbo].[ApiMapping]([MappingId]) ON DELETE CASCADE
);

-- 创建限流策略表
CREATE TABLE [dbo].[RateLimitPolicy](
    [PolicyId] [nvarchar](50) NOT NULL PRIMARY KEY,
    [MappingId] [nvarchar](50) NULL,
    [PolicyName] [nvarchar](100) NOT NULL,
    [LimitType] [int] NOT NULL DEFAULT(0),
    [Limit] [int] NOT NULL DEFAULT(100),
    [Duration] [int] NOT NULL DEFAULT(60),
    [BurstLimit] [int] NULL,
    [IsEnabled] [bit] NOT NULL DEFAULT(1),
    [CreateTime] [datetime] NOT NULL DEFAULT(GETDATE()),
    [UpdateTime] [datetime] NOT NULL DEFAULT(GETDATE()),
    CONSTRAINT [FK_RateLimitPolicy_ApiMapping] FOREIGN KEY([MappingId]) REFERENCES [dbo].[ApiMapping]([MappingId]) ON DELETE CASCADE
);

-- 创建API请求日志表
CREATE TABLE [dbo].[ApiRequestLog](
    [LogId] [nvarchar](50) NOT NULL PRIMARY KEY,
    [MappingId] [nvarchar](50) NULL,
    [LocalPath] [nvarchar](200) NOT NULL,
    [HttpMethod] [nvarchar](10) NOT NULL,
    [RequestData] [nvarchar](max) NULL,
    [ResponseData] [nvarchar](max) NULL,
    [StatusCode] [int] NOT NULL,
    [RequestTime] [datetime] NOT NULL DEFAULT(GETDATE()),
    [ResponseTime] [datetime] NULL,
    [Duration] [int] NULL,
    [ClientIp] [nvarchar](50) NULL,
    [ErrorMessage] [nvarchar](max) NULL
);

-- 创建索引
CREATE INDEX [IX_ApiMapping_LocalPath_HttpMethod] ON [dbo].[ApiMapping]([LocalPath], [HttpMethod]);
CREATE INDEX [IX_ParameterMapping_MappingId] ON [dbo].[ParameterMapping]([MappingId]);
CREATE INDEX [IX_AuthConfig_MappingId] ON [dbo].[AuthConfig]([MappingId]);
CREATE INDEX [IX_RateLimitPolicy_MappingId] ON [dbo].[RateLimitPolicy]([MappingId]);
CREATE INDEX [IX_ApiRequestLog_RequestTime] ON [dbo].[ApiRequestLog]([RequestTime]);
