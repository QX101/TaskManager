using System;
using System.Collections.Generic;
using System.Collections.Concurrent;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ywdsoft.Model.Gateway;
using Ywdsoft.Utility.DB;
using Dapper;
using Newtonsoft.Json;

namespace Ywdsoft.Utility.Gateway
{
    /// <summary>
    /// 网关服务
    /// </summary>
    public class GatewayService
    {
        #region API映射管理
        
        /// <summary>
        /// 获取所有API映射
        /// </summary>
        /// <returns></returns>
        public static List<ApiMapping> GetAllApiMappings()
        {
            using (var conn = DapperHelper.GetConnection())
            {
                string sql = "SELECT * FROM ApiMapping WHERE IsEnabled = 1";
                return conn.Query<ApiMapping>(sql).ToList();
            }
        }
        
        /// <summary>
        /// 根据ID获取API映射
        /// </summary>
        /// <param name="mappingId"></param>
        /// <returns></returns>
        public static ApiMapping GetApiMappingById(string mappingId)
        {
            using (var conn = DapperHelper.GetConnection())
            {
                string sql = "SELECT * FROM ApiMapping WHERE MappingId = @MappingId";
                return conn.QueryFirstOrDefault<ApiMapping>(sql, new { MappingId = mappingId });
            }
        }
        
        /// <summary>
        /// 根据路径和方法获取API映射
        /// </summary>
        /// <param name="localPath"></param>
        /// <param name="httpMethod"></param>
        /// <returns></returns>
        public static ApiMapping GetApiMappingByPath(string localPath, string httpMethod)
        {
            using (var conn = DapperHelper.GetConnection())
            {
                string sql = "SELECT * FROM ApiMapping WHERE LocalPath = @LocalPath AND HttpMethod = @HttpMethod AND IsEnabled = 1";
                return conn.QueryFirstOrDefault<ApiMapping>(sql, new { LocalPath = localPath, HttpMethod = httpMethod });
            }
        }
        
        /// <summary>
        /// 保存API映射
        /// </summary>
        /// <param name="mapping"></param>
        /// <returns></returns>
        public static bool SaveApiMapping(ApiMapping mapping)
        {
            try
            {
                using (var conn = DapperHelper.GetConnection())
                {
                    mapping.UpdateTime = DateTime.Now;
                    if (string.IsNullOrEmpty(mapping.MappingId))
                    {
                        mapping.MappingId = Guid.NewGuid().ToString();
                        mapping.CreateTime = DateTime.Now;
                        conn.Insert(mapping);
                    }
                    else
                    {
                        conn.Update(mapping);
                    }
                    return true;
                }
            }
            catch (Exception ex)
            {
                LogHelper.WriteLog("保存API映射失败", ex);
                return false;
            }
        }
        
        /// <summary>
        /// 删除API映射
        /// </summary>
        /// <param name="mappingId"></param>
        /// <returns></returns>
        public static bool DeleteApiMapping(string mappingId)
        {
            try
            {
                using (var conn = DapperHelper.GetConnection())
                {
                    conn.Execute("DELETE FROM ApiMapping WHERE MappingId = @MappingId", new { MappingId = mappingId });
                    return true;
                }
            }
            catch (Exception ex)
            {
                LogHelper.WriteLog("删除API映射失败", ex);
                return false;
            }
        }
        
        #endregion
        
        #region 参数映射管理
        
        /// <summary>
        /// 获取参数映射列表
        /// </summary>
        /// <param name="mappingId"></param>
        /// <returns></returns>
        public static List<ParameterMapping> GetParameterMappings(string mappingId)
        {
            using (var conn = DapperHelper.GetConnection())
            {
                string sql = "SELECT * FROM ParameterMapping WHERE MappingId = @MappingId ORDER BY SortOrder";
                return conn.Query<ParameterMapping>(sql, new { MappingId = mappingId }).ToList();
            }
        }
        
        /// <summary>
        /// 保存参数映射
        /// </summary>
        /// <param name="paramMapping"></param>
        /// <returns></returns>
        public static bool SaveParameterMapping(ParameterMapping paramMapping)
        {
            try
            {
                using (var conn = DapperHelper.GetConnection())
                {
                    if (string.IsNullOrEmpty(paramMapping.ParamMappingId))
                    {
                        paramMapping.ParamMappingId = Guid.NewGuid().ToString();
                        conn.Insert(paramMapping);
                    }
                    else
                    {
                        conn.Update(paramMapping);
                    }
                    return true;
                }
            }
            catch (Exception ex)
            {
                LogHelper.WriteLog("保存参数映射失败", ex);
                return false;
            }
        }
        
