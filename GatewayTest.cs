using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ywdsoft.Model.Gateway;
using Ywdsoft.Utility.Gateway;

namespace TaskManager
{
    /// <summary>
    /// 网关测试类
    /// </summary>
    public class GatewayTest
    {
        public static void RunTests()
        {
            Console.WriteLine("开始网关功能测试...");
            
            // 测试API映射管理
            TestApiMappingManagement();
            
            // 测试参数映射管理
            TestParameterMappingManagement();
            
            // 测试认证配置管理
            TestAuthConfigManagement();
            
            // 测试限流策略管理
            TestRateLimitPolicyManagement();
            
            Console.WriteLine("网关功能测试完成！");
        }
        
        private static void TestApiMappingManagement()
        {
            Console.WriteLine("\n=== 测试API映射管理 ===");
            
            // 创建测试API映射
            var apiMapping = new ApiMapping
            {
                LocalPath = "/api/test",
                ThirdPartyPath = "http://api.example.com/test",
                HttpMethod = "POST",
                MappingName = "测试API",
                Description = "测试API映射",
                IsEnabled = true
            };
            
            // 保存API映射
            bool saveResult = GatewayService.SaveApiMapping(apiMapping);
            Console.WriteLine("保存API映射: " + (saveResult ? "成功" : "失败"));
            
            // 获取所有API映射
            var mappings = GatewayService.GetAllApiMappings();
            Console.WriteLine("获取所有API映射: " + mappings.Count + " 条记录");
            
            // 根据ID获取API映射
            if (!string.IsNullOrEmpty(apiMapping.MappingId))
            {
                var getResult = GatewayService.GetApiMappingById(apiMapping.MappingId);
                Console.WriteLine("根据ID获取API映射: " + (getResult != null ? "成功" : "失败"));
            }
            
            // 根据路径和方法获取API映射
            var getByPathResult = GatewayService.GetApiMappingByPath("/api/test", "POST");
            Console.WriteLine("根据路径和方法获取API映射: " + (getByPathResult != null ? "成功" : "失败"));
            
            // 更新API映射
            if (!string.IsNullOrEmpty(apiMapping.MappingId))
            {
                apiMapping.Description = "更新后的测试API映射";
                bool updateResult = GatewayService.SaveApiMapping(apiMapping);
                Console.WriteLine("更新API映射: " + (updateResult ? "成功" : "失败"));
            }
            
            // 删除API映射
            if (!string.IsNullOrEmpty(apiMapping.MappingId))
            {
                bool deleteResult = GatewayService.DeleteApiMapping(apiMapping.MappingId);
                Console.WriteLine("删除API映射: " + (deleteResult ? "成功" : "失败"));
            }
        }
        
        private static void TestParameterMappingManagement()
        {
            Console.WriteLine("\n=== 测试参数映射管理 ===");
            
            // 创建测试API映射
            var apiMapping = new ApiMapping
            {
                LocalPath = "/api/test/param",
                ThirdPartyPath = "http://api.example.com/test/param",
                HttpMethod = "POST",
                MappingName = "测试参数API",
                Description = "测试参数映射",
                IsEnabled = true
            };
            GatewayService.SaveApiMapping(apiMapping);
            
            // 创建测试参数映射
            var paramMapping = new ParameterMapping
            {
                MappingId = apiMapping.MappingId,
                LocalParamName = "localParam",
                ThirdPartyParamName = "thirdParam",
                Position = ParamPosition.Body,
                ParamType = "string",
                ConvertRule = "",
                DefaultValue = "default",
                IsRequired = true,
                SortOrder = 1
            };
            
            // 保存参数映射
            bool saveResult = GatewayService.SaveParameterMapping(paramMapping);
            Console.WriteLine("保存参数映射: " + (saveResult ? "成功" : "失败"));
            
            // 获取参数映射列表
            var paramMappings = GatewayService.GetParameterMappings(apiMapping.MappingId);
            Console.WriteLine("获取参数映射列表: " + paramMappings.Count + " 条记录");
            
            // 删除参数映射
            if (!string.IsNullOrEmpty(paramMapping.ParamMappingId))
            {
                bool deleteResult = GatewayService.DeleteParameterMapping(paramMapping.ParamMappingId);
                Console.WriteLine("删除参数映射: " + (deleteResult ? "成功" : "失败"));
            }
            
            // 清理测试数据
            GatewayService.DeleteApiMapping(apiMapping.MappingId);
        }
        
