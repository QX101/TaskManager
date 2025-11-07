using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nancy;
using Nancy.ModelBinding;
using Ywdsoft.Model.Gateway;
using Ywdsoft.Utility;
using Ywdsoft.Utility.Gateway;

namespace Ywdsoft.Modules
{
    /// <summary>
    /// 网关模块
    /// </summary>
    public class GatewayModule : BaseModule
    {
        public GatewayModule() : base("Gateway")
        {
            #region API映射管理
            
            // API映射列表
            Get["/ApiMapping/Grid"] = r =>
            {
                return View["ApiMapping/Grid"];
            };
            
            // API映射编辑界面
            Get["/ApiMapping/Edit/{MappingId?}"] = r =>
            {
                string mappingId = r.MappingId;
                ApiMapping model = string.IsNullOrEmpty(mappingId) ? new ApiMapping() : GatewayService.GetApiMappingById(mappingId);
                return View["ApiMapping/Edit", model];
            };
            
            // 获取所有API映射
            Get["/ApiMapping/List"] = r =>
            {
                var result = new ApiResult<List<ApiMapping>>();
                try
                {
                    result.Result = GatewayService.GetAllApiMappings();
                }
                catch (Exception ex)
                {
                    result.HasError = true;
                    result.Message = ex.Message;
                }
                return Response.AsJson(result);
            };
            
            // 根据ID获取API映射
            Get["/ApiMapping/{MappingId}"] = r =>
            {
                var result = new ApiResult<ApiMapping>();
                try
                {
                    result.Result = GatewayService.GetApiMappingById(r.MappingId);
                }
                catch (Exception ex)
                {
                    result.HasError = true;
                    result.Message = ex.Message;
                }
                return Response.AsJson(result);
            };
            
            // 保存API映射
            Post["/ApiMapping"] = r =>
            {
                var result = new ApiResult<string>();
                try
                {
                    ApiMapping mapping = this.Bind<ApiMapping>();
                    if (GatewayService.SaveApiMapping(mapping))
                    {
                        result.Message = "保存成功";
                    }
                    else
                    {
                        result.HasError = true;
                        result.Message = "保存失败";
                    }
                }
                catch (Exception ex)
                {
                    result.HasError = true;
                    result.Message = ex.Message;
                }
                return Response.AsJson(result);
            };
            
            // 更新API映射
            Put["/ApiMapping"] = r =>
            {
                var result = new ApiResult<string>();
                try
                {
                    ApiMapping mapping = this.Bind<ApiMapping>();
                    if (GatewayService.SaveApiMapping(mapping))
                    {
                        result.Message = "更新成功";
                    }
                    else
                    {
                        result.HasError = true;
                        result.Message = "更新失败";
                    }
                }
                catch (Exception ex)
                {
                    result.HasError = true;
                    result.Message = ex.Message;
                }
                return Response.AsJson(result);
            };
            
            // 删除API映射
            Delete["/ApiMapping/{MappingId}"] = r =>
            {
                var result = new ApiResult<string>();
                try
                {
                    if (GatewayService.DeleteApiMapping(r.MappingId))
                    {
                        result.Message = "删除成功";
                    }
                    else
                    {
                        result.HasError = true;
                        result.Message = "删除失败";
                    }
                }
                catch (Exception ex)
                {
                    result.HasError = true;
                    result.Message = ex.Message;
                }
                return Response.AsJson(result);
            };
            
            #endregion
            
            #region 参数映射管理
            
            // 获取参数映射列表
            Get["/ParameterMapping/{MappingId}"] = r =>
            {
                var result = new ApiResult<List<ParameterMapping>>();
                try
                {
                    result.Result = GatewayService.GetParameterMappings(r.MappingId);
                }
                catch (Exception ex)
                {
                    result.HasError = true;
                    result.Message = ex.Message;
                }
                return Response.AsJson(result);
            };
            
            // 保存参数映射
            Post["/ParameterMapping"] = r =>
            {
                var result = new ApiResult<string>();
                try
                {
                    ParameterMapping paramMapping = this.Bind<ParameterMapping>();
                    if (GatewayService.SaveParameterMapping(paramMapping))
                    {
                        result.Message = "保存成功";
                    }
                    else
                    {
                        result.HasError = true;
                        result.Message = "保存失败";
                    }
                }
                catch (Exception ex)
                {
                    result.HasError = true;
                    result.Message = ex.Message;
                }
                return Response.AsJson(result);
            };
            
            // 删除参数映射
            Delete["/ParameterMapping/{ParamMappingId}"] = r =>
            {
                var result = new ApiResult<string>();
                try
                {
                    if (GatewayService.DeleteParameterMapping(r.ParamMappingId))
                    {
                        result.Message = "删除成功";
                    }
                    else
                    {
                        result.HasError = true;
                        result.Message = "删除失败";
                    }
                }
                catch (Exception ex)
                {
                    result.HasError = true;
                    result.Message = ex.Message;
                }
                return Response.AsJson(result);
            };
            
            #endregion
            
            #region 身份认证配置管理
            
            // 获取认证配置
            Get["/AuthConfig/{MappingId}"] = r =>
            {
                var result = new ApiResult<AuthConfig>();
                try
                {
                    result.Result = GatewayService.GetAuthConfig(r.MappingId);
                }
                catch (Exception ex)
                {
                    result.HasError = true;
                    result.Message = ex.Message;
                }
                return Response.AsJson(result);
            };
            
            // 保存认证配置
            Post["/AuthConfig"] = r =>
            {
                var result = new ApiResult<string>();
                try
                {
                    AuthConfig authConfig = this.Bind<AuthConfig>();
                    if (GatewayService.SaveAuthConfig(authConfig))
                    {
                        result.Message = "保存成功";
                    }
                    else
                    {
                        result.HasError = true;
                        result.Message = "保存失败";
                    }
                }
                catch (Exception ex)
                {
                    result.HasError = true;
                    result.Message = ex.Message;
                }
                return Response.AsJson(result);
            };
            
            // 删除认证配置
            Delete["/AuthConfig/{AuthId}"] = r =>
            {
                var result = new ApiResult<string>();
                try
                {
                    if (GatewayService.DeleteAuthConfig(r.AuthId))
                    {
                        result.Message = "删除成功";
                    }
                    else
                    {
                        result.HasError = true;
                        result.Message = "删除失败";
                    }
                }
                catch (Exception ex)
                {
                    result.HasError = true;
                    result.Message = ex.Message;
                }
                return Response.AsJson(result);
            };
            
            #endregion
            
            #region 限流策略管理
            
            // 获取限流策略
            Get["/RateLimitPolicy/{MappingId}"] = r =>
            {
                var result = new ApiResult<RateLimitPolicy>();
                try
                {
                    result.Result = GatewayService.GetRateLimitPolicy(r.MappingId);
                }
                catch (Exception ex)
                {
                    result.HasError = true;
                    result.Message = ex.Message;
                }
                return Response.AsJson(result);
            };
            
            // 保存限流策略
            Post["/RateLimitPolicy"] = r =>
            {
                var result = new ApiResult<string>();
                try
                {
                    RateLimitPolicy policy = this.Bind<RateLimitPolicy>();
                    if (GatewayService.SaveRateLimitPolicy(policy))
                    {
                        result.Message = "保存成功";
                    }
                    else
                    {
                        result.HasError = true;
                        result.Message = "保存失败";
                    }
                }
                catch (Exception ex)
                {
                    result.HasError = true;
                    result.Message = ex.Message;
                }
                return Response.AsJson(result);
            };
            
            // 删除限流策略
            Delete["/RateLimitPolicy/{PolicyId}"] = r =>
            {
                var result = new ApiResult<string>();
                try
                {
                    if (GatewayService.DeleteRateLimitPolicy(r.PolicyId))
                    {
                        result.Message = "删除成功";
                    }
                    else
                    {
                        result.HasError = true;
                        result.Message = "删除失败";
                    }
                }
                catch (Exception ex)
                {
                    result.HasError = true;
                    result.Message = ex.Message;
                }
                return Response.AsJson(result);
            };
            
            #endregion
            
            #region 网关API代理
            
            // API代理入口
            Any["/Proxy/{*path}"] = r =>
            {
                // 处理API代理请求
                string localPath = "/" + r.path;
                string httpMethod = this.Request.Method;
                
                // 读取请求数据
                object requestData = null;
                if (this.Request.Method != "GET")
                {
                    requestData = this.Bind<dynamic>();
                }
                else
                {
                    requestData = this.Request.Query;
                }
                
                // 处理API请求
                var task = GatewayService.ProcessApiRequest(localPath, httpMethod, requestData);
                task.Wait();
                
                return Response.AsJson(task.Result);
            };
            
            #endregion
        }
    }
}