        /// <summary>
        /// 删除参数映射
        /// </summary>
        /// <param name="paramMappingId"></param>
        /// <returns></returns>
        public static bool DeleteParameterMapping(string paramMappingId)
        {
            try
            {
                using (var conn = DapperHelper.GetConnection())
                {
                    conn.Execute("DELETE FROM ParameterMapping WHERE ParamMappingId = @ParamMappingId", new { ParamMappingId = paramMappingId });
                    return true;
                }
            }
            catch (Exception ex)
            {
                LogHelper.WriteLog("删除参数映射失败", ex);
                return false;
            }
        }
        
        #endregion
        
        #region 身份认证配置管理
        
        /// <summary>
        /// 获取认证配置
        /// </summary>
        /// <param name="mappingId"></param>
        /// <returns></returns>
        public static AuthConfig GetAuthConfig(string mappingId)
        {
            using (var conn = DapperHelper.GetConnection())
            {
                string sql = "SELECT * FROM AuthConfig WHERE MappingId = @MappingId";
                return conn.QueryFirstOrDefault<AuthConfig>(sql, new { MappingId = mappingId });
            }
        }
        
        /// <summary>
        /// 保存认证配置
        /// </summary>
        /// <param name="authConfig"></param>
        /// <returns></returns>
        public static bool SaveAuthConfig(AuthConfig authConfig)
        {
            try
            {
                using (var conn = DapperHelper.GetConnection())
                {
                    if (string.IsNullOrEmpty(authConfig.AuthId))
                    {
                        authConfig.AuthId = Guid.NewGuid().ToString();
                        conn.Insert(authConfig);
                    }
                    else
                    {
                        conn.Update(authConfig);
                    }
                    return true;
                }
            }
            catch (Exception ex)
            {
                LogHelper.WriteLog("保存认证配置失败", ex);
                return false;
            }
        }
        
        /// <summary>
        /// 删除认证配置
        /// </summary>
        /// <param name="authId"></param>
        /// <returns></returns>
        public static bool DeleteAuthConfig(string authId)
        {
            try
            {
                using (var conn = DapperHelper.GetConnection())
                {
                    conn.Execute("DELETE FROM AuthConfig WHERE AuthId = @AuthId", new { AuthId = authId });
                    return true;
                }
            }
            catch (Exception ex)
            {
                LogHelper.WriteLog("删除认证配置失败", ex);
                return false;
            }
        }
        
        #endregion
        
        #region 限流策略管理
        
        /// <summary>
        /// 获取限流策略
        /// </summary>
        /// <param name="mappingId"></param>
        /// <returns></returns>
        public static RateLimitPolicy GetRateLimitPolicy(string mappingId)
        {
            using (var conn = DapperHelper.GetConnection())
            {
                string sql = "SELECT * FROM RateLimitPolicy WHERE MappingId = @MappingId";
                return conn.QueryFirstOrDefault<RateLimitPolicy>(sql, new { MappingId = mappingId });
            }
        }
        
        /// <summary>
        /// 保存限流策略
        /// </summary>
        /// <param name="policy"></param>
        /// <returns></returns>
        public static bool SaveRateLimitPolicy(RateLimitPolicy policy)
        {
            try
            {
                using (var conn = DapperHelper.GetConnection())
                {
                    policy.UpdateTime = DateTime.Now;
                    if (string.IsNullOrEmpty(policy.PolicyId))
                    {
                        policy.PolicyId = Guid.NewGuid().ToString();
                        policy.CreateTime = DateTime.Now;
                        conn.Insert(policy);
                    }
                    else
                    {
                        conn.Update(policy);
                    }
                    return true;
                }
            }
            catch (Exception ex)
            {
                LogHelper.WriteLog("保存限流策略失败", ex);
                return false;
            }
        }
        
        /// <summary>
        /// 删除限流策略
        /// </summary>
        /// <param name="policyId"></param>
        /// <returns></returns>
        public static bool DeleteRateLimitPolicy(string policyId)
        {
            try
            {
                using (var conn = DapperHelper.GetConnection())
                {
                    conn.Execute("DELETE FROM RateLimitPolicy WHERE PolicyId = @PolicyId", new { PolicyId = policyId });
                    return true;
                }
            }
            catch (Exception ex)
            {
                LogHelper.WriteLog("删除限流策略失败", ex);
                return false;
            }
        }
        
        #endregion
        