        private static void TestAuthConfigManagement()
        {
            Console.WriteLine("\n=== 测试认证配置管理 ===");
            
            // 创建测试API映射
            var apiMapping = new ApiMapping
            {
                LocalPath = "/api/test/auth",
                ThirdPartyPath = "http://api.example.com/test/auth",
                HttpMethod = "POST",
                MappingName = "测试认证API",
                Description = "测试认证配置",
                IsEnabled = true
            };
            GatewayService.SaveApiMapping(apiMapping);
            
            // 创建测试认证配置
            var authConfig = new AuthConfig
            {
                MappingId = apiMapping.MappingId,
                AuthType = AuthType.ApiKey,
                AuthParams = "{\"ApiKey\":\"test_key\",\"ApiSecret\":\"test_secret\"}",
                IsEnabled = true
            };
            
            // 保存认证配置
            bool saveResult = GatewayService.SaveAuthConfig(authConfig);
            Console.WriteLine("保存认证配置: " + (saveResult ? "成功" : "失败"));
            
            // 获取认证配置
            var getResult = GatewayService.GetAuthConfig(apiMapping.MappingId);
            Console.WriteLine("获取认证配置: " + (getResult != null ? "成功" : "失败"));
            
            // 删除认证配置
            if (!string.IsNullOrEmpty(authConfig.AuthId))
            {
                bool deleteResult = GatewayService.DeleteAuthConfig(authConfig.AuthId);
                Console.WriteLine("删除认证配置: " + (deleteResult ? "成功" : "失败"));
            }
            
            // 清理测试数据
            GatewayService.DeleteApiMapping(apiMapping.MappingId);
        }
        
        private static void TestRateLimitPolicyManagement()
        {
            Console.WriteLine("\n=== 测试限流策略管理 ===");
            
            // 创建测试API映射
            var apiMapping = new ApiMapping
            {
                LocalPath = "/api/test/rate",
                ThirdPartyPath = "http://api.example.com/test/rate",
                HttpMethod = "POST",
                MappingName = "测试限流API",
                Description = "测试限流策略",
                IsEnabled = true
            };
            GatewayService.SaveApiMapping(apiMapping);
            
            // 创建测试限流策略
            var rateLimitPolicy = new RateLimitPolicy
            {
                MappingId = apiMapping.MappingId,
                PolicyName = "测试限流策略",
                LimitType = RateLimitType.FixedWindow,
                Limit = 100,
                Duration = 60,
                BurstLimit = 200,
                IsEnabled = true
            };
            
            // 保存限流策略
            bool saveResult = GatewayService.SaveRateLimitPolicy(rateLimitPolicy);
            Console.WriteLine("保存限流策略: " + (saveResult ? "成功" : "失败"));
            
            // 获取限流策略
            var getResult = GatewayService.GetRateLimitPolicy(apiMapping.MappingId);
            Console.WriteLine("获取限流策略: " + (getResult != null ? "成功" : "失败"));
            
            // 删除限流策略
            if (!string.IsNullOrEmpty(rateLimitPolicy.PolicyId))
            {
                bool deleteResult = GatewayService.DeleteRateLimitPolicy(rateLimitPolicy.PolicyId);
                Console.WriteLine("删除限流策略: " + (deleteResult ? "成功" : "失败"));
            }
            
            // 清理测试数据
            GatewayService.DeleteApiMapping(apiMapping.MappingId);
        }
    }
}