        #region API请求处理
        
        /// <summary>
        /// 处理API请求
        /// </summary>
        /// <param name="localPath"></param>
        /// <param name="httpMethod"></param>
        /// <param name="requestData"></param>
        /// <returns></returns>
        public static async Task<ApiResult<object>> ProcessApiRequest(string localPath, string httpMethod, object requestData)
        {
            var result = new ApiResult<object>();
            
            try
            {
                // 1. 获取API映射配置
                var apiMapping = GetApiMappingByPath(localPath, httpMethod);
                if (apiMapping == null)
                {
                    result.HasError = true;
                    result.Message = "未找到API映射配置";
                    return result;
                }
                
                // 2. 应用限流策略
                if (!ApplyRateLimit(apiMapping))
                {
                    result.HasError = true;
                    result.Message = "请求过于频繁，请稍后重试";
                    return result;
                }
                
                // 3. 参数转换
                var transformedParams = await TransformParameters(apiMapping, requestData);
                
                // 4. 身份认证
                if (!await AuthenticateRequest(apiMapping))
                {
                    result.HasError = true;
                    result.Message = "身份认证失败";
                    return result;
                }
                
                // 5. 调用第三方API
                var thirdPartyResult = await CallThirdPartyApi(apiMapping, transformedParams);
                
                // 6. 结果转换与返回
                result.Result = thirdPartyResult;
                return result;
            }
            catch (Exception ex)
            {
                LogHelper.WriteLog("处理API请求失败", ex);
                result.HasError = true;
                result.Message = ex.Message;
                return result;
            }
        }
        
        /// <summary>
        /// 应用限流策略
        /// </summary>
        /// <param name="apiMapping"></param>
        /// <returns></returns>
        private static bool ApplyRateLimit(ApiMapping apiMapping)
        {
            // 简单的内存限流实现，生产环境建议使用Redis等分布式缓存
            try
            {
                var rateLimitPolicy = GetRateLimitPolicy(apiMapping.MappingId);
                if (rateLimitPolicy == null || !rateLimitPolicy.IsEnabled)
                {
                    return true;
                }
                
                // 这里实现一个简单的固定窗口限流
                string cacheKey = $"RateLimit:{apiMapping.MappingId}:{DateTime.Now.Ticks / TimeSpan.TicksPerSecond / rateLimitPolicy.Duration}";
                
                // 静态线程安全字典用于跟踪请求计数
                static ConcurrentDictionary<string, int> rateLimitCache = new ConcurrentDictionary<string, int>();
                
                // 尝试增加计数
                int currentCount = rateLimitCache.AddOrUpdate(cacheKey, 1, (key, count) => count + 1);
                
                // 检查是否超过限制
                return currentCount <= rateLimitPolicy.Limit;
            }
            catch (Exception ex)
            {
                LogHelper.WriteLog("应用限流策略失败", ex);
                // 限流失败时默认允许请求
                return true;
            }
        }
        
        /// <summary>
        /// 参数转换
        /// </summary>
        /// <param name="apiMapping"></param>
        /// <param name="requestData"></param>
        /// <returns></returns>
        private static async Task<object> TransformParameters(ApiMapping apiMapping, object requestData)
        {
            try
            {
                var paramMappings = GetParameterMappings(apiMapping.MappingId);
                if (paramMappings == null || paramMappings.Count == 0)
                {
                    return requestData;
                }
                
                // 将请求数据转换为字典以便处理
                var requestDict = new Dictionary<string, object>();
                
                if (requestData is IDictionary<string, object> dict)
                {
                    requestDict = dict.ToDictionary(kv => kv.Key, kv => kv.Value);
                }
                else if (requestData != null)
                {
                    // 将对象转换为字典
                    requestDict = JsonConvert.DeserializeObject<Dictionary<string, object>>(JsonConvert.SerializeObject(requestData));
                }
                
                var transformedParams = new Dictionary<string, object>();
                
                foreach (var paramMapping in paramMappings)
                {
                    string localParamName = paramMapping.LocalParamName;
                    string thirdPartyParamName = paramMapping.ThirdPartyParamName;
                    
                    // 获取参数值
                    object value = paramMapping.DefaultValue;
                    if (requestDict.ContainsKey(localParamName))
                    {
                        value = requestDict[localParamName];
                    }
                    
                    // 应用转换规则
                    if (!string.IsNullOrEmpty(paramMapping.ConvertRule))
                    {
                        // 这里可以实现更复杂的转换规则，例如正则表达式、函数调用等
                        // 示例：简单的字符串替换
                        value = value?.ToString().Replace(paramMapping.ConvertRule, "");
                    }
                    
                    transformedParams[thirdPartyParamName] = value;
                }
                
                return transformedParams;
            }
            catch (Exception ex)
            {
                LogHelper.WriteLog("参数转换失败", ex);
                // 参数转换失败时返回原始数据
                return requestData;
            }
        }
        
        /// <summary>
        /// 身份认证
        /// </summary>
        /// <param name="apiMapping"></param>
        /// <returns></returns>
        private static async Task<bool> AuthenticateRequest(ApiMapping apiMapping)
        {
            try
            {
                var authConfig = GetAuthConfig(apiMapping.MappingId);
                if (authConfig == null || !authConfig.IsEnabled || authConfig.AuthType == AuthType.None)
                {
                    return true;
                }
                
                // 根据认证类型执行不同的认证逻辑
                switch (authConfig.AuthType)
                {
                    case AuthType.ApiKey:
                        return await AuthenticateApiKey(authConfig);
                    case AuthType.Basic:
                        return await AuthenticateBasic(authConfig);
                    case AuthType.OAuth2:
                        return await AuthenticateOAuth2(authConfig);
                    case AuthType.JWT:
                        return await AuthenticateJWT(authConfig);
                    case AuthType.Custom:
                        return await AuthenticateCustom(authConfig);
                    default:
                        return true;
                }
            }
            catch (Exception ex)
            {
                LogHelper.WriteLog("身份认证失败", ex);
                return false;
            }
        }
        
        /// <summary>
        /// API Key认证
        /// </summary>
        /// <param name="authConfig"></param>
        /// <returns></returns>
        private static async Task<bool> AuthenticateApiKey(AuthConfig authConfig)
        {
            // 解析API Key配置
            var authParams = JsonConvert.DeserializeObject<Dictionary<string, string>>(authConfig.AuthParams);
            
            // TODO: 实现API Key认证逻辑
            // 示例：从请求头或查询参数中获取API Key并验证
            return true;
        }
        
        /// <summary>
        /// 基本认证
        /// </summary>
        /// <param name="authConfig"></param>
        /// <returns></returns>
        private static async Task<bool> AuthenticateBasic(AuthConfig authConfig)
        {
            // 解析基本认证配置
            var authParams = JsonConvert.DeserializeObject<Dictionary<string, string>>(authConfig.AuthParams);
            
            // TODO: 实现基本认证逻辑
            return true;
        }
        
        /// <summary>
        /// OAuth2认证
        /// </summary>
        /// <param name="authConfig"></param>
        /// <returns></returns>
        private static async Task<bool> AuthenticateOAuth2(AuthConfig authConfig)
        {
            // 解析OAuth2配置
            var authParams = JsonConvert.DeserializeObject<Dictionary<string, string>>(authConfig.AuthParams);
            
            // TODO: 实现OAuth2认证逻辑
            return true;
        }
        
        /// <summary>
        /// JWT认证
        /// </summary>
        /// <param name="authConfig"></param>
        /// <returns></returns>
        private static async Task<bool> AuthenticateJWT(AuthConfig authConfig)
        {
            // 解析JWT配置
            var authParams = JsonConvert.DeserializeObject<Dictionary<string, string>>(authConfig.AuthParams);
            
            // TODO: 实现JWT认证逻辑
            return true;
        }
        
        /// <summary>
        /// 自定义认证
        /// </summary>
        /// <param name="authConfig"></param>
        /// <returns></returns>
        private static async Task<bool> AuthenticateCustom(AuthConfig authConfig)
        {
            // 解析自定义认证配置
            var authParams = JsonConvert.DeserializeObject<Dictionary<string, string>>(authConfig.AuthParams);
            
            // TODO: 实现自定义认证逻辑
            return true;
        }
        
        /// <summary>
        /// 调用第三方API
        /// </summary>
        /// <param name="apiMapping"></param>
        /// <param name="requestData"></param>
        /// <returns></returns>
        private static async Task<object> CallThirdPartyApi(ApiMapping apiMapping, object requestData)
        {
            int retryCount = 0;
            int maxRetryCount = apiMapping.RetryCount > 0 ? apiMapping.RetryCount : 3;
            TimeSpan retryInterval = apiMapping.RetryInterval > 0 ? TimeSpan.FromSeconds(apiMapping.RetryInterval) : TimeSpan.FromSeconds(1);
            
            while (retryCount <= maxRetryCount)
            {
                try
                {
                    using (var client = new HttpClient())
                    {
                        // 设置请求头
                        if (apiMapping.ThirdPartyHeaders != null && apiMapping.ThirdPartyHeaders.Count > 0)
                        {
                            foreach (var header in apiMapping.ThirdPartyHeaders)
                            {
                                client.DefaultRequestHeaders.TryAddWithoutValidation(header.Key, header.Value);
                            }
                        }
                        
                        // 构造请求URL
                        string thirdPartyUrl = apiMapping.ThirdPartyApiPath;
                        
                        // 替换URL中的路径参数
                        if (requestData is Dictionary<string, object> requestDict)
                        {
                            foreach (var param in requestDict)
                            {
                                if (thirdPartyUrl.Contains($"{{{param.Key}}}"))
                                {
                                    thirdPartyUrl = thirdPartyUrl.Replace($"{{{param.Key}}}", Uri.EscapeDataString(param.Value.ToString()));
                                }
                            }
                        }
                        
                        // 根据HTTP方法发送请求
                        HttpResponseMessage response = null;
                        switch (apiMapping.HttpMethod.ToUpper())
                        {
                            case "GET":
                                // 构造查询字符串
                                if (requestData is Dictionary<string, object> getParams)
                                {
                                    string queryString = string.Join("&", getParams.Select(p => $"{p.Key}={Uri.EscapeDataString(p.Value.ToString())}"));
                                    if (!string.IsNullOrEmpty(queryString))
                                    {
                                        thirdPartyUrl += $"?{queryString}";
                                    }
                                }
                                response = await client.GetAsync(thirdPartyUrl);
                                break;
                            case "POST":
                            case "PUT":
                                // 构造请求内容
                                HttpContent content = null;
                                if (apiMapping.RequestContentType == "application/json")
                                {
                                    // JSON格式
                                    string jsonContent = JsonConvert.SerializeObject(requestData);
                                    content = new StringContent(jsonContent, Encoding.UTF8, "application/json");
                                }
                                else
                                {
                                    // 表单格式
                                    if (requestData is Dictionary<string, object> formParams)
                                    {
                                        content = new FormUrlEncodedContent(formParams.Select(p => new KeyValuePair<string, string>(p.Key, p.Value.ToString())).ToList());
                                    }
                                    else
                                    {
                                        // 默认使用JSON格式
                                        string jsonContent = JsonConvert.SerializeObject(requestData);
                                        content = new StringContent(jsonContent, Encoding.UTF8, "application/json");
                                    }
                                }
                                
                                if (apiMapping.HttpMethod.ToUpper() == "POST")
                                {
                                    response = await client.PostAsync(thirdPartyUrl, content);
                                }
                                else
                                {
                                    response = await client.PutAsync(thirdPartyUrl, content);
                                }
                                break;
                            case "DELETE":
                                // 构造查询字符串
                                if (requestData is Dictionary<string, object> deleteParams)
                                {
                                    string queryString = string.Join("&", deleteParams.Select(p => $"{p.Key}={Uri.EscapeDataString(p.Value.ToString())}"));
                                    if (!string.IsNullOrEmpty(queryString))
                                    {
                                        thirdPartyUrl += $"?{queryString}";
                                    }
                                }
                                response = await client.DeleteAsync(thirdPartyUrl);
                                break;
                            default:
                                throw new NotSupportedException($"不支持的HTTP方法: {apiMapping.HttpMethod}");
                        }
                        
                        // 处理响应
                        response.EnsureSuccessStatusCode();
                        string responseContent = await response.Content.ReadAsStringAsync();
                        
                        // 响应转换
                        object result = null;
                        if (!string.IsNullOrEmpty(apiMapping.ResponseTransform))
                        {
                            // TODO: 实现响应转换逻辑
                            result = JsonConvert.DeserializeObject<object>(responseContent);
                        }
                        else
                        {
                            result = JsonConvert.DeserializeObject<object>(responseContent);
                        }
                        
                        return result;
                    }
                }
                catch (HttpRequestException ex)
                {
                    retryCount++;
                    LogHelper.WriteLog($"API请求失败，正在重试 ({retryCount}/{maxRetryCount})", ex);
                    
                    if (retryCount > maxRetryCount)
                    {
                        throw;
                    }
                    
                    // 等待重试间隔
                    await Task.Delay(retryInterval);
                }
                catch (Exception ex)
                {
                    LogHelper.WriteLog("调用第三方API失败", ex);
                    throw;
                }
            }
            
            return null;
        }
        
        #endregion
    }
}